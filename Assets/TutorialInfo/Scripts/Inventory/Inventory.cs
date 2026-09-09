using UnityEngine;

public class Inventory : MonoBehaviour
{
	public GameObject InventoryCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        InventoryCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
		{
		if (InventoryCanvas != null)
            {
                // Invert the current active state (true becomes false, false becomes true)
                bool SwapShowHidden = InventoryCanvas.activeSelf;
                InventoryCanvas.SetActive(!SwapShowHidden);
            }
		}
		
    }
}
