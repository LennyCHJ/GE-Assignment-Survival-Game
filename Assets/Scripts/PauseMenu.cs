using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
	public string mainMenuName = "MainMenu";
	[SerializeField] private GameObject pauseUI;
	[SerializeField] private GameObject gameUI;
	[SerializeField] private GameObject inventoryUI;
	
	public PlayerMovements inventoryCheck;
	public bool isPaused = false;
	
	private bool tempGameUI;
	private bool tempInventoryUI;
	
	void Awake()
	{
		pauseUI.SetActive(false);
	}
	
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			PauseAndResume();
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
        #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;

            #else
                    Application.Quit();

            #endif
	}
}
