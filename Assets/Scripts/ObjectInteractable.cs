using UnityEngine;
using TMPro;

public class ObjectInteractable : MonoBehaviour
{
    [Header("Item Settings")]
    public ItemSO itemToGive;
    public int itemAmount = 1;

    [Header("Interaction Settings")]
    public float interactionRange = 3f;
    public KeyCode interactionKey = KeyCode.E;
    public bool destroyOnInteract = true;

    [Header("UI Settings")]
    [Tooltip("Drag the exact TextMeshProUGUI component from inside your EKeyControl prefab here, or leave blank to auto-detect.")]
    public TextMeshProUGUI promptText;
    
    [Tooltip("The text to display on the screen prompt when close.")]
    public string promptMessage = "Interact";

    private Transform playerTransform;
    private Inventory inventoryScript;
    private static string originalPromptText = "";
    private static bool hasStoredOriginalText = false;

    // Tracks which interactable currently owns the prompt UI to prevent objects from fighting each other
    private static ObjectInteractable currentActiveInteractable;

    void Start()
    {
        FindPlayer();
        inventoryScript = FindAnyObjectByType<Inventory>();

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
            // Claim ownership of the prompt UI
            currentActiveInteractable = this;

            if (inventoryScript.EKeyControl1 != null)
            {
                inventoryScript.EKeyControl1.SetActive(true);

                if (promptText != null)
                {
                    promptText.text = promptMessage;
                }
            }

            if (Input.GetKeyDown(interactionKey))
            {
                Interact();
            }
        }
        else
        {
            // Only hide the prompt if *this* object was the one displaying it
            if (currentActiveInteractable == this)
            {
                HidePrompt();
                currentActiveInteractable = null;
            }
        }
    }

    void Interact()
    {
        if (itemToGive == null) return;

        if (inventoryScript != null)
        {
            inventoryScript.AddItem(itemToGive, itemAmount);
            Debug.Log("Successfully interacted with " + gameObject.name + " and received " + itemAmount + "x " + itemToGive.ItemName);

            if (currentActiveInteractable == this)
            {
                HidePrompt();
                currentActiveInteractable = null;
            }

            if (destroyOnInteract)
            {
                Destroy(gameObject);
            }
        }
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
        if (currentActiveInteractable == this)
        {
            HidePrompt();
            currentActiveInteractable = null;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}