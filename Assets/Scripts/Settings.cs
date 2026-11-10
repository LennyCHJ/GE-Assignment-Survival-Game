using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    public int sensitivity = 1;
    public int soundEffects = 50;

    public Slider sensitivitySlider;
	public Slider sfxSlider;
	
	public TextMeshProUGUI sensitivityTMP;
	public TextMeshProUGUI sfxTMP;
	
	public string mainMenuName;
	[SerializeField] private GameObject pauseUI;
	[SerializeField] private GameObject gameUI;
	[SerializeField] private GameObject inventoryUI;
	
	public PlayerMovements inventoryCheck;
	public bool isPaused = false;
	
	private bool tempGameUI;
	private bool tempInventoryUI;

    void Start()
    {
		pauseUI.SetActive(false);
		// Load Saved data
		sensitivity = PlayerPrefs.GetInt("SavedMusicVolume", 1);
        soundEffects = PlayerPrefs.GetInt("SavedSFXVolume", 50);
        // 1. Set the slider bounds and starting position from your variables
        sensitivitySlider.minValue = 0.1f;
        sensitivitySlider.maxValue = 5f;
        sensitivitySlider.value = sensitivity; 
		sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 100f;
        sfxSlider.value = soundEffects;

        // 2. Turn on 'Whole Numbers' via code so it only counts clean steps (0, 1, 2... 100)
		sfxSlider.wholeNumbers = true;
		
		sensitivityTMP.text = sensitivitySlider.value.ToString("F1");
		sfxTMP.text = sfxSlider.value.ToString();

        // 3. Listen for changes when the user moves the slider handle
        sensitivitySlider.onValueChanged.AddListener(OnSliderMoved1);
		sfxSlider.onValueChanged.AddListener(OnSliderMoved2);
    }
	
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			PauseAndResume();
		}
	}

    // This function automatically runs and receives the slider's current position
    void OnSliderMoved1(float newValue)
    {
        // 4. FIX: Convert the float value to an int and update your variable!
		sensitivityTMP.text = newValue.ToString("F1");
		
		PlayerPrefs.SetInt("SavedMusicVolume", sensitivity);
        PlayerPrefs.Save();
    }
	
	void OnSliderMoved2(float newValue)
    {
        // 4. FIX: Convert the float value to an int and update your variable!
		soundEffects = (int)newValue;
		 
		sfxTMP.text = newValue.ToString();
		
		PlayerPrefs.SetInt("SavedSFXVolume", soundEffects);
        PlayerPrefs.Save();
    }

    // Clean up listeners when the script is disabled or destroyed
    void OnDestroy()
    {
        if (sensitivitySlider != null)
        {
            sensitivitySlider.onValueChanged.RemoveListener(OnSliderMoved1);
        }
		if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveListener(OnSliderMoved2);
        }
    }
	
	public void PauseAndResume()
    {
        // 1. Toggle the pause state
        isPaused = !isPaused;
        
        Debug.Log($"Is paused? {isPaused}");
        
        if (isPaused)
        {
            // REMEMBER the UI states right before pausing using .activeSelf
            tempGameUI = gameUI.activeSelf;
            tempInventoryUI = inventoryUI.activeSelf;

            // 2. Handle Pause State
            pauseUI.SetActive(true);
            Time.timeScale = 0f;
            
            // Ensure the player can see and use the cursor in the pause menu
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            
            // Disabling other UIs while paused
            gameUI.SetActive(false);
            inventoryUI.SetActive(false);
        }
        else
        {
            // 3. Handle Resume State
            pauseUI.SetActive(false); 
            Time.timeScale = 1f; 
            
            // 4. Handle Cursor visibility based on the inventory state
            bool isInventoryOn = inventoryCheck.inventoryToggle;
            Debug.Log($"Is inventory on? {isInventoryOn}");
            
            Cursor.visible = isInventoryOn;
            Cursor.lockState = isInventoryOn ? CursorLockMode.None : CursorLockMode.Locked;
            
            // RESTORE the UIs to exactly how they were before the pause
            gameUI.SetActive(tempGameUI);
            inventoryUI.SetActive(tempInventoryUI);
        }
    }
	
	
	public void ReturnToMainMenu()
	{
		SceneManager.LoadScene(mainMenuName);
	}
	
	public void ExitGame()
	{
		Application.Quit();
	}
}
