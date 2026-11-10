using UnityEngine;

public class Attack : MonoBehaviour
{
    [Header("Attack Settings")]
    public Transform attackPoint;      // empty object in front of the player
    public LayerMask enemyMask;
    public float attackRange = 1.2f;
    public int attackDamage = 20;
    public float damageDelay = 0.3f;   // seconds into the swing when the hit lands

    [Header("Stamina")]
    public float attackEnergyCost = 15f;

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

        // Tell the enemy who hit it, so it can turn and fight back
        Transform attacker = stats != null ? stats.transform : transform;

        Collider[] hits = Physics.OverlapSphere(origin, attackRange, enemyMask);
        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(attackDamage, attacker);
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