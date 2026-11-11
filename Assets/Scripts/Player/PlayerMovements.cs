using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovements : MonoBehaviour
{
    public Camera playerCamera;
    public Transform cameraPivot;
	public Animator animator;

    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpPower = 7f;
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;

    [Header("Ground Check")]
    public LayerMask groundMask = ~0;
    public float groundCheckDistance = 0.3f;  // raised from 0.15 so small bumps don't break the check
    public bool debugGround = false;          // logs to the Console whenever the grounded state changes

    [Header("Jump Animation")]
    public float jumpGraceTime = 0.2f;        // after jumping, the animator treats the player as airborne for at least this long
    public float groundedBufferTime = 0.15f;  // the animator only counts you as airborne after being off the ground this long
    private float jumpGraceTimer = 0f;
    private float timeSinceGrounded = 0f;
    private bool lastAnimGrounded = true;

    public bool inventoryToggle = false;
	public PauseMenu pauseCheck;
	public Settings settings;
	
	[Header("Energy Check")]
	public PlayerStats playerStats;
	[SerializeField] private float regenDelay = 2.0f;
	public float energyRegenPerSecond = 3f;   // how fast energy refills
	public float runEnergyPerSecond = 8f;     // how fast sprinting drains energy
	private float regenCooldownTimer = 0f;    

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private Vector3 defaultCenter;

    private float rotationX = 0f;
    private float rotationY = 0f;

    private bool canMove = true;
    private bool isGrounded;
    private bool jumpRequested;
    private float targetSpeed;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        rb.freezeRotation = true;

        defaultCenter = capsule.center;
        capsule.height = defaultHeight;

        // Initialize horizontal rotation from the player
        rotationY = transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Called by Attack and Block so energy doesn't regenerate while they are using it
    public void DelayEnergyRegen()
    {
        regenCooldownTimer = regenDelay;
    }

    void Update()
    {
		moveInput = (canMove && !inventoryToggle)
            ? new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"))
            : Vector2.zero;

        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        bool isBlocking = playerStats != null && playerStats.isBlocking;

        bool isRunning = false;
        if (playerStats != null)
        {
            float energy = playerStats.currentEnergy;
            // Only runs if the player has energy, holds Shift, is not in inventory, is moving, and is not blocking
            if (energy > 0 && Input.GetKey(KeyCode.LeftShift) && !inventoryToggle && isMoving && !isBlocking)
            {
                isRunning = true;
            }
        }

        bool isCrouching =
            Input.GetKey(KeyCode.C) && canMove && !inventoryToggle;

        if (isCrouching)
            targetSpeed = crouchSpeed;
        else
		{
			if (isRunning)
			{
				targetSpeed = runSpeed;
				playerStats.currentEnergy -= runEnergyPerSecond * Time.deltaTime;
				playerStats.currentHunger -= 0.3f * Time.deltaTime;
				
				if (playerStats.currentEnergy < 0) 
					playerStats.currentEnergy = 0;
				
				if (playerStats.currentHunger < 0) 
					playerStats.currentHunger = 0;
				
				regenCooldownTimer = regenDelay; 
			}
			else
			{
				if (regenCooldownTimer > 0)
				{
					regenCooldownTimer -= Time.deltaTime;
				}
				
				targetSpeed = walkSpeed;
                if (playerStats != null && regenCooldownTimer <= 0 && playerStats.currentEnergy < playerStats.maxEnergy)
                {
                    playerStats.currentEnergy += energyRegenPerSecond * Time.deltaTime;
                    if (playerStats.currentEnergy > playerStats.maxEnergy) 
						playerStats.currentEnergy = playerStats.maxEnergy;
                }
			}
		}

        // Move slower while blocking
        if (isBlocking)
            targetSpeed = Mathf.Min(targetSpeed, crouchSpeed);

        if (Input.GetButtonDown("Jump") &&
            canMove && !inventoryToggle)
        {
            jumpRequested = true;
        }

        // --- Crouch (keeps the feet in place) ---
        float height = isCrouching ? crouchHeight : defaultHeight;

        capsule.height = height;

        capsule.center = defaultCenter -
            Vector3.up * ((defaultHeight - height) * 0.5f);

        // --- Look ---
        if (canMove && !inventoryToggle && !pauseCheck.isPaused)
        {
            float mouseX =
                Input.GetAxis("Mouse X") * lookSpeed * settings.sensitivitySlider.value;

            float mouseY =
                Input.GetAxis("Mouse Y") * lookSpeed * settings.sensitivitySlider.value;

            // Horizontal rotation: rotate the player
            rotationY += mouseX;
            transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

            // Vertical rotation: rotate the camera pivot
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(
                rotationX, -lookXLimit, lookXLimit);

            if (cameraPivot != null)
            {
                cameraPivot.localRotation =
                    Quaternion.Euler(rotationX, 0f, 0f);
            }
            else if (playerCamera != null)
            {
                // Fallback if no pivot has been assigned
                playerCamera.transform.localRotation =
                    Quaternion.Euler(rotationX, 0f, 0f);
            }
        }

        // Count down the short window after a jump where we always count as airborne
        if (jumpGraceTimer > 0f)
            jumpGraceTimer -= Time.deltaTime;
		
		if (animator != null)
		{
			animator.SetFloat("MoveX", moveInput.x * targetSpeed / walkSpeed);
			animator.SetFloat("MoveZ", moveInput.y * targetSpeed / walkSpeed);

			// Grounded for the animator = recently on the ground (buffer) AND not just jumped.
			// The buffer stops tiny gaps in the ground check from triggering the fall animation.
			bool animGrounded = timeSinceGrounded <= groundedBufferTime && jumpGraceTimer <= 0f;
			animator.SetBool("IsGrounded", animGrounded);

			if (debugGround && animGrounded != lastAnimGrounded)
				Debug.Log("Animator grounded: " + animGrounded + " (raw ground check: " + isGrounded + ")");
			lastAnimGrounded = animGrounded;
		}
    }

    void FixedUpdate()
    {
        CheckGrounded();

        // Track how long it has been since the ground check last succeeded
        if (isGrounded)
            timeSinceGrounded = 0f;
        else
            timeSinceGrounded += Time.fixedDeltaTime;

        Vector3 move =
            (transform.forward * moveInput.y +
             transform.right * moveInput.x) * targetSpeed;

        // Keep vertical velocity for gravity and jumping
        Vector3 vel = rb.linearVelocity;

        rb.linearVelocity = new Vector3(
            move.x, vel.y, move.z);

        // Jumping uses the real ground check, not the buffer, so there is no double jump
        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                jumpPower,
                rb.linearVelocity.z);

            // Start the jump animation and treat the player as airborne right away
            jumpGraceTimer = jumpGraceTime;
            timeSinceGrounded = groundedBufferTime + 1f;   // skip the buffer so the jump starts instantly
            if (animator != null)
            {
                animator.SetBool("IsGrounded", false);
                animator.SetTrigger("Jump");
            }
        }

        jumpRequested = false;
    }

    void CheckGrounded()
    {
        Vector3 worldCenter =
            transform.TransformPoint(capsule.center);

        float radius = capsule.radius * 0.9f;

        Vector3 bottomSphere = worldCenter +
            Vector3.down * (capsule.height * 0.5f - capsule.radius);

        isGrounded = Physics.SphereCast(
            bottomSphere,
            radius,
            Vector3.down,
            out _,
            groundCheckDistance + capsule.radius * 0.1f,
            groundMask,
            QueryTriggerInteraction.Ignore);
    }
}