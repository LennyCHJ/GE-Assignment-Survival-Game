
using UnityEngine;

public class StoreHeldItem : MonoBehaviour
{
    [Header("References")]
    public PlayerRaycast playerRaycast;
    public Inventory playerInventory;

    [Header("Input")]
    public KeyCode storeKey = KeyCode.G;

    void Update()
    {
        if (!Input.GetKeyDown(storeKey))
            return;

        // Check if the player is holding an object
        GameObject heldObject = playerRaycast.HeldObject;

        if (heldObject == null)
            return;

        // Get the item's ScriptableObject from ObjectGrabbable
        ObjectGrabbable grabbable =
            heldObject.GetComponent<ObjectGrabbable>();

        if (grabbable == null || grabbable.itemToStore == null)
        {
            Debug.LogWarning("This object has no item assigned!");
            return;
        }

        // Add the item to the inventory
        playerInventory.AddItem(
            grabbable.itemToStore,
            grabbable.itemAmount
        );

        // Destroy the world object after storing it
        Destroy(heldObject);

        Debug.Log("Stored item: " + grabbable.itemToStore.ItemName);
    }
}
