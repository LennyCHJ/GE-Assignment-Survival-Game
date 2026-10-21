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
	private int maxHealth;
	public float currentHunger = 100;
	private float maxHunger;
	public float currentEnergy = 100;
	private float maxEnergy;
	
	public TextMeshProUGUI healthNumber;
	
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
        UpdateBar();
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
