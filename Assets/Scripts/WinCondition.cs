using UnityEngine;
using TMPro;

public class WinCondition : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the SlottingPosition object here where the antenna is placed.")]
    public SlottingPosition antennaSlot;

    [Header("UI Settings")]
    [Tooltip("Drag the exact TextMeshProUGUI component from inside your EKeyControl prefab here.")]
    public TextMeshProUGUI promptText;

    [Tooltip("The text to display on the screen prompt when close.")]
    public string promptMessage = "Press E to Win";

    [Header("Victory Screen Settings")]
    [Tooltip("Drag your Victory Screen UI Canvas GameObject here.")]
    public GameObject victoryScreenCanvas;

    [Header("Win Settings")]
    [Tooltip("Maximum distance from this object required for the player to press E.")]
    public float interactionRange = 3f;

    [Tooltip("The key the player must press to trigger the victory.")]
    public KeyCode winKey = KeyCode.E;

    private Transform playerTransform;
    private Inventory inventoryScript;
    private string originalPromptText = "";
    private bool hasStoredOriginalText = false;

    void Start()
    {
        FindPlayer();
        inventoryScript = FindAnyObjectByType<Inventory>();

        // Ensure victory screen is hidden at start
        if (victoryScreenCanvas != null)
        {
            victoryScreenCanvas.SetActive(false);
        }

        if (promptText == null && inventoryScript != null && inventoryScript.EKeyControl1 != null)
        {
            promptText = inventoryScript.EKeyControl1.GetComponentInChildren<TextMeshProUGUI>();
        }

        if (promptText != null && !hasStoredOriginalText)
        {
            originalPromptText = promptText.text;
            hasStoredOriginalText = true;
        }
    }

    void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning("WinCondition: Could not find any GameObject with the 'Player' tag in the scene!");
        }
    }

    void Update()
    {
        if (playerTransform == null)
        {
            FindPlayer();
            if (playerTransform == null) return;
        }

        if (inventoryScript == null)
        {
            inventoryScript = FindAnyObjectByType<Inventory>();
            return;
        }

        if (promptText == null && inventoryScript.EKeyControl1 != null)
        {
            promptText = inventoryScript.EKeyControl1.GetComponentInChildren<TextMeshProUGUI>();
            if (promptText != null && !hasStoredOriginalText)
            {
                originalPromptText = promptText.text;
                hasStoredOriginalText = true;
            }
        }

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= interactionRange)
        {
            if (inventoryScript.EKeyControl1 != null)
            {
                inventoryScript.EKeyControl1.SetActive(true);

                if (promptText != null)
                {
                    promptText.text = promptMessage;
                }
            }

            if (Input.GetKeyDown(winKey))
            {
                AttemptWin();
            }
        }
        else
        {
            HidePrompt();
        }
    }

    void AttemptWin()
    {
        bool isAntennaReady = CheckAntennaCondition();
        bool isHoldingRadio = CheckRadioCondition();

        if (isAntennaReady && isHoldingRadio)
        {
            TriggerVictory();
        }
        else
        {
            // Trigger tips via TipManager based on what is missing
            if (TipManager.Instance != null)
            {
                if (!isAntennaReady && !isHoldingRadio)
                {
                    TipManager.Instance.ShowTip("I'm not holding the radio!");
                }
                else if (!isAntennaReady)
                {
                    TipManager.Instance.ShowTip("The Antenna isn't receiving any signal, maybe it needs a higher position?");
                }
                else if (!isHoldingRadio)
                {
                    TipManager.Instance.ShowTip("I'm not holding the radio!");
                }
            }
            
            // Keep console logs as a backup
            if (!isAntennaReady && !isHoldingRadio)
            {
                Debug.Log("Cannot win yet: The antenna is not in its slot, and you are not holding the Radio!");
            }
            else if (!isAntennaReady)
            {
                Debug.Log("Cannot win yet: The antenna has not been placed into its slot yet!");
            }
            else if (!isHoldingRadio)
            {
                Debug.Log("Cannot win yet: You must be holding/equipping the Radio in your active hotbar slot!");
            }
        }
    }

    bool CheckAntennaCondition()
    {
        if (antennaSlot == null) return false;

        if (antennaSlot.isOccupied && antennaSlot.slottedObject != null)
        {
            ObjectGrabbable grabbable = antennaSlot.slottedObject.GetComponent<ObjectGrabbable>();
            if (grabbable != null && grabbable.itemToStore != null)
            {
                if (grabbable.itemToStore.ItemName.ToLower().Contains("antenna"))
                    return true;
            }

            if (antennaSlot.slottedObject.name.ToLower().Contains("antenna"))
            {
                return true;
            }
        }

        return false;
    }

    bool CheckRadioCondition()
    {
        if (inventoryScript != null)
        {
            return inventoryScript.IsPlayerHoldingRadio();
        }
        return false;
    }

    void TriggerVictory()
    {
        Debug.Log("You have successfully contacted the outside world!");

        // Enable the victory screen UI canvas, pause the game, and unlock the mouse cursor
        if (victoryScreenCanvas != null)
        {
            victoryScreenCanvas.SetActive(true);
            Time.timeScale = 0f; // Pauses game time (freezes movement, physics, and timers)
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        HidePrompt();
    }

    /// <summary>
    /// Hook this up to your Continue button's OnClick() event in Unity to dismiss the victory screen and resume the game.
    /// </summary>
    public void CloseVictoryScreen()
    {
        if (victoryScreenCanvas != null)
        {
            victoryScreenCanvas.SetActive(false);
        }

        Time.timeScale = 1f; // Resumes game time
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Victory screen closed. Resuming gameplay.");
    }

    void HidePrompt()
    {
        if (inventoryScript != null && inventoryScript.EKeyControl1 != null)
        {
            inventoryScript.EKeyControl1.SetActive(false);

            if (promptText != null && hasStoredOriginalText)
            {
                promptText.text = originalPromptText;
            }
        }
    }

    void OnDisable()
    {
        HidePrompt();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}