using UnityEngine;

public class PhysicsDamage : MonoBehaviour
{
    [Header("Health & Destructible Settings")]
    public int maxHealth = 60;
    private int currentHealth;

    [Header("Reward on Destroy")]
    [Tooltip("Optional item to give to the player's inventory when destroyed (e.g. Wood). Leave blank if none.")]
    public ItemSO itemToDrop;
    public int dropAmount = 5;
    public float destroyDelay = 0f;

    [Header("Damage Settings (Impact)")]
    [Tooltip("Minimum impact velocity required to trigger damage to enemies.")]
    public float minVelocityThreshold = 2f;
    [Tooltip("Multiplier to convert impact velocity magnitude into damage points dealt to enemies.")]
    public float damageMultiplier = 4f;
    [Tooltip("Maximum damage cap dealt to enemies.")]
    public int maxDamageCap = 100;

    [Header("Self-Damage on Impact")]
    [Tooltip("If true, this object also loses health when it collides hard with enemies.")]
    public bool takeDamageOnImpact = true;
    public float selfDamageMultiplier = 2f;

    [Header("Cooldown")]
    public float damageCooldown = 0.2f;
    private float lastDamageTime;

    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    // Called by the player's Attack script or other sources
    public void TakeDamage(int amount, Transform attacker = null)
    {
        if (IsDead) return;

        currentHealth -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage. Current health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            DestroyObject();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (IsDead) return;

        // Get the speed/velocity of the impact
        float impactVelocity = collision.relativeVelocity.magnitude;

        // Ignore impacts that are too slow
        if (impactVelocity < minVelocityThreshold)
            return;

        // Check if we hit an enemy
        EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>() 
                               ?? collision.gameObject.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null && !enemyHealth.IsDead)
        {
            // Prevent rapid duplicate hits on the same bounce
            if (Time.time >= lastDamageTime + damageCooldown)
            {
                // Deal damage to the enemy
                int damageToEnemy = Mathf.RoundToInt(impactVelocity * damageMultiplier);
                damageToEnemy = Mathf.Clamp(damageToEnemy, 1, maxDamageCap);
                enemyHealth.TakeDamage(damageToEnemy, transform);

                // Take self-damage when hitting an enemy
                if (takeDamageOnImpact)
                {
                    int selfDamage = Mathf.RoundToInt(impactVelocity * selfDamageMultiplier);
                    TakeDamage(selfDamage, collision.transform);
                }

                lastDamageTime = Time.time;
                Debug.Log($"<color=cyan>PhysicsDamage:</color> {gameObject.name} hit {collision.gameObject.name} at velocity {impactVelocity:F1}, dealing {damageToEnemy} damage!");
            }
        }
    }

    void DestroyObject()
    {
        IsDead = true;

        // Give reward item to inventory if assigned
        if (itemToDrop != null)
        {
            Inventory inventory = FindAnyObjectByType<Inventory>();
            if (inventory != null)
            {
                inventory.AddItem(itemToDrop, dropAmount);
                Debug.Log($"Destroyed {gameObject.name}! Added {dropAmount}x {itemToDrop.ItemName} to inventory.");
            }
            else
            {
                Debug.LogWarning("PhysicsDamage: Inventory script not found in scene to add reward item!");
            }
        }

        // Disable colliders so the player can't keep interacting with the destroyed object
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        Destroy(gameObject, destroyDelay);
    }
}