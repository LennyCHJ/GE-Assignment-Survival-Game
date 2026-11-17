using UnityEngine;

// Plays one clip on a loop for as long as the scene is loaded.
// Use it for music or for a level's ambience.
public class LoopingAudio : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    [Tooltip("Tick this to make the volume also follow the SFX/Music slider in Settings (good for ambience). " +
             "Leave it off for music, since there is no music slider yet.")]
    [SerializeField] private bool followMusicSlider = false;

    [Tooltip("Seconds to fade in when the scene starts. 0 = start at full volume right away.")]
    [SerializeField] private float fadeInTime = 1.5f;

    public Settings settings;
    private AudioSource source;
    private float fade;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.loop = true;            // Plays again as soon as it reaches the end
        source.playOnAwake = false;
        source.spatialBlend = 0f;      // 2D, same volume everywhere in the scene

        fade = fadeInTime > 0f ? 0f : 1f;
        
        // Set initial volume to 0 if fading in so there's no loud "pop" on frame 1
        source.volume = fadeInTime > 0f ? 0f : volume;
    }

    void Start()
    {
        if (clip != null)
            source.Play();
    }

    void Update()
    {
        // Safely apply settings if assigned (using 100f to avoid integer division)
        if (settings != null)
            volume = settings.music / 100f;

        // Unscaled time, so the fade still works if Time.timeScale is 0
        if (fade < 1f && fadeInTime > 0f)
            fade = Mathf.Clamp01(fade + Time.unscaledDeltaTime / fadeInTime);

        float v = volume * fade;

        // Updated every frame so moving the slider changes the volume right away
        if (followMusicSlider)
            v *= PlayerPrefs.GetInt("SavedMusicVolume", 50) / 100f;

        source.volume = v;
    }
}
