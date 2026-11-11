using UnityEngine;

public class TreeHealth : MonoBehaviour
{
    [Header("Tree Stats")]
    public int maxHealth = 60;
    private int currentHealth;

    [Header("Drop Settings")]
    [Tooltip("Drag your Wood ItemSO asset here.")]
    public ItemSO woodItem;
    [Tooltip("Amount of wood given when the tree is chopped down.")]
    public int woodAmount = 5;
    public float destroyDelay = 0f;

    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        currentHealth -= damage;
        Debug.Log($"Tree took {damage} damage. Current health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            CutDownTree();
        }
    }

    void CutDownTree()
    {
        IsDead = true;

        // Give wood to inventory using your existing Inventory script and ItemSO system
        if (woodItem != null)
        {
            Inventory inventory = FindAnyObjectByType<Inventory>();
            if (inventory != null)
            {
                inventory.AddItem(woodItem, woodAmount);
                Debug.Log($"Chopped down tree! Added {woodAmount}x {woodItem.ItemName} to inventory.");
            }
            else
            {
                Debug.LogWarning("TreeHealth: Inventory script not found in scene to add wood!");
            }
        }
        else
        {
            Debug.LogWarning("TreeHealth: Wood ItemSO is not assigned on " + gameObject.name);
        }

        // Disable colliders so the player can't keep hitting the chopped stump
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        // Destroy the tree object
        Destroy(gameObject, destroyDelay);
    }
}