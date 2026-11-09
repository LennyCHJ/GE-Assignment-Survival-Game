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
    [Tooltip("Leave blank to accept any object. If filled, the object's name must contain this text (case-insensitive) to be slotted.")]
    public string requiredNameFilter = "";

    [Header("Slot Status")]
    [Tooltip("Indicates whether an object is currently slotted here.")]
    public bool isOccupied = false;
    
    [Tooltip("Reference to the object currently resting in this slot.")]
    public GameObject slottedObject;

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

        // Check name restriction if specified
        if (!string.IsNullOrEmpty(requiredNameFilter))
        {
            // Case-insensitive check if the object's name contains the filter text
            if (!obj.name.ToLower().Contains(requiredNameFilter.ToLower()))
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

        // Align position with the snap point
        obj.transform.position = snapPoint.position;

        // Align rotation with the snap point plus the custom offset
        Quaternion offsetRotation = Quaternion.Euler(slotRotationOffset);
        obj.transform.rotation = snapPoint.rotation * offsetRotation;

        // Disable physics so the object stays locked in place
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    /// <summary>
    /// Removes the current object from the slot (e.g., when the player grabs it again).
    /// </summary>
    public void ReleaseFromSlot()
    {
        if (!isOccupied || slottedObject == null) return;

        // Re-enable physics when the object is picked back up
        Rigidbody rb = slottedObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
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