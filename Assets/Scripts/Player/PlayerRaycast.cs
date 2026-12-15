using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
    [Header("References")]
    public Transform headTransform;
    public Camera playerCamera;
    public LineRenderer rayLine;
    public PlayerStats playerStats;
	public Inventory inventoryScript;

    [Header("Ray Settings")]
    public float rayLength = 10f;
    public Color rayColor = Color.red;
    public LayerMask grabbableLayers = ~0;
    [Tooltip("Toggle the raycast line renderer visible or invisible in the editor.")]
    public bool showRayLine = true;

    [Header("Interaction Keys")]
    public KeyCode grabKey = KeyCode.E;      // Press to pick up or drop normally
    public KeyCode storeKey = KeyCode.G;     // Press while holding to store into inventory

    [Header("Throwing Settings")]
    [Tooltip("The force with which held objects are launched when left-clicked.")]
    public float throwForce = 15f;

    [Header("Pickup Settings")]
    public float holdDistance = 2.5f;
    public float holdHeight = 0f;
    public float dropClearance = 0.05f;
    public float maxDropAdjustment = 3f;

    [Header("Slotting Settings")]
    [Tooltip("Radius around the drop position to search for a valid SlottingPosition.")]
    public float slotSearchRadius = 1.5f;

    private ObjectGrabbable currentTarget;

    private GameObject heldObject;
    public GameObject HeldObject => heldObject;
    private Rigidbody heldRigidbody;
    private Collider[] heldColliders;
    private bool[] colliderWasEnabled;

    private bool originalUseGravity;
    private bool originalIsKinematic;
    private Transform originalParent;
    private Quaternion rotationOffset;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerStats == null)
            playerStats = GetComponentInParent<PlayerStats>();
        if (playerStats == null)
            playerStats = FindAnyObjectByType<PlayerStats>();

        if (rayLine != null)
        {
            rayLine.positionCount = 2;
            rayLine.useWorldSpace = true;
            rayLine.startColor = rayColor;
            rayLine.endColor = rayColor;
            rayLine.startWidth = 0.02f;
            rayLine.endWidth = 0.02f;
            rayLine.enabled = showRayLine;
        }
    }

    void Update()
    {
        // Check if player stats exist and hunger is at least 80
        if (playerStats == null || playerStats.currentHunger < 30f)
        {
            if (currentTarget != null)
			{
                currentTarget.SetHighlighted(false);
				inventoryScript.EKeyControl2.SetActive(false);
			}

            currentTarget = null;

            if (rayLine != null)
                rayLine.enabled = false;

            if (heldObject != null)
            {
                DropObject();
            }
            return;
        }

        // Apply line renderer visibility setting from editor inspector
        if (rayLine != null)
        {
            rayLine.enabled = showRayLine;
        }

        if (headTransform == null || playerCamera == null)
            return;

        // --- WHILE HOLDING AN OBJECT ---
        if (heldObject != null)
        {
            FollowCamera();
            UpdateRayLine(rayLength);

            // Press E to drop the object back down normally
            if (Input.GetKeyDown(grabKey))
            {
                DropObject();
            }
            // Left Click to throw the object forward (only when cursor is locked/gameplay mode)
            else if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked)
            {
                ThrowObject();
            }
            // Press G to store the held object into the inventory
            else if (Input.GetKeyDown(storeKey))
            {
                StoreHeldObject();
            }

            return;
        }

        // --- LOOKING FOR OBJECTS TO PICK UP ---
        Vector3 rayOrigin = headTransform.position;
        Vector3 rayDirection = playerCamera.transform.forward;

        Ray ray = new Ray(rayOrigin, rayDirection);
        float visibleLength = rayLength;
        ObjectGrabbable newTarget = null;

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            rayLength,
            grabbableLayers,
            QueryTriggerInteraction.Ignore))
        {
            visibleLength = hit.distance;
            newTarget = hit.collider.GetComponentInParent<ObjectGrabbable>();
        }

        UpdateRayLine(visibleLength);

        Debug.DrawRay(rayOrigin, rayDirection * visibleLength, rayColor);

        // Highlight handling
        if (newTarget != currentTarget)
        {
            if (currentTarget != null)
			{
                currentTarget.SetHighlighted(false);
				inventoryScript.EKeyControl2.SetActive(false);
			}

            currentTarget = newTarget;

            if (currentTarget != null)
			{
                currentTarget.SetHighlighted(true);
				inventoryScript.EKeyControl2.SetActive(true);
			}
        }

        // Press E to pick up the targeted object
        if (Input.GetKeyDown(grabKey) && currentTarget != null)
        {
            // If the object was sitting in a slot, release it from the slot first
            SlottingPosition currentSlot = currentTarget.GetComponentInParent<SlottingPosition>();
            if (currentSlot != null && currentSlot.slottedObject == currentTarget.gameObject)
            {
                currentSlot.ReleaseFromSlot();
            }

            GrabObject(currentTarget.gameObject);
        }
    }

    void UpdateRayLine(float length)
    {
        if (rayLine == null || !showRayLine)
            return;

        Vector3 origin = headTransform.position;
        Vector3 direction = playerCamera.transform.forward;

        rayLine.SetPosition(0, origin);
        rayLine.SetPosition(1, origin + direction * length);
    }

    void GrabObject(GameObject target)
    {
        heldObject = target;
        heldRigidbody = heldObject.GetComponent<Rigidbody>();

        if (heldRigidbody == null)
            heldRigidbody = heldObject.AddComponent<Rigidbody>();

        originalUseGravity = heldRigidbody.useGravity;
        originalIsKinematic = heldRigidbody.isKinematic;
        originalParent = heldObject.transform.parent;

        rotationOffset = Quaternion.Inverse(playerCamera.transform.rotation) * heldObject.transform.rotation;

        if (currentTarget != null)
		{
            currentTarget.SetHighlighted(false);
			inventoryScript.EKeyControl2.SetActive(false);
			inventoryScript.EKeyControl3.SetActive(true);
			inventoryScript.GKeyControl.SetActive(true);
			inventoryScript.LMBControl.SetActive(true);
		}

        currentTarget = null;

        heldColliders = heldObject.GetComponentsInChildren<Collider>();
        colliderWasEnabled = new bool[heldColliders.Length];

        for (int i = 0; i < heldColliders.Length; i++)
        {
            colliderWasEnabled[i] = heldColliders[i].enabled;
            heldColliders[i].enabled = false; // Disable colliders while holding so it doesn't push the player
        }

        heldRigidbody.linearVelocity = Vector3.zero;
        heldRigidbody.angularVelocity = Vector3.zero;
        heldRigidbody.useGravity = false;
        heldRigidbody.isKinematic = true;

        heldObject.transform.SetParent(null, true);
        FollowCamera();

        Debug.Log("Picked up: " + heldObject.name);
    }

    void ThrowObject()
    {
        if (heldObject == null)
            return;

        // Re-enable colliders
        for (int i = 0; i < heldColliders.Length; i++)
            heldColliders[i].enabled = colliderWasEnabled[i];

        Physics.SyncTransforms();

        heldObject.transform.SetParent(originalParent, true);

        heldRigidbody.useGravity = originalUseGravity;
        heldRigidbody.isKinematic = false;

        heldRigidbody.linearVelocity = Vector3.zero;
        heldRigidbody.angularVelocity = Vector3.zero;
        heldRigidbody.WakeUp();

        // Launch object in the camera's forward look direction
        Vector3 throwDirection = playerCamera.transform.forward;
        heldRigidbody.AddForce(throwDirection * throwForce, ForceMode.Impulse);

        Debug.Log("Threw: " + heldObject.name);

        heldObject = null;
        heldRigidbody = null;
        heldColliders = null;
        colliderWasEnabled = null;
		inventoryScript.EKeyControl3.SetActive(false);
		inventoryScript.GKeyControl.SetActive(false);
		inventoryScript.LMBControl.SetActive(false);
    }

    void StoreHeldObject()
    {
        if (heldObject == null) return;

        ObjectGrabbable grabbable = heldObject.GetComponent<ObjectGrabbable>();
        
        if (grabbable != null && grabbable.CanBeStored)
        {
            Inventory inventory = FindAnyObjectByType<Inventory>();
            if (inventory != null)
            {
                inventory.AddItem(grabbable.itemToStore, grabbable.itemAmount);
                Debug.Log("Stored " + grabbable.itemToStore.ItemName + " into inventory.");

                GameObject objToStore = heldObject;

                // Clear held references
                heldObject = null;
                heldRigidbody = null;
                heldColliders = null;
                colliderWasEnabled = null;
				inventoryScript.EKeyControl3.SetActive(false);
				inventoryScript.GKeyControl.SetActive(false);
				inventoryScript.LMBControl.SetActive(false);

                if (grabbable.respawnOnStore)
                {
                    objToStore.SetActive(false);
                    if (RespawnManager.Instance != null)
                    {
                        RespawnManager.Instance.RespawnObjectAfterDelay(grabbable, grabbable.respawnDelay);
                    }
                    else
                    {
                        Debug.LogError("RespawnManager is missing from the scene!");
                    }
                }
                else
                {
                    Destroy(objToStore);
                }
                return;
            }
            else
            {
                Debug.LogError("PlayerRaycast: Inventory script not found in scene!");
            }
        }
        else
        {
            Debug.LogWarning("This object cannot be stored in the inventory.");
        }
    }

    void FollowCamera()
    {
        if (heldObject == null)
            return;

        Vector3 rayOrigin = headTransform.position;
        Vector3 rayDirection = playerCamera.transform.forward;

        heldObject.transform.position = rayOrigin + rayDirection * holdDistance;
        heldObject.transform.rotation = playerCamera.transform.rotation * rotationOffset;
    }

    void DropObject()
    {
        if (heldObject == null)
            return;

        // --- CHECK FOR NEARBY SLOTS FIRST ---
        Collider[] nearbyColliders = Physics.OverlapSphere(heldObject.transform.position, slotSearchRadius);
        foreach (var col in nearbyColliders)
        {
            SlottingPosition slot = col.GetComponent<SlottingPosition>() ?? col.GetComponentInParent<SlottingPosition>();
            if (slot != null && slot.TrySlotObject(heldObject))
            {
                Debug.Log("Slotted object into: " + slot.gameObject.name);
                
                for (int i = 0; i < heldColliders.Length; i++)
                    heldColliders[i].enabled = colliderWasEnabled[i];

                heldObject = null;
                heldRigidbody = null;
                heldColliders = null;
                colliderWasEnabled = null;
				inventoryScript.EKeyControl3.SetActive(false);
				inventoryScript.GKeyControl.SetActive(false);
				inventoryScript.LMBControl.SetActive(false);
                return;
            }
        }

        // --- STANDARD DROP LOGIC ---
        heldRigidbody.isKinematic = true;

        for (int i = 0; i < heldColliders.Length; i++)
            heldColliders[i].enabled = colliderWasEnabled[i];

        Physics.SyncTransforms();

        float raised = 0f;
        float step = 0.05f;

        while (IsOverlappingEnvironment() && raised < maxDropAdjustment)
        {
            heldObject.transform.position += Vector3.up * step;
            raised += step;
            Physics.SyncTransforms();
        }

        bool stillOverlapping = IsOverlappingEnvironment();

        for (int i = 0; i < heldColliders.Length; i++)
            heldColliders[i].enabled = colliderWasEnabled[i];

        heldObject.transform.SetParent(originalParent, true);

        heldRigidbody.useGravity = originalUseGravity;
        heldRigidbody.isKinematic = originalIsKinematic;

        if (!originalIsKinematic)
        {
            heldRigidbody.linearVelocity = Vector3.zero;
            heldRigidbody.angularVelocity = Vector3.zero;
            heldRigidbody.WakeUp();
        }

        if (stillOverlapping)
        {
            Debug.LogWarning("Object may still overlap geometry.");
        }

        Debug.Log("Dropped: " + heldObject.name);

        heldObject = null;
        heldRigidbody = null;
        heldColliders = null;
        colliderWasEnabled = null;
		inventoryScript.EKeyControl3.SetActive(false);
		inventoryScript.GKeyControl.SetActive(false);
		inventoryScript.LMBControl.SetActive(false);
    }

    bool IsOverlappingEnvironment()
    {
        if (heldColliders == null)
            return false;

        foreach (Collider ownCollider in heldColliders)
        {
            if (ownCollider == null || !ownCollider.enabled)
                continue;

            Bounds bounds = ownCollider.bounds;

            Collider[] overlapBoxes = Physics.OverlapBox(
                bounds.center,
                bounds.extents * 0.95f,
                Quaternion.identity,
                ~0,
                QueryTriggerInteraction.Ignore
            );

            foreach (Collider other in overlapBoxes)
            {
                if (other == ownCollider) continue;
                if (other.transform == heldObject.transform || other.transform.IsChildOf(heldObject.transform)) continue;
                if (other.transform == transform || other.transform.IsChildOf(transform)) continue;

                return true;
            }
        }

        return false;
    }

    void OnDisable()
    {
        if (currentTarget != null)
		{
            currentTarget.SetHighlighted(false);
			inventoryScript.EKeyControl2.SetActive(false);
		}

        if (rayLine != null)
            rayLine.enabled = false;

        if (heldObject != null)
            DropObject();

        currentTarget = null;
    }
}