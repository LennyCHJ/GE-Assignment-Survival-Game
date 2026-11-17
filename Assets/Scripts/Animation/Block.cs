using UnityEngine;

public class Block : MonoBehaviour
{
    [Header("Stamina")]
    public float blockEnergyPerSecond = 10f;   // drained every second while blocking
    public float minEnergyToStartBlock = 10f;  // needed to raise the shield

    // --- NEW ---
    [Header("Sound")]
    public AudioClip blockRaiseClip;                          // plays when the shield is raised
    [Range(0f, 1f)] public float blockRaiseVolume = 1f;       // base volume before the settings slider is applied
    public AudioClip blockedClip;                             // plays when an enemy attack is successfully blocked
    [Range(0f, 1f)] public float blockedVolume = 1f;          // base volume before the settings slider is applied

    private Animator anim;
    private PlayerStats stats;
    private PlayerMovements movement;
    private bool blocking;
    private bool wasBlocking;   // NEW: used to detect the moment the shield goes up
	
    void Start()
    {
        anim = GetComponent<Animator>();
        stats = GetComponentInParent<PlayerStats>();
        movement = GetComponentInParent<PlayerMovements>();
    }

    // --- NEW: called by the enemy (AIController) when its attack is blocked ---
    public void PlayBlockedSound()
    {
        if (movement != null)
            movement.PlaySfx(blockedClip, blockedVolume);
    }

    void Update()
	{
        bool wantsBlock = Input.GetMouseButton(1) &&
                          (movement == null || !movement.inventoryToggle);

        if (!wantsBlock)
        {
            blocking = false;
        }
        else if (stats != null)
        {
            // Needs some energy to raise the shield, then keeps blocking until it runs out
            if (blocking)
                blocking = stats.currentEnergy > 0;
            else
                blocking = stats.currentEnergy >= minEnergyToStartBlock;
        }
        else
        {
            blocking = true;
        }

        // --- NEW: play the raise sound once, on the frame the block starts ---
        if (blocking && !wasBlocking && movement != null)
            movement.PlaySfx(blockRaiseClip, blockRaiseVolume);
        wasBlocking = blocking;

        if (blocking && stats != null)
        {
            stats.currentEnergy = Mathf.Max(0, stats.currentEnergy - blockEnergyPerSecond * Time.deltaTime);

            if (movement != null)
                movement.DelayEnergyRegen();
        }

		anim.SetBool("Blocking", blocking);

        if (stats != null)
            stats.isBlocking = blocking;
	}
}