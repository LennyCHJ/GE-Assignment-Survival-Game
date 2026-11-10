using UnityEngine;

public class SlottingPosition : MonoBehaviour
{
    [Header("Slot Settings")]
    [Tooltip("The exact transform where the object will snap to. If left unassigned, this GameObject's transform is used.")]
    public Transform snapPoint;

    [Tooltip("Maximum distance from the snap point required for the object to successfully snap when let go.")]
    public float snapRadius = 1.0f;

    [Header("Rotation Settings")]
    [Tooltip("Additional rotation offset applied when the object snaps into place (e.g., X: -90).")]
    public Vector3 slotRotationOffset = Vector3.zero;

    [Header("Restrictions")]
    [Tooltip("Leave blank or set to Untagged to accept any object. Otherwise, the object must match this Unity Tag to be slotted.")]
    public string requiredTag = "";

    [Header("Slot Status")]
    [Tooltip("Indicates whether an object is currently slotted here.")]
    public bool isOccupied = false;
    
    [Tooltip("Reference to the object currently resting in this slot.")]
    public GameObject slottedObject;

    // Store original physics states to restore them later
    private bool originalUseGravity;
    private bool originalIsKinematic;

    void Awake()
    {
        // Default to this object's transform if no specific snap point is assigned
        if (snapPoint == null)
        {
            snapPoint = transform;
        }
    }

    /// <summary>
    /// Attempts to snap an object into this slot if it is within range and passes restrictions.
    /// </summary>
    public bool TrySlotObject(GameObject obj)
    {
        if (isOccupied || obj == null) return false;

        // Check tag restriction if specified
        if (!string.IsNullOrEmpty(requiredTag))
        {
            if (!obj.CompareTag(requiredTag))
            {
                return false;
            }
        }

        // Check distance between the object and the snap point
        float distance = Vector3.Distance(snapPoint.position, obj.transform.position);
        
        if (distance <= snapRadius)
        {
            SnapIntoPlace(obj);
            return true;
        }

        return false;
    }

    private void SnapIntoPlace(GameObject obj)
    {
        isOccupied = true;
        slottedObject = obj;

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Cache original states before overriding
            originalUseGravity = rb.useGravity;
            originalIsKinematic = rb.isKinematic;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity =Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        // Align position with the snap point
        obj.transform.position = snapPoint.position;

        // Align rotation with the snap point plus the custom offset
        Quaternion offsetRotation = Quaternion.Euler(slotRotationOffset);
        obj.transform.rotation = snapPoint.rotation * offsetRotation;

        // Parent the object to the snap point so GetComponentInParent can find this slot later
        obj.transform.SetParent(snapPoint, true);
    }

    /// <summary>
    /// Removes the current object from the slot (e.g., when the player grabs it again).
    /// </summary>
    public void ReleaseFromSlot()
    {
        if (!isOccupied || slottedObject == null) return;

        // Unparent the object from the slot
        slottedObject.transform.SetParent(null, true);

        // Restore original physics and gravity states
        Rigidbody rb = slottedObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = originalUseGravity;
            rb.isKinematic = originalIsKinematic;
        }

        slottedObject = null;
        isOccupied = false;
    }

    // Visualizes the snap radius in the Scene view for easy tuning
    void OnDrawGizmosSelected()
    {
        Transform targetPoint = snapPoint != null ? snapPoint : transform;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(targetPoint.position, snapRadius);
    }
}