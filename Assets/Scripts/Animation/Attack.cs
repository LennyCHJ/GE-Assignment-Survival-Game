using UnityEngine;

public class Attack : MonoBehaviour
{
    [Header("Attack Settings")]
    public Transform attackPoint;      // empty object in front of the player
    public LayerMask attackableMask;   // LayerMask for enemies and physics objects
    public float attackRange = 1.2f;
    public int attackDamage = 20;
    public float damageDelay = 0.3f;   // seconds into the swing when the hit lands

    [Header("Stamina")]
    public float attackEnergyCost = 15f;

    // --- NEW ---
    [Header("Sound")]
    public AudioClip attackClip;                          // swing sound
    [Range(0f, 1f)] public float attackSoundVolume = 1f;  // base volume before the settings slider is applied

    private Animator anim;
    private PlayerStats stats;
    private PlayerMovements movement;
    
    void Start()
    {
        anim = GetComponent<Animator>();
        stats = GetComponentInParent<PlayerStats>();
        movement = GetComponentInParent<PlayerMovements>();
    }

    // If the player dies and this script is disabled, don't let a pending swing still hit
    void OnDisable()
    {
        CancelInvoke();
    }

    void Update()
    {
        if (movement != null && movement.inventoryToggle) return;

        bool blocking = stats != null && stats.isBlocking;
        bool hasEnergy = stats == null || stats.currentEnergy >= attackEnergyCost;
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);

        if (Input.GetMouseButtonDown(0) &&
            !blocking &&
            hasEnergy &&
            !state.IsName("Attack") &&
            !anim.IsInTransition(0))
        {
            anim.SetTrigger("Attack");
            Invoke(nameof(DealDamage), damageDelay);

            // --- NEW: swing sound, uses the player's SFX source and the settings slider ---
            if (movement != null)
                movement.PlaySfx(attackClip, attackSoundVolume);

            if (stats != null)
            {
                stats.currentEnergy = Mathf.Max(0, stats.currentEnergy - attackEnergyCost);
                if (movement != null)
                    movement.DelayEnergyRegen();
            }
        }
    }

    // Can also be called from an Animation Event on the swing frame instead of Invoke
    public void DealDamage()
    {
        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + transform.forward;

        // Tell whoever/whatever hit it who the attacker is
        Transform attacker = stats != null ? stats.transform : transform;

        Collider[] hits = Physics.OverlapSphere(origin, attackRange, attackableMask);
        foreach (Collider hit in hits)
        {
            // 1. Check if it's an Enemy
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage, attacker);
                continue;
            }

            // 2. Check if it's a PhysicsDamage object (Trees, breakables, rocks, etc.)
            PhysicsDamage physicsObj = hit.GetComponentInParent<PhysicsDamage>();
            if (physicsObj != null && !physicsObj.IsDead)
            {
                physicsObj.TakeDamage(attackDamage, attacker);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + transform.forward;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, attackRange);
    }
}