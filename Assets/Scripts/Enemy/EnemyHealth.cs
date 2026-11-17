using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 60;
    private int currentHealth;

    [Header("Animation")]
    public Animator animator;
    public float destroyDelay = 5f;   // how long the corpse stays (should be >= death clip length)

    // --- NEW ---
    [Header("Sound")]
    [SerializeField] private AudioClip hitClip;                           // plays when the enemy survives a hit
    [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;         // base volume before the settings slider is applied
    [SerializeField] private AudioClip deathClip;                         // plays once when the enemy dies
    [SerializeField, Range(0f, 1f)] private float deathVolume = 1f;       // base volume before the settings slider is applied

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

    // --- NEW: plays a 3D sound at the enemy's position using the SFX slider volume (0 to 100 saved by Settings).
    // PlayClipAtPoint makes its own temporary sound object, so the sound is not cut off
    // when the enemy is destroyed right after dying. ---
    void PlaySfx(AudioClip clip, float volumeScale)
    {
        if (clip == null) return;

        float sfx = PlayerPrefs.GetInt("SavedSFXVolume", 50) / 100f;
        AudioSource.PlayClipAtPoint(clip, transform.position + Vector3.up, volumeScale * sfx);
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

        // --- NEW: hit sound, only when the enemy survives (a killing blow plays the death sound instead) ---
        PlaySfx(hitClip, hitVolume);

        // Survived the hit, so make the enemy aware of whoever hit it
        if (m_AI != null && attacker != null)
            m_AI.OnHit(attacker);
    }

    void Die()
    {
        IsDead = true;

        // --- NEW: death sound, plays once because IsDead blocks any further TakeDamage ---
        PlaySfx(deathClip, deathVolume);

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