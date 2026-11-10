using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
	[Header("UI")]
	public GameObject gameOverUI;

	[Header("Settings")]
	public float deathScreenDelay = 2f;   // seconds to let the death animation play before the screen shows
	public string mainMenuName;

	[Header("Respawn")]
	public Transform respawnPoint;        // empty object where the player comes back. Empty = original start position

	private PlayerStats m_Player;         // remembered when the player dies

	void Start()
	{
		Time.timeScale = 1f;
		if (gameOverUI != null)
			gameOverUI.SetActive(false);
	}

	void OnEnable()
	{
		PlayerStats.OnDeath += OnPlayerDeath;
	}

	void OnDisable()
	{
		PlayerStats.OnDeath -= OnPlayerDeath;
	}

	// Runs the moment the player dies, then waits so the death animation is visible
	void OnPlayerDeath(PlayerStats player)
	{
		m_Player = player;
		Invoke(nameof(gameOver), deathScreenDelay);
	}

	public void gameOver()
	{
		if (gameOverUI != null)
			gameOverUI.SetActive(true);
	}

	// Brings the player back at the respawn point. The scene is NOT reloaded,
	// so enemies, pickups and everything else keep their current state.
	public void respawn()
	{
		Time.timeScale = 1f;

		if (gameOverUI != null)
			gameOverUI.SetActive(false);

		if (m_Player != null)
			m_Player.Respawn(respawnPoint);
	}

	public void mainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(mainMenuName);
	}

	public void quit()
	{
		#if UNITY_EDITOR
				UnityEditor.EditorApplication.isPlaying = false;
				
		#else
				Application.Quit();
		
		#endif
	}
}