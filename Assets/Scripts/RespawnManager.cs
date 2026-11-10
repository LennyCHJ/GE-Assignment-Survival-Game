using UnityEngine;
using System.Collections;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Starts a timer to respawn a grabbable object after a specified delay.
    /// </summary>
    public void RespawnObjectAfterDelay(ObjectGrabbable grabbable, float delay)
    {
        StartCoroutine(RespawnRoutine(grabbable, delay));
    }

    private IEnumerator RespawnRoutine(ObjectGrabbable grabbable, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (grabbable != null)
        {
            // Reset position and rotation to where it originally spawned
            grabbable.transform.position = grabbable.spawnPosition;
            grabbable.transform.rotation = grabbable.spawnRotation;
            grabbable.transform.SetParent(null);

            // Reset physics
            Rigidbody rb = grabbable.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = false;
                rb.useGravity = true;
            }

            // Re-enable colliders
            Collider[] colliders = grabbable.GetComponentsInChildren<Collider>();
            foreach (var col in colliders)
            {
                col.enabled = true;
            }

            // Reactivate the object in the world
            grabbable.gameObject.SetActive(true);
            Debug.Log("Respawned object: " + grabbable.gameObject.name);
        }
    }
}