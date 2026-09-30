using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public GameObject InventoryCanvas;
	
	public void Awake()
	{
		InventoryCanvas.SetActive(false);
	}
	
	public void Update()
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