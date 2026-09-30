using UnityEngine;
using System.Collections.Generic; //Allows us to use lists
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
	[Header("Test Items")]
	public ItemSO testItem1;
	public ItemSO testItem2;
	
	[Header("Inventory UI")]
	
	public GameObject InventoryCanvas;
	
	public GameObject hotbarObj;
	public GameObject inventorySlotParent;
	public Image dragIcon;
	
	private List<InventoryItemSlots> inventorySlots = new List<InventoryItemSlots>();
	private List<InventoryItemSlots> hotbarSlots = new List<InventoryItemSlots>();
	private List<InventoryItemSlots> allSlots = new List<InventoryItemSlots>();
	
	private InventoryItemSlots draggedSlot = null;
	private bool isBeingDragged = false;
	public PlayerMovements playerMovementVar;
	
	[Header("Item Interactors")]
	
	public float pickUpRange = 20f;
	private Item lookAtItem = null;
	public Material highlightMaterial;
	private Material originalMaterial;
	private Renderer lookedAtRenderer;
	
    void Awake()
    {
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
        InventoryCanvas.SetActive(false);
		inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<InventoryItemSlots>());
		hotbarSlots.AddRange(hotbarObj.GetComponentsInChildren<InventoryItemSlots>());
		
		allSlots.AddRange(inventorySlots);
		allSlots.AddRange(hotbarSlots);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
		{
			if (InventoryCanvas != null)
            {
                InventoryCanvas.SetActive(!InventoryCanvas.activeInHierarchy);
				
				//Locks and unlocks coursor
				Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
				Cursor.visible = !Cursor.visible;
				playerMovementVar.inventoryToggle = Cursor.visible;
            }
		}
		
		if (Input.GetKeyDown(KeyCode.O))
		{
			AddItem(testItem1, 1);
		}
		else if (Input.GetKeyDown(KeyCode.P))
		{
			AddItem(testItem2, 1);
		}
		
		DetectLookedAtItem();
		PickUp();
		
		StartDrag();
		UpdateDragItemPosition();
		EndDrag();
    }
	
	public void AddItem(ItemSO itemToAdd, int amount)
	{
		int remaining = amount;
		
		foreach(InventoryItemSlots slot in allSlots)
		{
			if (slot.HasItem() && slot.GetItem() == itemToAdd)
			{
				int currentAmount = slot.GetAmount();
				int maxStack = itemToAdd.maxStackSize;
				
				if (currentAmount < maxStack)
				{
					int spaceLeft = maxStack - currentAmount;
					int amountToAdd = Mathf.Min(spaceLeft, remaining);
					
					slot.SetItem(itemToAdd, currentAmount + amountToAdd);
					remaining -= amountToAdd;
					
					if (remaining <= 0)
						return;
				}
			}
		}
		
		foreach(InventoryItemSlots slot in allSlots)
		{
			if (!slot.HasItem())
			{
				int amountToPlace = Mathf.Min(itemToAdd.maxStackSize , remaining);
				slot.SetItem(itemToAdd, amountToPlace);
				remaining -= amountToPlace;
				
				if (remaining <= 0)
					return;
			}
		}
		
		if (remaining > 0)
		{
			Debug.Log("Inventory is full, could not add " + remaining + " of " + itemToAdd.ItemName);
		}
	}
	private void StartDrag()
	{
		if (Input.GetMouseButtonDown(0))
		{
			InventoryItemSlots hovered = GetDraggedSlot();
			
			if (hovered != null && hovered.GetItem().icon)
			{
				draggedSlot = hovered;
				isBeingDragged = true;
				
				dragIcon.sprite = hovered.GetItem().icon;
				dragIcon.color = new Color(1f, 1f, 1f, 0.5f);
				dragIcon.enabled = true;
			}
		}
	}
	
	private void EndDrag()
	{
		if ((Input.GetMouseButtonUp(0) || !playerMovementVar.inventoryToggle) && isBeingDragged)
		{
			InventoryItemSlots hovered = GetDraggedSlot();
			
			if (hovered != null)
			{
				HandleDrop(draggedSlot, hovered);
				
				dragIcon.enabled = false;
				
				draggedSlot = null;
				isBeingDragged = false;
			}
		}
	}
	
	private InventoryItemSlots GetDraggedSlot()
	{
		foreach(InventoryItemSlots s in allSlots)
		{
			if (s.hoveringItem)
				return s;
		}
		
		dragIcon.enabled = false;
		draggedSlot = null;
		isBeingDragged = false;
		return null;
	}
	
	private void HandleDrop(InventoryItemSlots from, InventoryItemSlots to)
	{
		if (from == to)
			return;
		
		// Item stacking
		if(to.HasItem() && to.GetItem() == from.GetItem())
		{
			int max = to.GetItem().maxStackSize;
			int space = max - to.GetAmount();
			
			if (space > 0)
			{
				int move = Mathf.Min(space, from.GetAmount());
				
				to.SetItem(to.GetItem(), to.GetAmount() + move);
				from.SetItem(from.GetItem(), from.GetAmount() - move);
				
				if (from.GetAmount() <= 0);
					from.ClearSlot();
				return;
			}
		}
		
		// Different Item
		if (to.HasItem())
		{
			ItemSO tempItem = to.GetItem();
			int tempAmount = to.GetAmount();
			
			to.SetItem(from.GetItem(), from.GetAmount());
			from.SetItem(tempItem, tempAmount);
			return;
		}
		
		// Empty Slot
		to.SetItem(from.GetItem(), from.GetAmount());
		from.ClearSlot();
	}
	
	private void UpdateDragItemPosition()
	{
		if (isBeingDragged)
		{
			// Aligning with the canvas transformation
			Canvas canvas = dragIcon.canvas;
			RectTransform canvasRect = canvas.transform as RectTransform;
			RectTransform itemRect = dragIcon.transform as RectTransform;
			
			if (canvasRect != null && itemRect != null)
			{
				// Convert mouse screen position to local canvas position
				RectTransformUtility.ScreenPointToLocalPointInRectangle(
				canvasRect, 
				Input.mousePosition, 
				canvas.worldCamera, 
				out Vector2 localPoint
				);
				
				// Calculate the item's half-width and half-height to act as its "collider thickness"
				float halfWidth = itemRect.rect.width / 2f;
				float halfHeight = itemRect.rect.height / 2f;
				
				// Subtract the item's size from the canvas boundaries so the EDGES stop, not the center pivot
				float minX = canvasRect.rect.xMin + halfWidth;
				float maxX = canvasRect.rect.xMax - halfWidth;
				float minY = canvasRect.rect.yMin + halfHeight;
				float maxY = canvasRect.rect.yMax - halfHeight;
				
				// Clamp positions
				float clampedPosX = Mathf.Clamp(localPoint.x, minX, maxX);
				float clampedPosY = Mathf.Clamp(localPoint.y, minY, maxY);
				itemRect.localPosition = new Vector3(clampedPosX, clampedPosY, 0);
			}
        }
	}
	
	private void PickUp()
	{
		if(lookedAtRenderer != null && Input.GetKeyDown(KeyCode.F))
		{
			Item item = lookedAtRenderer.GetComponent<Item>();
			if (item != null)
			{
				AddItem(item.item, item.amount);
				Destroy(item.gameObject);
			}
		}
	}
	
	private void DetectLookedAtItem()
	{
		if (lookedAtRenderer != null)
		{
			lookedAtRenderer.material = originalMaterial;
			lookedAtRenderer = null;
			originalMaterial = null;
		}
		
		Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
		if (Physics.Raycast(ray, out RaycastHit hit, pickUpRange))
		{
			Item item = hit.collider.GetComponent<Item>();
			if(item != null)
			{
				Renderer rend = item.GetComponent<Renderer>();
				if (rend != null)
				{
					originalMaterial = rend.material;
					rend.material = highlightMaterial;
					lookedAtRenderer = rend;
				}
			}
		}
	}
}
