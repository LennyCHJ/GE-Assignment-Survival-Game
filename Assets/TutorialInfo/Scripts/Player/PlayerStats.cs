using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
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
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
		maxHealth = currentHealth;
		maxHunger = currentHunger;
		maxEnergy = currentEnergy;
    }

    // Update is called once per frame
    void Update()
    {
        Hunger();
		UpdateBar();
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
