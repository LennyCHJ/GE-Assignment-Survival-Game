using UnityEngine;

public class FurnaceTrigger : MonoBehaviour
{
    private Inventory craftingFurnaceToggle; // Replace with the actual name of your crafting script

    void Start()
    {
        // Finds your crafting script in the scene (works even for placed furnaces!)
        craftingFurnaceToggle = FindAnyObjectByType<Inventory>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && craftingFurnaceToggle != null)
        {
            craftingFurnaceToggle.SetNearFurnace(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && craftingFurnaceToggle != null)
        {
            craftingFurnaceToggle.SetNearFurnace(false);
        }
    }
}