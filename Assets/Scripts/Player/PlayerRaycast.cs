
using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
    [Header("References")]
    public Transform headTransform;
    public Camera playerCamera;

    [Header("Ray Settings")]
    public float rayLength = 10f;
    public Color rayColor = Color.red;
    public LayerMask grabbableLayers = ~0;

    [Header("Interaction")]
    public KeyCode grabKey = KeyCode.E;

    [Header("Pickup Settings")]
    public float holdDistance = 2.5f;
    public float holdHeight = 0f;
    public float dropClearance = 0.05f;
    public float maxDropAdjustment = 3f;

    private ObjectGrabbable currentTarget;

    private GameObject heldObject;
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
    }

    void Update()
    {
        if (headTransform == null || playerCamera == null)
            return;

        // If holding an object, follow the camera and wait for drop input
        if (heldObject != null)
        {
            FollowCamera();

            if (Input.GetKeyDown(grabKey))
                DropObject();

            return;
        }

        // Raycast from the player's head
        Vector3 rayOrigin = headTransform.position;
        Vector3 rayDirection = playerCamera.transform.forward;

        Ray ray = new Ray(rayOrigin, rayDirection);

        Debug.DrawRay(
            rayOrigin,
            rayDirection * rayLength,
            rayColor
        );

        ObjectGrabbable newTarget = null;

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            rayLength,
            grabbableLayers,
            QueryTriggerInteraction.Ignore))
        {
            Debug.Log("Hit: " + hit.collider.name, hit.collider.gameObject);

            newTarget = hit.collider
                .GetComponentInParent<ObjectGrabbable>();
        }

        // Update the green highlight
        if (newTarget != currentTarget)
        {
            if (currentTarget != null)
                currentTarget.SetHighlighted(false);

            currentTarget = newTarget;

            if (currentTarget != null)
                currentTarget.SetHighlighted(true);
        }

        // Grab with E
        if (Input.GetKeyDown(grabKey) && currentTarget != null)
        {
            GrabObject(currentTarget.gameObject);
        }
    }

    void GrabObject(GameObject target)
    {
        heldObject = target;

        // Get or create a Rigidbody
        heldRigidbody = heldObject.GetComponent<Rigidbody>();

        if (heldRigidbody == null)
            heldRigidbody = heldObject.AddComponent<Rigidbody>();

        originalUseGravity = heldRigidbody.useGravity;
        originalIsKinematic = heldRigidbody.isKinematic;
        originalParent = heldObject.transform.parent;

        // Preserve the object's current orientation relative to the camera
        rotationOffset = Quaternion.Inverse(playerCamera.transform.rotation)
            * heldObject.transform.rotation;

        // Clear the target highlight
        if (currentTarget != null)
            currentTarget.SetHighlighted(false);

        currentTarget = null;

        // Save all child colliders and their original enabled states
        heldColliders = heldObject.GetComponentsInChildren<Collider>();
        colliderWasEnabled = new bool[heldColliders.Length];

        for (int i = 0; i < heldColliders.Length; i++)
        {
            colliderWasEnabled[i] = heldColliders[i].enabled;

            // Temporarily disable collisions so the object can
            // pass through the ground and other obstacles
            heldColliders[i].enabled = false;
        }

        // Disable physics while the object is held
        heldRigidbody.linearVelocity = Vector3.zero;
        heldRigidbody.angularVelocity = Vector3.zero;
        heldRigidbody.useGravity = false;
        heldRigidbody.isKinematic = true;

        // Remove the original parent to avoid inherited transforms
        heldObject.transform.SetParent(null, true);

        FollowCamera();

        Debug.Log("Picked up: " + heldObject.name);
    }

    void FollowCamera()
    {
        if (heldObject == null)
           return;

       Vector3 rayOrigin = headTransform.position;
    Vector3 rayDirection = playerCamera.transform.forward;

       // Position the object along the raycast line
       heldObject.transform.position =
           rayOrigin + rayDirection * holdDistance;

        // Keep the object's current rotation while holding it
    }


    void DropObject()
    {
        if (heldObject == null)
            return;

        // Keep physics disabled while positioning the object
        heldRigidbody.isKinematic = true;

        // Restore the object's colliders temporarily for overlap checks
        for (int i = 0; i < heldColliders.Length; i++)
        {
            heldColliders[i].enabled = colliderWasEnabled[i];
        }

        Physics.SyncTransforms();

        // Raise the object until its colliders are no longer
        // overlapping the environment, up to the configured limit.
        float raised = 0f;
        float step = 0.05f;

        while (IsOverlappingEnvironment() &&
            raised < maxDropAdjustment)
        {
            heldObject.transform.position += Vector3.up * step;
            raised += step;

            Physics.SyncTransforms();
        }

        bool stillOverlapping = IsOverlappingEnvironment();

        // Restore the original collider enabled states
        for (int i = 0; i < heldColliders.Length; i++)
        {
            heldColliders[i].enabled = colliderWasEnabled[i];
        }

        // Restore the original parent
        heldObject.transform.SetParent(originalParent, true);

        // Restore physics, allowing the object to fall naturally
        heldRigidbody.isKinematic = false;
        heldRigidbody.useGravity = true;
        heldRigidbody.linearVelocity = Vector3.zero;
        heldRigidbody.angularVelocity = Vector3.zero;
        heldRigidbody.WakeUp();

        if (stillOverlapping)
        {
            Debug.LogWarning(
                "Object is still overlapping geometry after being dropped. " +
                "Increase Max Drop Adjustment or check the collider."
            );
        }

        Debug.Log("Dropped: " + heldObject.name);

        heldObject = null;
        heldRigidbody = null;
        heldColliders = null;
        colliderWasEnabled = null;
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

            // Slightly shrink the test volume to avoid treating
            // simple surface contact as penetration.
            Vector3 halfExtents = bounds.extents * 0.95f;

            Collider[] overlaps = Physics.OverlapBox(
                bounds.center,
                halfExtents,
                Quaternion.identity,
                ~0,
                QueryTriggerInteraction.Ignore
            );

            foreach (Collider other in overlaps)
            {
                if (other == ownCollider)
                    continue;

                // Ignore other colliders belonging to this object
                if (other.transform == heldObject.transform ||
                    other.transform.IsChildOf(heldObject.transform))
                    continue;

                // Ignore the player's own colliders
                if (other.transform == transform ||
                    other.transform.IsChildOf(transform))
                    continue;

                return true;
            }
        }

        return false;
    }

    void OnDisable()
    {
        if (currentTarget != null)
            currentTarget.SetHighlighted(false);

        // Avoid leaving an object with disabled colliders
        // if this component gets disabled while holding it.
        if (heldObject != null)
            DropObject();

        currentTarget = null;
    }
}
