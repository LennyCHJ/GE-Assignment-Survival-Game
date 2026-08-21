using UnityEngine;
using UnityEngine.UI;

public class HungerSystem : MonoBehaviour
{
	[SerializeField] private Image hungerBar;
	[SerializeField] private Image healthBar;
	
	public float hunger = 100f;
	float maxHunger = 100f;
	public float health = 100f;
	float maxHealth = 100f;
	
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
		hunger -= 2f * Time.deltaTime;
		
		if (Input.GetKeyDown(KeyCode.P))
		{
			Eaten();
		}
		
		if (Input.GetKeyDown(KeyCode.O))
		{
			hunger -= 20f;
		}

		hunger = Mathf.Clamp(hunger, 0f, maxHunger);
		hungerBar.fillAmount = hunger / maxHunger;
		
		health = Mathf.Clamp(health, 0f, maxHealth);
		healthBar.fillAmount = health / maxHealth;
		
		
		if (hunger <= 0)
		{
			Starve();
		}
		
		if (hunger > 50f)
		{
			health += 1f * Time.deltaTime;
		}
		
		
    }
	
	void Eaten()
	{
		hunger += 10f;
	}
	
	void Starve()
	{
		health -= 1f * Time.deltaTime;
	}
		
}
