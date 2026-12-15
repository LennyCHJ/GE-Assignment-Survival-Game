using UnityEngine;
using System.Collections.Generic; //Allows us to use lists
using UnityEngine.UI;
using TMPro;

public class Inventory : MonoBehaviour
{
	[Header("Test Items")]
	public ItemSO testItem1;
	public ItemSO testItem2;
	
	[Header("Inventory UI")]
	
	public GameObject inventoryPanel; 
	public GameObject craftingPanel; 
	public Button inventoryTabButton; 
	public Button craftingTabButton;
	
	public GameObject InventoryCanvas;
	
	public Image exitButtonImage;
	public Sprite exitButtonInv;
	public Sprite exitButtonGame;
	private bool exitButtonPressed = false;
	
	public GameObject hotbarObj;
	public GameObject inventorySlotParent;
	public GameObject craftSlotParent;
	public GameObject equipmentSlotParent;
	public Image dragIcon;
	
	//Lists
	private List<InventoryItemSlots> inventorySlots = new List<InventoryItemSlots>();
	private List<InventoryItemSlots> hotbarSlots = new List<InventoryItemSlots>();
	private List<InventoryItemSlots> equipmentSlots = new List <InventoryItemSlots>();
	private List<InventoryItemSlots> allSlots = new List<InventoryItemSlots>();
	
	private InventoryItemSlots draggedSlot = null;
	private bool isBeingDragged = false;
	public PlayerMovements playerMovementVar;
	
	[Header("Crafting UI")]
	
	public List<RecipeSO> basicRecipes = new List<RecipeSO>();
	public List<RecipeSO> furnaceRecipes = new List<RecipeSO>();
	public Transform recipeList;
	public GameObject ingredientList;
	public GameObject recipeButtonPrefab;
	public Button craftButton;
	public GameObject craftReqUI;
	public GameObject ingredientSlotPrefab;
	public GameObject furnaceUI;
	
	[Header("Item Interactors")]
	
	public float pickUpRange = 20f;
	private Item lookAtItem = null;
	public Material highlightMaterial;
	private Material originalMaterial;
	private Renderer lookedAtRenderer;
	
	[Header("Hotbar Visual Changes")]
	private int equippedHotbarIndex = 0;
	public float equippedOpacity = 0.95f;
	public float normalOpacity = 0.60f;
	
	[Header("Item Desc UI")]
	public GameObject ItemDescUI;
	public TextMeshProUGUI showItemName;
	public TextMeshProUGUI showItemDesc;
	public Image showItemImage;
	
	public bool craftMode;
	
	[Header("Equipment UI")]
	public InventoryItemSlots[] equipmentSlotsIndex = new InventoryItemSlots[3];
	public TextMeshProUGUI totalDefenseNum;
	[SerializeField] private GameObject[] armorGameObjects;
	[SerializeField] private Material[] armorMaterial;
	public int totalDefense = 0;
	
	[Header("Hotbar Slot Spawn")]
	public RectTransform hotbarParentObj;  
	public Transform hotbarSpawnIn;          
	public Transform hotbarSpawnOut;
	
	[Header("Hold Item")]
	public Transform handTransform; 
	private GameObject currentHeldItemObj;
	private ItemSO lastActiveHotbarItem = null;
	
	[Header("Key Control")]
	public GameObject GKeyControl;
	public GameObject FKeyControl;
	public GameObject RKeyControl;
	public GameObject EKeyControl1;
	public GameObject EKeyControl2;
	public GameObject EKeyControl3;
	public GameObject QKeyControl;
	public GameObject LMBControl;
	public GameObject LMBControl2;
	
	[Header("Outside Inventory")]
	public GameObject crosshair;
	
	[Header("Placement Settings")]
	public Material highlightPlacement;
	public LayerMask placementLayerMask; // Set this in Inspector to Ground/Terrain/Walls (exclude IgnoreRaycast!)
	public float placeRange = 5f;
	
	private GameObject currentPreviewObj;
	private ItemSO currentPreviewItem;
	private bool isNearFurnace = false;
	
	//[Header("Sound")]
	//public AudioClip clickSFX;
	//public AudioClip errorSFX;
	//public Settings settings;
	
	[HideInInspector]
	public RecipeButton currentSelectedButton;
	public bool isInInventoryUI = false; 
	
    void Awake()
    {
		furnaceUI.SetActive(false);
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
        InventoryCanvas.SetActive(false);
		craftingPanel.SetActive(false);
		GKeyControl.SetActive(false);
		FKeyControl.SetActive(false);
		RKeyControl.SetActive(false);
		EKeyControl1.SetActive(false);
		EKeyControl2.SetActive(false);
		EKeyControl3.SetActive(false);
		QKeyControl.SetActive(false);
		LMBControl.SetActive(false);
		LMBControl2.SetActive(false);
		crosshair.SetActive(true);
		inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<InventoryItemSlots>());
		hotbarSlots.AddRange(hotbarObj.GetComponentsInChildren<InventoryItemSlots>());
		equipmentSlots.AddRange(equipmentSlotParent.GetComponentsInChildren<InventoryItemSlots>());
		
		allSlots.AddRange(inventorySlots);
		allSlots.AddRange(hotbarSlots);
		allSlots.AddRange(equipmentSlots);
		
		OpenInventoryTab();
		CloseInventorySystem();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) || exitButtonPressed)
		{
			ToggleInventory();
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
		
		HandleHotbarSelection();
		HandleDropEquippedItem();
		UpdateHotbarOpacity();
		
		HandleConsumableItem();
		CheckConsumablePrompt();

		UpdateItemDescription();
		UpdatePlayerDefense();
		ArmorCheck();
		
		if (InventoryCanvas == null || !InventoryCanvas.activeInHierarchy)
		{
			HandlePlacement();
		}
		else
		{
			ClearPreview(); // Hide ghost preview if the player opens their inventory
		}
		
		if (hotbarSlots.Count > equippedHotbarIndex)
		{
			ItemSO currentActiveItem = hotbarSlots[equippedHotbarIndex].HasItem() ? hotbarSlots[equippedHotbarIndex].GetItem() : null;
			if (currentActiveItem != lastActiveHotbarItem)
			{
				UpdateHeldItemVisuals(equippedHotbarIndex);
			}
		}
    }
	
	public void ToggleInventory()
	{
		if (InventoryCanvas != null)
			{
				// Determine the new state before toggling it
				bool willBeActive = !InventoryCanvas.activeInHierarchy;
				InventoryCanvas.SetActive(willBeActive);
				crosshair.SetActive(!willBeActive);
				
				if (willBeActive)
				{
					// OPENING: Default to Inventory Tab, move Hotbar IN, populate recipes
					OpenInventoryTab();
					PopulateRecipeList();
				}
				else
				{
					// CLOSING: Move Hotbar OUT and reset states
					CloseInventorySystem();
				}
			}
			else
			{
				// Fallback reset if canvas reference is missing
				currentSelectedButton = null;
				craftMode = false;
			}
			
		// Cursor & State updates
		exitButtonPressed = false;
	}
	
	public void AddItem(ItemSO itemToAdd, int amount)
	{
		int remaining = amount;
		int initialAmount = amount;
		
		// 1. First loop: Try stacking into existing matching items in Hotbar & Inventory only
		foreach (InventoryItemSlots slot in hotbarSlots)
		{
			TryStackItem(slot, itemToAdd, ref remaining);
			if (remaining <= 0) 
				break;
		}
			
		if (remaining > 0)
		{
			foreach (InventoryItemSlots slot in inventorySlots)
			{
				TryStackItem(slot, itemToAdd, ref remaining);
				if (remaining <= 0) 
					break;
			}
		}
		
		// 2. Second loop: Place remaining items into empty Hotbar & Inventory slots only
		if (remaining > 0)
		{
			foreach (InventoryItemSlots slot in hotbarSlots)
			{
				TryPlaceItem(slot, itemToAdd, ref remaining);
				if (remaining <= 0) 
					break;
			}
		}
		
		if (remaining > 0)
		{
			foreach (InventoryItemSlots slot in inventorySlots)
			{
				TryPlaceItem(slot, itemToAdd, ref remaining);
				if (remaining <= 0) break;
			}
		}
		
		// --- NOTIFICATION HANDLED ONCE AT THE END ---
		int successfullyAdded = initialAmount - remaining;
		if (successfullyAdded > 0 && ItemNotifier.Instance != null)
		{
			ItemNotifier.Instance.ShowNotification(itemToAdd.ItemName, successfullyAdded, true, itemToAdd.icon);
		}
		
		// If hotbar and inventory are full (even if equipment slots are open), it won't pick up!
		if (remaining > 0)
		{
			Debug.Log("Inventory is full, could not add " + remaining + " of " + itemToAdd.ItemName);
		}
	}
	
	// Helper methods to keep your code clean and dr
	private void TryStackItem(InventoryItemSlots slot, ItemSO itemToAdd, ref int remaining)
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
			}
		}
	}
	
	private void TryPlaceItem(InventoryItemSlots slot, ItemSO itemToAdd, ref int remaining)
	{
		if (!slot.HasItem())
		{
			int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);
			slot.SetItem(itemToAdd, amountToPlace);
			remaining -= amountToPlace;
		}
	}
	
	private void StartDrag()
	{
		if (Input.GetMouseButtonDown(0))
		{
			InventoryItemSlots hovered = GetDraggedSlot();
			
			// 1. Ensure the slot is valid and actually contains an item
			if (hovered != null && hovered.HasItem() && hovered.GetItem() != null)
			{
				ItemSO item = hovered.GetItem();
				
				// 2. Ensure the item has an icon and dragIcon reference is assigned in the Inspector
				if (item.icon != null && dragIcon != null)
				{
					draggedSlot = hovered;
					isBeingDragged = true;
					
					dragIcon.sprite = item.icon;
					dragIcon.color = new Color(1f, 1f, 1f, 0.5f);
					dragIcon.enabled = true;
				}
				else if (dragIcon == null)
				{
					Debug.LogWarning("Drag Icon is not assigned in the Inventory Inspector!");
				}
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
		
		if (Input.GetMouseButtonUp(0) || !playerMovementVar.inventoryToggle)
		{
			dragIcon.enabled = false;	
			
			draggedSlot = null;
			isBeingDragged = false;
		}
		return null;
	}
	
	// Handles what the inventory slot displays (icons & amount)
	private void HandleDrop(InventoryItemSlots from, InventoryItemSlots to)
	{
		Debug.Log($"HandleDrop called! From: {(from != null ? from.name : "null")} To: {(to != null ? to.name : "null")}");
		
		if (from == to)
			return;
		
		ItemSO itemToEquip = from.GetItem();
		
		// --- CHECK IF TARGET SLOT IS AN EQUIPMENT SLOT ---
		if (to.slotType != SlotTag.None)
		{
			if (itemToEquip == null || itemToEquip.itemTag == SlotTag.None)
			{
				Debug.Log("This item cannot be equipped!");
				return;
			}
			
			// Check if the item's tag matches the slot's specific type (e.g. Helmet slot only takes Helmets)	
			if (itemToEquip.itemTag != to.slotType)
			{
				Debug.Log($"This {itemToEquip.itemTag} doesn't belong in a {to.slotType} slot!");
				return;
			}
			
			// Handle equipping / swapping
			int amountToEquip = from.GetAmount();
			ItemSO existingItem = to.GetItem();
			int existingAmount = to.GetAmount();
			
			from.ClearSlot();
			to.SetItem(itemToEquip, amountToEquip);
			
			if (existingItem != null)
			{
				AddItem(existingItem, existingAmount);
			}
			
			Debug.Log("Successfully equipped: " + itemToEquip.ItemName);
			UpdatePlayerDefense();
			return;
		}
		
		// --- NORMAL INVENTORY STACKING & SWAPPING ---
		if (to.HasItem() && to.GetItem() == from.GetItem())
		{
			int max = to.GetItem().maxStackSize;
			int space = max - to.GetAmount();
			
			if (space > 0)
			{
				int move = Mathf.Min(space, from.GetAmount());
				to.SetItem(to.GetItem(), to.GetAmount() + move);
				from.SetItem(from.GetItem(), from.GetAmount() - move);
				
				if (from.GetAmount() <= 0)
					from.ClearSlot();
				return;
			}
		}
		
		if (to.HasItem())
		{
			ItemSO tempItem = to.GetItem();
			int tempAmount = to.GetAmount();
			
			to.SetItem(from.GetItem(), from.GetAmount());
			from.SetItem(tempItem, tempAmount);
			return;
		}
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
			if (item != null)
			{
				Renderer rend = item.GetComponent<Renderer>();
				if (rend != null)
				{
					FKeyControl.SetActive(true);
					originalMaterial = rend.material;
					rend.material = highlightMaterial;
					lookedAtRenderer = rend;
				}
			}
		}
		else
		{
			FKeyControl.SetActive(false);
		}
	}
	
	
	private void UpdateHotbarOpacity()
	{
		for(int i=0; i < hotbarSlots.Count; i++)
		{
			Image icon = hotbarSlots[i].GetComponent<Image>();
			if (icon != null)
			{
				icon.color = (i == equippedHotbarIndex) ? new Color(0f,1f,1f,1f): new Color(0f,0f,0f,0.5f); 
			}
		}
	}
	
	private void HandleHotbarSelection()
	{
		for(int i=0; i < 6; i++)
		{
			if (Input.GetKeyDown((i+1).ToString()))
			{
				equippedHotbarIndex = i;
				UpdateHotbarOpacity();
				UpdateHeldItemVisuals(equippedHotbarIndex);
			}
		}
	}
	
	private void HandleDropEquippedItem()
	{
		if (!Input.GetKeyDown(KeyCode.Q)) 
			return;
		
		InventoryItemSlots equippedSlot = hotbarSlots[equippedHotbarIndex];
		
		if (!equippedSlot.HasItem())
			return;
		
		ItemSO itemSO = equippedSlot.GetItem();
		GameObject prefab = itemSO.itemPrefab;		
		
		if (prefab == null)
			return;
		
		GameObject dropped = Instantiate(prefab, handTransform.position, handTransform.rotation);
		
		Item item = dropped.GetComponent<Item>();
		item.item = itemSO;
		item.amount = equippedSlot.GetAmount();
		
		equippedSlot.ClearSlot();
		
		if (item.item != null && ItemNotifier.Instance != null)
		{
			ItemNotifier.Instance.ShowNotification(item.item.ItemName, item.amount, false, item.item.icon);
		}
	}
	
	private void UpdateItemDescription()
	{
		InventoryItemSlots hoveredSlot = GetDraggedSlot();
		
		if(craftMode)
		{
			ItemDescUI.SetActive(true);
			craftReqUI.SetActive(true);
		}
		else
		{
			ItemDescUI.SetActive(false);
			craftReqUI.SetActive(false);
		}
		
		if(hoveredSlot != null && !craftMode)
		{
			ItemSO hoveredItem = hoveredSlot.GetItem(); 
				
			if(hoveredItem != null)
			{
				ItemDescUI.SetActive(true);
				showItemName.text = hoveredItem.ItemName;
				showItemDesc.text = hoveredItem.itemDesc;
				showItemImage.sprite = hoveredItem.icon;
				return;
			}
		}
	}
	
	public void UpdateCraftingDescription(RecipeSO recipe)
	{
		if (craftMode)
		{
			if (recipe == null) 
			{
				Debug.LogWarning("Recipe is null!");
				return; 
			}
			
			// Update basic item info
			ItemSO getItem = recipe.itemOutput;
			showItemName.text = recipe.recipeName;
			showItemDesc.text = getItem.itemDesc;
			showItemImage.sprite = recipe.recipeIcon;
			
			// --- CLEAR EXISTING INGREDIENT UI ---
			foreach (Transform child in ingredientList.transform)
			{
				Destroy(child.gameObject);
			}
			
			// --- POPULATE REQUIRED INGREDIENTS ---
			foreach (Recipe ingredientReq in recipe.itemsRequired)
			{
				if (ingredientSlotPrefab != null)
				{
					GameObject slotObj = Instantiate(ingredientSlotPrefab, ingredientList.transform);
					IngredientSlotUI slotUI = slotObj.GetComponent<IngredientSlotUI>();
					
					if (slotUI != null)
					{
						// Check how many of this item the player currently owns across all slots
						int playerAmount = GetTotalItemAmount(ingredientReq.itemSO);
						// Setup the UI display
						slotUI.Setup(ingredientReq.itemSO, ingredientReq.itemAmount, playerAmount);
					}
				}
			}
		}
	}
	
	// Helper method to count how many of a specific ItemSO the player has in their inventory/hotbar
	public int GetTotalItemAmount(ItemSO itemToCount)
	{
		int total = 0;
		foreach (InventoryItemSlots slot in allSlots)
		{
			if (slot.HasItem() && slot.GetItem() == itemToCount)
			{
				total += slot.GetAmount();
			}
		}
		return total;
	}
	
	public void SetNearFurnace(bool state)
	{
		// Only refresh the UI if the state actually changed
		if (isNearFurnace != state)
		{
			isNearFurnace = state;
			PopulateRecipeList();
		}
	}
	
	public void PopulateRecipeList()
	{
		if (recipeList == null || recipeButtonPrefab == null)
		{
			Debug.LogWarning("Recipe List Content or Recipe Button Prefab is not assigned!");
			return;
		}
		
		// Clear any existing buttons first
		foreach (Transform child in recipeList)
		{
			Destroy(child.gameObject);
		}
		
		// Always load basic recipes
		CreateRecipeButtons(basicRecipes);
		
		// Only load furnace recipes if the player is inside the furnace trigger
		if (isNearFurnace)
		{
			CreateRecipeButtons(furnaceRecipes);
		}
		// Force Unity UI to update layout dimensions so buttons don't collapse to 0 size
		LayoutRebuilder.ForceRebuildLayoutImmediate(recipeList as RectTransform);
	}
	
	private void CreateRecipeButtons(List<RecipeSO> recipesToSpawn)
	{
		if (recipesToSpawn == null) 
			return;
		if (recipesToSpawn == furnaceRecipes)
			furnaceUI.SetActive(true);
		
		foreach (RecipeSO recipe in recipesToSpawn)
		{
			if (recipesToSpawn == furnaceRecipes)
				furnaceUI.SetActive(true);
			else
				furnaceUI.SetActive(false);
		
			GameObject buttonObj = Instantiate(recipeButtonPrefab, recipeList);
			buttonObj.SetActive(true);
			
			RecipeButton recipeButtonScript = buttonObj.GetComponent<RecipeButton>();
			if (recipeButtonScript != null)
			{
				recipeButtonScript.Initialize(recipe, this);
			}
		}
	}
	
	public void CraftItem(RecipeSO recipe)
	{
		if (recipe == null) return;
		
		// 1. Verify if player has enough of all required ingredients
		foreach (Recipe ingredientReq in recipe.itemsRequired)
		{
			int playerAmount = GetTotalItemAmount(ingredientReq.itemSO);
			if (playerAmount < ingredientReq.itemAmount)
			{
				Debug.Log("(Buzzer sfx) Not enough ingredients to craft " + recipe.recipeName);
				return;
			}
		}
		
		// 2. Deduct the ingredients from the inventory
		foreach (Recipe ingredientReq in recipe.itemsRequired)
		{
			int remainingToRemove = ingredientReq.itemAmount;
			
			foreach (InventoryItemSlots slot in allSlots)
			{
				if (slot.HasItem() && slot.GetItem() == ingredientReq.itemSO)
				{
					int currentAmount = slot.GetAmount();
					if (currentAmount >= remainingToRemove)
					{
						slot.RemoveAmount(remainingToRemove);
						remainingToRemove = 0;
						break;
					}
					else
					{
						remainingToRemove -= currentAmount;
						slot.ClearSlot();
					}

                if (remainingToRemove <= 0)
                    break;
				}
			}
		}
		
		// 3. Add the crafted item output to inventory
		if (recipe.itemOutput != null)
		{
			AddItem(recipe.itemOutput, recipe.craftOutputAmount);
			Debug.Log("Successfully crafted: " + recipe.recipeName);
		}
		
		// 4. Refresh the crafting description and ingredient amounts UI
		UpdateCraftingDescription(recipe);
	}
	
	//  Equips armor
	public void EquipItem(ItemSO item, int amount = 1)
	{
		if (item == null) return;
		
		int targetIndex = 0;
		
		// Match the item's SlotTag to your equipment array index
		switch (item.itemTag)
		{
			
			case SlotTag.Helmet:
			targetIndex = 0;
			break;
			
			case SlotTag.Chestplate:
            targetIndex = 1;
            break;
			
			case SlotTag.Leggings:
            targetIndex = 2;
            break;
			
			case SlotTag.None:
			default:
			Debug.Log("This item cannot be equipped!");
            return;
		}
		
		if (targetIndex < 0 || targetIndex >= equipmentSlotsIndex.Length) 
			return;
		
		InventoryItemSlots targetSlot = equipmentSlotsIndex[targetIndex];
		
		// If the slot already has an item, return it to the inventory first
		if (targetSlot.HasItem())
		{
			ItemSO oldItem = targetSlot.GetItem();
			int oldAmount = targetSlot.GetAmount();
			AddItem(oldItem, oldAmount);
		}
		
		// Place the new armor piece into its correct designated slot
		targetSlot.SetItem(item, amount);
		Debug.Log("Equipped: " + item.ItemName + " to index: " + targetIndex);
	}
	
	public void ArmorCheck()
	{
		for (int i = 0; i < equipmentSlotsIndex.Length; i++)
		{
			if (i < armorGameObjects.Length && armorGameObjects[i] != null)
			{
				bool hasItem = equipmentSlotsIndex[i].HasItem();
				armorGameObjects[i].SetActive(hasItem);
				if (hasItem)
				{
					ItemSO equippedItem = equipmentSlotsIndex[i].GetItem();
					int matIndex = (int)equippedItem.materialTag;
					
					if (matIndex > 0 && (matIndex - 1) < armorMaterial.Length)
					{
						// Finds renderers on the parent OR any nested child mesh
						Renderer[] renderers = armorGameObjects[i].GetComponentsInChildren<Renderer>(true);
						foreach (Renderer rend in renderers)
						{
							rend.material = armorMaterial[matIndex - 1];
						}
					}
				}
			}
		}
	}
	
	public int GetTotalDefense()
	{
		int defenses = 0;
		foreach (InventoryItemSlots slot in equipmentSlotsIndex)
		{
			if (slot != null && slot.HasItem())
			{
				ItemSO equippedItem = slot.GetItem();
				if (equippedItem != null)
				{
					defenses += equippedItem.defense;
				}
			}
		}
		totalDefense = defenses;
		return totalDefense;
	}
	
	public void UpdatePlayerDefense()
	{
		int currentDefense = GetTotalDefense();
		// Check if you have assigned your UI text component in the Inspector
		if (totalDefenseNum != null)
		{
			totalDefenseNum.text = currentDefense.ToString();
		}
	}

	public void OpenInventoryTab()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		playerMovementVar.inventoryToggle = true;
		
		if (inventoryPanel != null) 
			inventoryPanel.SetActive(true);
		if (craftingPanel != null) 
			craftingPanel.SetActive(false);
		
		exitButtonImage.sprite = exitButtonInv;
		craftMode = false;
		isInInventoryUI = true; // Tell hotbar we are inside the inventory UI (no glow)
		
		// Move Hotbar to the "In" spawn location inside the inventory UI
		MoveHotbarTo(hotbarSpawnIn);
		
		// Style tab buttons...
		if (inventoryTabButton != null)
		{
			inventoryTabButton.transform.localScale = Vector3.one * 1.15f;
			if (inventoryTabButton.targetGraphic is Image invImg) 
				invImg.color = Color.white;
		}
		if (craftingTabButton != null)
		{
			craftingTabButton.transform.localScale = Vector3.one;
			if (craftingTabButton.targetGraphic is Image craftImg) 
				craftImg.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		}
	}
	
	public void OpenCraftingTab()
	{
		if (inventoryPanel != null) 
			inventoryPanel.SetActive(false);
		if (craftingPanel != null) 
			craftingPanel.SetActive(true);
		
		isInInventoryUI = true; // Also inside the menu system, so keep glow disabled here too
		
		// Move Hotbar to the "In" spawn location
		MoveHotbarTo(hotbarSpawnIn);
		
		// Style tab buttons...
		if (craftingTabButton != null)
		{
			craftingTabButton.transform.localScale = Vector3.one * 1.15f;
			if (craftingTabButton.targetGraphic is Image craftImg) 
				craftImg.color = Color.white;
		}
		if (inventoryTabButton != null)
		{
			inventoryTabButton.transform.localScale = Vector3.one;
			if (inventoryTabButton.targetGraphic is Image invImg) 
				invImg.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		}
	}
	
	// Call this when closing your entire inventory canvas/menu
	public void CloseInventorySystem()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		playerMovementVar.inventoryToggle = false;
		
		if (inventoryPanel != null) 
			inventoryPanel.SetActive(false);
		if (craftingPanel != null) 
			craftingPanel.SetActive(false);
		
		exitButtonImage.sprite = exitButtonGame;
		isInInventoryUI = false; // Back to normal gameplay (glow enabled)
		
		// Move Hotbar back to the "Out" gameplay location
		MoveHotbarTo(hotbarSpawnOut);
	}
	
	private void MoveHotbarTo(Transform targetSpawn)
	{
		if (hotbarParentObj != null && targetSpawn != null)
		{
			hotbarParentObj.SetParent(targetSpawn);
			hotbarParentObj.anchoredPosition = Vector2.zero; // Snaps cleanly into place
			hotbarParentObj.localScale = Vector3.one;        // Prevents UI scaling bugs
		}
	}
	
	public void UpdateHeldItemVisuals(int selectedSlot)
	{
		// Make sure we have a valid hand transform and hotbar list
		if (handTransform == null || hotbarSlots.Count == 0) 
			return;
		
		// Get the slot at the selected hotbar index
		if (selectedSlot < 0 || selectedSlot >= hotbarSlots.Count) 
			return;
		
		InventoryItemSlots activeSlot = hotbarSlots[selectedSlot];
		
		// Check if the selected hotbar slot has changed or if we need to refresh
		ItemSO selectedItem = activeSlot.HasItem() ? activeSlot.GetItem() : null;
		
		//Updates slot tracker
		lastActiveHotbarItem = selectedItem;
		
		// Remove the old held item model from the hand
		if (currentHeldItemObj != null)
		{
			Destroy(currentHeldItemObj);
			currentHeldItemObj = null;
		}
		
		// If the slot has an item and has a heldItemPrefab, instantiate it
		if (selectedItem != null && selectedItem.heldItemPrefab != null)
		{
			QKeyControl.SetActive(true);
			currentHeldItemObj = Instantiate(selectedItem.heldItemPrefab, handTransform);
			
			// Reset local position and rotation so it snaps correctly into the hand
			currentHeldItemObj.transform.localPosition = Vector3.zero;
			currentHeldItemObj.transform.localRotation = Quaternion.identity;
			currentHeldItemObj.transform.localScale = Vector3.one;
		}
		else
		{
			QKeyControl.SetActive(false);
		}
	}
	
	private void HandleConsumableItem()
	{
		// Press 'R' to use the item, only during active gameplay (when Inventory Canvas is closed)
		if (Input.GetKeyDown(KeyCode.R) && (InventoryCanvas == null || !InventoryCanvas.activeInHierarchy))
		{
			if (hotbarSlots.Count > equippedHotbarIndex)
			{
				InventoryItemSlots activeSlot = hotbarSlots[equippedHotbarIndex];
				
				if (activeSlot.HasItem())
				{
					ItemSO item = activeSlot.GetItem();
					
					// Check if the item is marked as consumable
					if (item.isConsumable)
					{
						// 1. Increase Player Hunger via PlayerStats script
						PlayerStats stats = FindAnyObjectByType<PlayerStats>();
						if (stats != null)
						{
							stats.currentHunger += item.hungerRestoreAmount;
							
							if (stats.currentHunger > stats.maxHunger)
							{
								stats.currentHunger = stats.maxHunger;
							}
						}
						
						// 2. Safely remove 1 item using your built-in method 
						// (This automatically handles updating the UI or clearing the slot if it hits 0!)
						activeSlot.RemoveAmount(1);
						
						Debug.Log("Consumed: " + item.ItemName);
					}
				}
			}
		}
	}
	
	private void CheckConsumablePrompt()
	{
		if (RKeyControl == null) return;
		
		// Check if the hotbar slot exists and has an item
		bool isConsumableHeld = false;
		
		if (hotbarSlots.Count > equippedHotbarIndex)
		{
			InventoryItemSlots activeSlot = hotbarSlots[equippedHotbarIndex];
			
			if (activeSlot.HasItem())
			{
				ItemSO item = activeSlot.GetItem();
				// Check if the item is marked as consumable
				if (item != null && item.isConsumable)
				{
					isConsumableHeld = true;
				}
			}
		}
		
		// Toggle the UI prompt on or off based on whether a consumable is equipped
		RKeyControl.SetActive(isConsumableHeld);
	}
	
	public bool IsPlayerHoldingRadio()
	{
		if (hotbarSlots.Count > equippedHotbarIndex)
		{
			InventoryItemSlots activeSlot = hotbarSlots[equippedHotbarIndex];
			if (activeSlot.HasItem() && activeSlot.GetItem() != null)
			{
				string itemName = activeSlot.GetItem().ItemName.ToLower();
				if (itemName.Contains("radio"))
				{
					return true;
				}
			}
		}
		return false;
	}
	
	private void HandlePlacement()
	{
		if (hotbarSlots.Count <= equippedHotbarIndex)
		{
			ClearPreview();
			return;
		}
		
		InventoryItemSlots activeSlot = hotbarSlots[equippedHotbarIndex];
		
		// 1. Check if the equipped slot holds a valid placeable item
		if (!activeSlot.HasItem() || !activeSlot.GetItem().isPlaceable || activeSlot.GetItem().placeableObject == null)
		{
			ClearPreview();
			return;
		}
		
		ItemSO item = activeSlot.GetItem();
		
		// 2. Raycast from the center of the camera to find a surface
		Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
		if (Physics.Raycast(ray, out RaycastHit hit, placeRange, placementLayerMask))
		{
			// Create or swap the ghost preview object if needed
			if (currentPreviewObj == null || currentPreviewItem != item)
			{
				CreatePreview(item);
			}
			
			currentPreviewObj.SetActive(true);
			LMBControl.SetActive(true);
			
			Vector3 lookDir = Camera.main.transform.forward;
			lookDir.y = 0;
			
			Quaternion baseRotation = lookDir != Vector3.zero ? Quaternion.LookRotation(lookDir) : Quaternion.identity;
			currentPreviewObj.transform.rotation = baseRotation * Quaternion.Euler(item.rotationOffset);
			
			// 2. Apply the position offset using the final adjusted rotation
			currentPreviewObj.transform.position = hit.point + (currentPreviewObj.transform.rotation * item.placementOffset);
			
			// 3. Place the real object on Left Click (or whichever key you prefer)
			if (Input.GetMouseButtonDown(0))
			{
				Instantiate(item.placeableObject, currentPreviewObj.transform.position, currentPreviewObj.transform.rotation);
				
				// Deduct 1 item from the hotbar (this also triggers your ItemNotifier automatically!)
				activeSlot.RemoveAmount(1);
			}
		}
		else
		{
			// Hide the preview if looking at the sky or out of range
			if (currentPreviewObj != null)
			{
				currentPreviewObj.SetActive(false);
			}
		}
	}
		
	private void CreatePreview(ItemSO item)
	{
		ClearPreview();
		
		currentPreviewItem = item;
		currentPreviewObj = Instantiate(item.placeableObject);
		
		// Disable all colliders on the ghost preview so the raycast doesn't hit the preview itself
		foreach (Collider col in currentPreviewObj.GetComponentsInChildren<Collider>())
		{
			col.enabled = false;
		}
		
		// Apply the highlight material to every mesh on the preview object
		if (highlightPlacement != null)
		{
			foreach (Renderer rend in currentPreviewObj.GetComponentsInChildren<Renderer>())
			{
				rend.material = highlightPlacement;
			}
		}
	}
	
	private void ClearPreview()
	{
		if (currentPreviewObj != null)
		{
			Destroy(currentPreviewObj);
			currentPreviewObj = null;
			currentPreviewItem = null;
			LMBControl.SetActive(false);
		}
	}
}