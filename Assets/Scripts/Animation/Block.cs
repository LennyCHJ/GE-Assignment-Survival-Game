using UnityEngine;

public class Block : MonoBehaviour
{
    [Header("Stamina")]
    public float blockEnergyPerSecond = 10f;   // drained every second while blocking
    public float minEnergyToStartBlock = 10f;  // needed to raise the shield

    private Animator anim;
    private PlayerStats stats;
    private PlayerMovements movement;
    private bool blocking;
	
    void Start()
    {
        anim = GetComponent<Animator>();
        stats = GetComponentInParent<PlayerStats>();
        movement = GetComponentInParent<PlayerMovements>();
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