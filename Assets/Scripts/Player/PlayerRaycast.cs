
using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
    [Header("References")]
    public Transform headTransform;
    public Camera playerCamera;
    public LineRenderer rayLine;

    [Header("Ray Settings")]
    public float rayLength = 10f;
    public Color rayColor = Color.red;
    public LayerMask grabbableLayers = ~0;
    public KeyCode toggleRaycastKey = KeyCode.Alpha1;
    private bool raycastEnabled = true;

    [Header("Interaction")]
    public KeyCode grabKey = KeyCode.E;

    [Header("Pickup Settings")]
    public float holdDistance = 2.5f;
    public float holdHeight = 0f;
    public float dropClearance = 0.05f;
    public float maxDropAdjustment = 3f;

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

        if (rayLine != null)
        {
            rayLine.positionCount = 2;
            rayLine.useWorldSpace = true;
            rayLine.startColor = rayColor;
            rayLine.endColor = rayColor;
            rayLine.startWidth = 0.02f;
            rayLine.endWidth = 0.02f;
            rayLine.enabled = true;
        }
    }

    void Update()
    {
        // Press 1 to toggle raycasting
        if (Input.GetKeyDown(toggleRaycastKey))
        {
            raycastEnabled = !raycastEnabled;

            if (!raycastEnabled)
            {
                // Remove the current green highlight
                if (currentTarget != null)
                    currentTarget.SetHighlighted(false);

                currentTarget = null;

                // Hide the visible ray
                if (rayLine != null)
                    rayLine.enabled = false;
            }
            else
            {
                if (rayLine != null)
                    rayLine.enabled = true;
            }
        }

        // Stop raycasting while disabled
        if (!raycastEnabled)
            return;

        if (headTransform == null || playerCamera == null)
            return;

        if (heldObject != null)
        {
            FollowCamera();
            UpdateRayLine(rayLength);

            if (Input.GetKeyDown(grabKey))
                DropObject();

            return;
        }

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

            newTarget = hit.collider
                .GetComponentInParent<ObjectGrabbable>();
        }

        UpdateRayLine(visibleLength);

        // Keep the Scene view debug ray too
        Debug.DrawRay(
            rayOrigin,
            rayDirection * visibleLength,
            rayColor
        );

        if (newTarget != currentTarget)
        {
            if (currentTarget != null)
                currentTarget.SetHighlighted(false);

            currentTarget = newTarget;

            if (currentTarget != null)
                currentTarget.SetHighlighted(true);
        }

        if (Input.GetKeyDown(grabKey) && currentTarget != null)
            GrabObject(currentTarget.gameObject);
    }

    void UpdateRayLine(float length)
    {
        if (rayLine == null)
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

        rotationOffset =
            Quaternion.Inverse(playerCamera.transform.rotation)
            * heldObject.transform.rotation;

        if (currentTarget != null)
            currentTarget.SetHighlighted(false);

        currentTarget = null;

        heldColliders =
            heldObject.GetComponentsInChildren<Collider>();

        colliderWasEnabled = new bool[heldColliders.Length];

        for (int i = 0; i < heldColliders.Length; i++)
        {
            colliderWasEnabled[i] = heldColliders[i].enabled;
            heldColliders[i].enabled = false;
        }

        heldRigidbody.linearVelocity = Vector3.zero;
        heldRigidbody.angularVelocity = Vector3.zero;
        heldRigidbody.useGravity = false;
        heldRigidbody.isKinematic = true;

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

        heldObject.transform.position =
            rayOrigin + rayDirection * holdDistance;

        heldObject.transform.rotation =
            playerCamera.transform.rotation * rotationOffset;
    }

    void DropObject()
    {
        if (heldObject == null)
            return;

        heldRigidbody.isKinematic = true;

        for (int i = 0; i < heldColliders.Length; i++)
            heldColliders[i].enabled = colliderWasEnabled[i];

        Physics.SyncTransforms();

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

        for (int i = 0; i < heldColliders.Length; i++)
            heldColliders[i].enabled = colliderWasEnabled[i];

        heldObject.transform.SetParent(originalParent, true);

        // Restore the original physics settings.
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
            Debug.LogWarning(
                "Object may still overlap geometry. " +
                "Increase Max Drop Adjustment or check its collider."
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

            Collider[] overlaps = Physics.OverlapBox(
                bounds.center,
                bounds.extents * 0.95f,
                Quaternion.identity,
                ~0,
                QueryTriggerInteraction.Ignore
            );

            foreach (Collider other in overlaps)
            {
                if (other == ownCollider)
                    continue;

                if (other.transform == heldObject.transform ||
                    other.transform.IsChildOf(heldObject.transform))
                    continue;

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

        if (rayLine != null)
            rayLine.enabled = false;

        if (heldObject != null)
            DropObject();

        currentTarget = null;
    }
}
