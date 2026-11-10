using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 60;
    private int currentHealth;

    [Header("Animation")]
    public Animator animator;
    public float destroyDelay = 5f;   // how long the corpse stays (should be >= death clip length)

    public bool IsDead { get; private set; }

    private AIController m_AI;

    void Awake()
    {
        currentHealth = maxHealth;

        // Find the animator automatically if it wasn't assigned
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        m_AI = GetComponent<AIController>();
    }

    // attacker is optional, so any old calls to TakeDamage(amount) still compile
    public void TakeDamage(int amount, Transform attacker = null)
    {
        // Ignore hits on an enemy that is already dead
        if (IsDead) return;

        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (animator != null)
            animator.SetTrigger("Hit");

        // Survived the hit, so make the enemy aware of whoever hit it
        if (m_AI != null && attacker != null)
            m_AI.OnHit(attacker);
    }

    void Die()
    {
        IsDead = true;

        // Stop the AI brain
        if (m_AI != null)
            m_AI.enabled = false;

        // Stop the agent from moving, then switch it off
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // Turn off colliders so the corpse can't be hit or detected as a player target blocker
        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);   // AIController no longer updates this
            animator.SetTrigger("Die");
            Destroy(gameObject, destroyDelay);
        }
        else
        {
            // No animator, so remove immediately like before
            Destroy(gameObject);
        }
    }
}