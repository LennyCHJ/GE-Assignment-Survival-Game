using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Settings : MonoBehaviour
{
    public int sensitivity = 1;
    public int soundEffects = 50;

    
    public Slider sensitivitySlider;
	public Slider sfxSlider;
	
	public TextMeshProUGUI sensitivityTMP;
	public TextMeshProUGUI sfxTMP;

    void Start()
    {
		// Load Saved data
		sensitivity = PlayerPrefs.GetInt("SavedMusicVolume", 1);
        soundEffects = PlayerPrefs.GetInt("SavedSFXVolume", 50);
        // 1. Set the slider bounds and starting position from your variables
        sensitivitySlider.minValue = 0f;
        sensitivitySlider.maxValue = 2f;
        sensitivitySlider.value = sensitivity; 
		sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 100f;
        sfxSlider.value = soundEffects;

        // 2. Turn on 'Whole Numbers' via code so it only counts clean steps (0, 1, 2... 100)
        sensitivitySlider.wholeNumbers = true;
		sfxSlider.wholeNumbers = true;
		
		sensitivityTMP.text = sensitivitySlider.value.ToString();
		sfxTMP.text = sfxSlider.value.ToString();

        // 3. Listen for changes when the user moves the slider handle
        sensitivitySlider.onValueChanged.AddListener(OnSliderMoved1);
		sfxSlider.onValueChanged.AddListener(OnSliderMoved2);
    }

    // This function automatically runs and receives the slider's current position
    void OnSliderMoved1(float newValue)
    {
        // 4. FIX: Convert the float value to an int and update your variable!
		sensitivityTMP.text = newValue.ToString();
		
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
}
