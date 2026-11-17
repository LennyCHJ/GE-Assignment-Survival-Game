using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
	// Fired once when the player dies. Passes the player so the game manager knows who to respawn.
	public static event System.Action<PlayerStats> OnDeath;

	[Header("Progression Bar Fills")]
	
	public Image healthBarFill;
	public Image hungerBarFill;
	public Image energyBarFill;
	
	[Header("Statistic Numbers")]
	public int currentHealth = 100;
	[HideInInspector] public int maxHealth;
	public float currentHunger = 100;
	[HideInInspector] public float maxHunger;
	public float currentEnergy = 100;
	[HideInInspector] public float maxEnergy;
	private float regenTimer = 0f;
	
	public TextMeshProUGUI healthNumber;
	[SerializeField] private float regenDelay = 2.0f;

	[Header("Combat")]
	[HideInInspector] public bool isBlocking;
	[Range(-1f, 1f)] public float blockFrontThreshold = 0.3f;

	[Header("Animation")]
	public Animator animator;                    // the Animator that has the Hit and Die triggers
	[HideInInspector] public bool isDead;

	// --- NEW ---
	[Header("Sound")]
	[SerializeField] private AudioClip hitClip;                           // plays when the player takes damage and survives
	[SerializeField, Range(0f, 1f)] private float hitVolume = 1f;         // base volume before the settings slider is applied
	[SerializeField] private AudioClip deathClip;                         // plays once when the player dies
	[SerializeField, Range(0f, 1f)] private float deathVolume = 1f;       // base volume before the settings slider is applied

	// Cached so Respawn can turn them back on
	private PlayerMovements m_Movement;
	private Attack m_Attack;
	private Block m_Block;                       // NEW: used to play the blocked sound
	private Rigidbody m_Rigidbody;
	private Vector3 m_StartPosition;             // fallback spawn if no respawn point is assigned
	
    void Awake()
    {
		maxHealth = currentHealth;
		maxHunger = currentHunger;
		maxEnergy = currentEnergy;

		// Find the animator automatically if it wasn't assigned
		if (animator == null)
			animator = GetComponentInChildren<Animator>();

		m_Movement = GetComponentInParent<PlayerMovements>();
		m_Attack = GetComponentInChildren<Attack>(true);
		m_Block = GetComponentInChildren<Block>(true);   // NEW
		m_Rigidbody = GetComponent<Rigidbody>();
		m_StartPosition = transform.position;
    }

    void Update()
    {
		// Hunger can drain or regenerate health, so it must not run once the player is dead
		if (!isDead)
		{
			Hunger();

			// Starvation can also kill the player, not just enemy hits
			if (currentHealth <= 0)
				Die();
		}

		UpdateBar();
    }

	// Called by enemies. Fully negates the hit if blocking and the attacker is in front.
	public void TakeDamage(int amount, Vector3 attackerPosition)
	{
		// A dead player can't be hurt again
		if (isDead) return;

		if (isBlocking)
		{
			Vector3 toAttacker = attackerPosition - transform.position;
			toAttacker.y = 0;
			toAttacker.Normalize();

			if (Vector3.Dot(transform.forward, toAttacker) > blockFrontThreshold)
			{
				// --- NEW: the hit was really blocked, so play the blocked sound ---
				if (m_Block != null)
					m_Block.PlayBlockedSound();

				return; // blocked, no damage and no flinch
			}
		}
		
		if (amount < 1)
			amount = 1;
		
		currentHealth = Mathf.Max(0, currentHealth - amount);

		if (currentHealth <= 0)
		{
			Die();
		}
		else
		{
			if (animator != null)
				animator.SetTrigger("Hit");

			// --- NEW: hit sound, only when the player survives (a killing blow plays the death sound instead) ---
			if (m_Movement != null)
				m_Movement.PlaySfx(hitClip, hitVolume);
		}
	}

	void Die()
	{
		// Make sure this only ever runs once
		if (isDead) return;
		isDead = true;
		isBlocking = false;
		currentHealth = 0;

		// --- NEW: death sound (played before the movement script is disabled below) ---
		if (m_Movement != null)
			m_Movement.PlaySfx(deathClip, deathVolume);

		if (animator != null)
		{
			animator.ResetTrigger("Hit");   // so a queued flinch can't interrupt the death
			animator.SetTrigger("Die");
		}

		// Stop player control
		if (m_Movement != null)
			m_Movement.enabled = false;

		// Stop attacking (Attack.OnDisable also cancels a swing that hasn't landed yet)
		if (m_Attack != null)
			m_Attack.enabled = false;

		// PlayerMovements no longer runs, so stop any leftover sliding
		if (m_Rigidbody != null)
			m_Rigidbody.linearVelocity = Vector3.zero;

		// Free the mouse so the death screen buttons can be clicked
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;

		// Tell the game manager the player died
		OnDeath?.Invoke(this);
	}

	// Brings the player back without touching the rest of the world.
	// Pass a spawn point, or null to use the position the player started the scene at.
	public void Respawn(Transform spawnPoint)
	{
		Vector3 position = spawnPoint != null ? spawnPoint.position : m_StartPosition;

		// Refill stats
		currentHealth = maxHealth;
		currentHunger = maxHunger;
		currentEnergy = maxEnergy;
		regenTimer = 0f;
		isBlocking = false;
		isDead = false;

		// Move the player and kill any leftover velocity
		if (m_Rigidbody != null)
		{
			m_Rigidbody.linearVelocity = Vector3.zero;
			m_Rigidbody.position = position;
		}
		transform.position = position;

		// Put the animator back into its default state (undoes the death pose and clears triggers)
		if (animator != null)
		{
			animator.Rebind();
			animator.Update(0f);
		}

		// Give control back
		if (m_Movement != null)
			m_Movement.enabled = true;
		if (m_Attack != null)
			m_Attack.enabled = true;

		// PlayerMovements only locks the cursor in Start, so do it here
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}
	
	private void Hunger()
	{
		if (currentHunger < 0)
		{
			currentHunger = 0;
			if (regenTimer >= 0)
				regenTimer -= Time.deltaTime;
			if (regenTimer < 0)
			{
				currentHealth -= 1;
				regenTimer = regenDelay;
			}
		}
		else
		{
			currentHunger -= 0.2f * Time.deltaTime;
			if (currentHunger > 50)
			{
				if (regenTimer >= 0)
					regenTimer -= Time.deltaTime;
				if (regenTimer < 0)
				{
					currentHealth += 1;
					if (currentHealth > maxHealth)
						currentHealth = maxHealth;
					regenTimer = regenDelay;
				}
			}
		}
	}
	
	private void UpdateBar()
	{
		if (healthBarFill != null && maxHealth > 0)
			healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        
        if (healthNumber != null)
			healthNumber.text = currentHealth.ToString();   

        if (hungerBarFill != null && maxHunger > 0)
            hungerBarFill.fillAmount = (float)currentHunger / maxHunger;

        if (energyBarFill != null && maxEnergy > 0)
            energyBarFill.fillAmount = (float)currentEnergy / maxEnergy;
	}
}