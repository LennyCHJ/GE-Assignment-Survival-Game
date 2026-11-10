using UnityEngine;

public class WinCondition : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the SlottingPosition object here where the antenna is placed.")]
    public SlottingPosition antennaSlot;

    [Header("Win Settings")]
    [Tooltip("Maximum distance from this object required for the player to press E.")]
    public float interactionRange = 3f;

    [Tooltip("The key the player must press to trigger the victory.")]
    public KeyCode winKey = KeyCode.E;

    private Transform playerCameraTransform;

    void Start()
    {
        if (Camera.main != null)
        {
            playerCameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogWarning("WinCondition: Main Camera not found!");
        }
    }

    void Update()
    {
        if (playerCameraTransform == null)
        {
            if (Camera.main != null) playerCameraTransform = Camera.main.transform;
            else return;
        }

        // Check distance between player and this win-condition object
        float distance = Vector3.Distance(transform.position, playerCameraTransform.position);
        if (distance <= interactionRange)
        {
            if (Input.GetKeyDown(winKey))
            {
                AttemptWin();
            }
        }
    }

    void AttemptWin()
    {
        // 1. Check if the Antenna boolean condition is true (placed in the slot)
        bool isAntennaReady = CheckAntennaCondition();

        // 2. Check if the player is currently holding/equipping the Radio
        bool isHoldingRadio = CheckRadioCondition();

        if (isAntennaReady && isHoldingRadio)
        {
            TriggerVictory();
        }
        else
        {
            // Helpful feedback in the console explaining why victory didn't trigger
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
        if (antennaSlot == null)
        {
            Debug.LogWarning("WinCondition: Antenna Slot reference is not assigned in the Inspector!");
            return false;
        }

        // Check if the slot is occupied and contains an antenna
        if (antennaSlot.isOccupied && antennaSlot.slottedObject != null)
        {
            // Check through its ObjectGrabbable item settings or object name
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
        Inventory inventory = FindAnyObjectByType<Inventory>();
        if (inventory != null)
        {
            return inventory.IsPlayerHoldingRadio();
        }
        
        Debug.LogWarning("WinCondition: Inventory script not found in scene!");
        return false;
    }

    void TriggerVictory()
    {
        Debug.Log("VICTORY! Antenna is slotted and Radio is equipped. You win the game!");
        // Add your win screen UI trigger or level loader here later!
    }

    // Visualizes the interaction range in the Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
    }
}