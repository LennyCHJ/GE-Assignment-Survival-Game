using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Settings : MonoBehaviour
{
    public int sensitivity = 1;
    public int soundEffects = 50;
	public int music = 50;

    public Slider sensitivitySlider;
	public Slider sfxSlider;
	public Slider musicSlider;
	
	public TextMeshProUGUI sensitivityTMP;
	public TextMeshProUGUI sfxTMP;
	public TextMeshProUGUI musicTMP;

    void Start()
    {
		// Load Saved data
		sensitivity = PlayerPrefs.GetInt("SavedSensitivity", 1);
        soundEffects = PlayerPrefs.GetInt("SavedSFXVolume", 50);
		music = PlayerPrefs.GetInt("SavedMusicVolume", 50);
        // 1. Set the slider bounds and starting position from your variables
        sensitivitySlider.minValue = 0.1f;
        sensitivitySlider.maxValue = 5f;
        sensitivitySlider.value = sensitivity; 
		sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 100f;
        sfxSlider.value = soundEffects;
		musicSlider.minValue = 0f;
        musicSlider.maxValue = 100f;
        musicSlider.value = music;

        // 2. Turn on 'Whole Numbers' via code so it only counts clean steps (0, 1, 2... 100)
		sfxSlider.wholeNumbers = true;
		musicSlider.wholeNumbers = true;
		
		sensitivityTMP.text = sensitivitySlider.value.ToString("F1");
		sfxTMP.text = sfxSlider.value.ToString();
		musicTMP.text = musicSlider.value.ToString();

        // 3. Listen for changes when the user moves the slider handle
        sensitivitySlider.onValueChanged.AddListener(OnSliderMoved1);
		sfxSlider.onValueChanged.AddListener(OnSliderMoved2);
		musicSlider.onValueChanged.AddListener(OnSliderMoved3);
    }

    // This function automatically runs and receives the slider's current position
    void OnSliderMoved1(float newValue)
    {
        // 4. FIX: Convert the float value to an int and update your variable!
		sensitivityTMP.text = newValue.ToString("F1");
		
		PlayerPrefs.SetInt("SavedSensitivity", sensitivity);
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
	
	void OnSliderMoved3(float newValue)
    {
        // 4. FIX: Convert the float value to an int and update your variable!
		music = (int)newValue;
		 
		musicTMP.text = newValue.ToString();
		
		PlayerPrefs.SetInt("SavedMusicVolume", music);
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
