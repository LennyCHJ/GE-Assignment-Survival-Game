using UnityEngine;
using UnityEngine.UI;

// Add this to any UI Button (Play, Settings, Quit, Respawn, pause menu buttons...).
// It plays a click sound whenever the button is clicked, at the volume set by the SFX slider.
[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] private float clickVolume = 1f;   // base volume before the settings slider is applied

    private Button button;

    // One shared AudioSource for every button. It survives scene changes, so the click
    // is not cut off when the Play button loads the game scene.
    private static AudioSource s_Source;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(PlayClick);
    }

    void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(PlayClick);
    }

    void PlayClick()
    {
        if (clickClip == null) return;

        if (s_Source == null)
        {
            GameObject go = new GameObject("UIClickSound");
            DontDestroyOnLoad(go);

            s_Source = go.AddComponent<AudioSource>();
            s_Source.playOnAwake = false;
            s_Source.spatialBlend = 0f;   // 2D UI sound
        }

        // The Settings script saves the SFX slider (0 to 100) to PlayerPrefs every time it moves,
        // so this always matches the slider. Works on the menu and in the game scene.
        float sfx = PlayerPrefs.GetInt("SavedSFXVolume", 50) / 100f;

        s_Source.PlayOneShot(clickClip, clickVolume * sfx);
    }
}