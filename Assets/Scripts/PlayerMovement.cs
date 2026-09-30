using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovements : MonoBehaviour
{
    public Camera playerCamera;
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
    public float groundCheckDistance = 0.15f;
	
	public bool inventoryToggle = false;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private Vector3 defaultCenter;
    private float rotationX = 0;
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

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // --- Input ---
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && !inventoryToggle;
        bool isCrouching = Input.GetKey(KeyCode.C) && canMove && !inventoryToggle;

        moveInput = (canMove && !inventoryToggle)
            ? new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"))
            : Vector2.zero;

        if (isCrouching) targetSpeed = crouchSpeed;
        else targetSpeed = isRunning ? runSpeed : walkSpeed;

        if (Input.GetButtonDown("Jump") && canMove && !inventoryToggle)
            jumpRequested = true;

        // --- Crouch (keeps the feet in place) ---
        float height = isCrouching ? crouchHeight : defaultHeight;
        capsule.height = height;
        capsule.center = defaultCenter - Vector3.up * ((defaultHeight - height) * 0.5f);

        // --- Look ---
        if (canMove && !inventoryToggle)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.Rotate(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }
    }

    void FixedUpdate()
    {
        CheckGrounded();

        Vector3 move = (transform.forward * moveInput.y + transform.right * moveInput.x) * targetSpeed;

        // Keep the current vertical velocity so gravity/jumps still work
        Vector3 vel = rb.linearVelocity; // use rb.velocity on Unity 2022 or older
        rb.linearVelocity = new Vector3(move.x, vel.y, move.z);

        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpPower, rb.linearVelocity.z);
        }
        jumpRequested = false;
    }

    void CheckGrounded()
    {
        // Sphere at the bottom of the capsule, cast slightly downward
        Vector3 worldCenter = transform.TransformPoint(capsule.center);
        float radius = capsule.radius * 0.9f;
        Vector3 bottomSphere = worldCenter + Vector3.down * (capsule.height * 0.5f - capsule.radius);

        isGrounded = Physics.SphereCast(
            bottomSphere, radius, Vector3.down, out _,
            groundCheckDistance + capsule.radius * 0.1f,
            groundMask, QueryTriggerInteraction.Ignore);
    }
	
	
}