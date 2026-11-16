using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [Header("Scene")]
    [Tooltip("Exact name of the game scene. It must be added in File > Build Settings.")]
    [SerializeField] private string gameSceneName = "LevelTest";

    [Header("UI")]
    [Tooltip("Drag the settings UI object here (for example Settings_UI).")]
    [SerializeField] private GameObject settingsUI;

    void Start()
    {
        // The game scene locks and hides the cursor, so make sure the menu has it back
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // In case the player left the game while it was paused
        Time.timeScale = 1f;

        // Settings start hidden
        if (settingsUI != null)
            settingsUI.SetActive(false);
    }

    // Hook this to the Play button's OnClick
    public void OnPlayPressed()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // Hook this to the Settings button's OnClick.
    // First click shows the settings UI, the next click hides it, and so on.
    public void OnSettingsPressed()
    {
        if (settingsUI == null) return;

        settingsUI.SetActive(!settingsUI.activeSelf);
    }

    // Hook this to the Quit button's OnClick
	public void quit()
	{
		#if UNITY_EDITOR
				UnityEditor.EditorApplication.isPlaying = false;
				
		#else
				Application.Quit();
		
		#endif
	}
}