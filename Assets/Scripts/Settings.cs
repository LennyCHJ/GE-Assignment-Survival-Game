using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    public float sensitivity = 1f;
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
	
	private bool tempInventoryUI;

    void Start()
    {
		pauseUI.SetActive(false);
		Time.timeScale = 1f;

		// Load saved data
		sensitivity = PlayerPrefs.GetFloat("SavedSensitivity", 1f);
        soundEffects = PlayerPrefs.GetInt("SavedSFXVolume", 50);

        // Set the slider bounds and starting position
        sensitivitySlider.minValue = 0.1f;
        sensitivitySlider.maxValue = 5f;
        sensitivitySlider.value = sensitivity; 
		sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 100f;
        sfxSlider.value = soundEffects;

		sfxSlider.wholeNumbers = true;
		
		sensitivityTMP.text = sensitivitySlider.value.ToString("F1");
		sfxTMP.text = sfxSlider.value.ToString();

        // Listen for changes when the user moves the slider handle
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

    void OnSliderMoved1(float newValue)
    {
		sensitivity = newValue;
		sensitivityTMP.text = newValue.ToString("F1");
		
		PlayerPrefs.SetFloat("SavedSensitivity", sensitivity);
        PlayerPrefs.Save();
    }
	
	void OnSliderMoved2(float newValue)
    {
		soundEffects = (int)newValue;
		sfxTMP.text = newValue.ToString();
		
		PlayerPrefs.SetInt("SavedSFXVolume", soundEffects);
        PlayerPrefs.Save();
    }

    void OnDestroy()
    {
        if (sensitivitySlider != null)
            sensitivitySlider.onValueChanged.RemoveListener(OnSliderMoved1);
		if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(OnSliderMoved2);
    }
	
	// Toggles pause. Used by the Escape key.
	public void PauseAndResume()
    {
		if (isPaused)
			Resume();
		else
			Pause();
    }

	// Safe to call from a button: does nothing if already paused
	public void Pause()
	{
		if (isPaused) return;
		isPaused = true;

		// Only the inventory needs remembering. The game HUD always comes back on resume.
		tempInventoryUI = inventoryUI != null && inventoryUI.activeSelf;

		pauseUI.SetActive(true);
		Time.timeScale = 0f;

		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;

		if (gameUI != null) gameUI.SetActive(false);
		if (inventoryUI != null) inventoryUI.SetActive(false);
	}

	// Point your settings/pause Close (or Resume) button at this
	public void Resume()
	{
		if (!isPaused) return;
		isPaused = false;

		pauseUI.SetActive(false);
		Time.timeScale = 1f;

		bool isInventoryOn = inventoryCheck != null && inventoryCheck.inventoryToggle;
		Cursor.visible = isInventoryOn;
		Cursor.lockState = isInventoryOn ? CursorLockMode.None : CursorLockMode.Locked;

		// The HUD is always shown during gameplay
		if (gameUI != null) gameUI.SetActive(true);
		if (inventoryUI != null) inventoryUI.SetActive(tempInventoryUI);
	}
	
	public void ReturnToMainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(mainMenuName);
	}
	
	public void ExitGame()
	{
		#if UNITY_EDITOR
				UnityEditor.EditorApplication.isPlaying = false;
				
		#else
				Application.Quit();
		
		#endif
	}
}