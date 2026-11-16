using UnityEngine;

public class EnemyLoot : MonoBehaviour
{
    [Header("Loot Drop Settings")]
    [Tooltip("Assign the ItemSO you want this enemy to drop upon death.")]
    [SerializeField] private ItemSO itemToDrop;
    
    [Tooltip("The quantity of the item to give to the player.")]
    [SerializeField] private int dropAmount = 1;

    private EnemyHealth enemyHealth;
    private bool hasDropped = false;

    void Start()
    {
        // Cache the EnemyHealth component on this GameObject
        enemyHealth = GetComponent<EnemyHealth>();
        if (enemyHealth == null)
        {
            Debug.LogError("EnemyLoot: No EnemyHealth component found on this GameObject!");
        }
    }

    void Update()
    {
        // Check if the enemy has died and loot hasn't been dropped yet
        if (enemyHealth != null && enemyHealth.IsDead && !hasDropped)
        {
            GiveLootToPlayer();
        }
    }

    void GiveLootToPlayer()
    {
        if (itemToDrop == null)
        {
            Debug.LogWarning("EnemyLoot: No ItemSO assigned to drop on " + gameObject.name);
            hasDropped = true; // Prevent spamming warnings every frame
            return;
        }

        // Find the Inventory script in the scene
        Inventory inventory = FindAnyObjectByType<Inventory>();
        if (inventory != null)
        {
            // Add item to inventory using your existing AddItem system
            inventory.AddItem(itemToDrop, dropAmount);
            Debug.Log($"Enemy defeated! Added {dropAmount}x {itemToDrop.ItemName} to inventory.");
            
            hasDropped = true; // Ensure this only triggers once per enemy life
        }
        else
        {
            Debug.LogError("EnemyLoot: Inventory script not found in the scene!");
        }
    }
}