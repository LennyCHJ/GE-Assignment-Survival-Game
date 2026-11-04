using UnityEngine;

public class ObjectInteractable : MonoBehaviour
{
    [Header("Item Settings")]
    public ItemSO itemToGive;
    public int itemAmount = 1;

    [Header("Interaction Settings")]
    public float interactionRange = 3f;
    public KeyCode interactionKey = KeyCode.E;
    public bool destroyOnInteract = true;

    private Transform playerTransform;

    void Start()
    {
        FindPlayer();
    }

    void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning("ObjectInteractable: Could not find any GameObject with the 'Player' tag in the scene!");
        }
    }

    void Update()
    {
        // If player reference is lost, try finding them again
        if (playerTransform == null)
        {
            FindPlayer();
            if (playerTransform == null) return;
        }

        // Calculate distance using the player's actual world position
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        
        // Uncomment the line below temporarily if you want to test distances in your Console:
        // Debug.Log("Distance to player: " + distance);

        if (distance <= interactionRange)
        {
            // Press E to interact when in range
            if (Input.GetKeyDown(interactionKey))
            {
                Interact();
            }
        }
    }

    void Interact()
    {
        if (itemToGive == null)
        {
            Debug.LogWarning("No ItemSO assigned to ObjectInteractable on " + gameObject.name);
            return;
        }

        // Find the active Inventory script in the scene
        Inventory inventory = FindAnyObjectByType<Inventory>();
        if (inventory != null)
        {
            // Add item to inventory (triggers your ItemNotifier automatically)
            inventory.AddItem(itemToGive, itemAmount);
            Debug.Log("Successfully interacted with " + gameObject.name + " and received " + itemAmount + "x " + itemToGive.ItemName);

            if (destroyOnInteract)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogError("Inventory script not found in the scene!");
        }
    }

    // Draws a yellow sphere in the Scene view to visualize your interaction range
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}