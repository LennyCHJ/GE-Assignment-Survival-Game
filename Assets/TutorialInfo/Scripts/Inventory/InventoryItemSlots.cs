using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class InventoryItemSlots : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	public bool hoveringItem;
	
	private ItemSO heldItem;
	private int itemAmount;
	
	private Image iconImage;
	private TextMeshProUGUI amountText;
	
	private RecipeSO recipeSelected;
	
	[Header("Slot Type")]
	public SlotTag slotType = SlotTag.None;
	public Sprite defaultIcon;

	private void Awake()
	{
		iconImage = transform.GetChild(0).GetComponent<Image>();
		amountText = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
		UpdateVisuals();
	}
	
	public ItemSO GetItem()
	{
		return heldItem;
	}
	
	public int GetAmount()
	{
		return itemAmount;
	}
	
	public void SetItem(ItemSO item, int amount = 1)
	{
		heldItem = item;
		itemAmount = amount;
		
		UpdateSlots();
	}
	
	public void UpdateSlots()
	{
		if (iconImage == null || amountText == null)
		{
			iconImage = transform.GetChild(0).GetComponent<Image>();
			amountText = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
		}
		UpdateVisuals();
	}
	
	public int AddAmount(int amountToAdd)
	{
		itemAmount += amountToAdd;
		UpdateSlots();
		
		if (heldItem != null && ItemNotifier.Instance != null)
		{
			ItemNotifier.Instance.ShowNotification(heldItem.ItemName, amountToAdd, true, heldItem.icon);
		}
		
		return itemAmount;
		
	}
	
	public int RemoveAmount(int amountToRemove)
	{
		// Stores item before removing the held Item
		ItemSO currentItem = heldItem;
		int amountRemoved = Mathf.Min(amountToRemove, itemAmount);
		
		itemAmount -= amountToRemove;
		if (itemAmount <= 0)
		{
			ClearSlot();
		}
		else
		{
			UpdateSlots();
		}
		
		if (currentItem != null && ItemNotifier.Instance != null)
		{
			ItemNotifier.Instance.ShowNotification(currentItem.ItemName, amountRemoved, false, currentItem.icon);
		}
		
		return itemAmount;
	}
	
	public void ClearSlot()
	{
		heldItem = null;
		itemAmount = 0;
		UpdateSlots();
		UpdateVisuals();
	}
	
	public bool HasItem()
	{
		return heldItem != null;
	}
	
	public void OnPointerEnter(PointerEventData eventData)
	{
		hoveringItem = true;
	}
	
	public void OnPointerExit(PointerEventData eventData)
	{
		hoveringItem = false;
	}
	
	private void UpdateVisuals()
    {
        if (iconImage == null)
			return;
		
		if (heldItem != null)
		{
			// --- SLOT HAS AN ITEM: Show real item icon ---
			iconImage.enabled = true;
			iconImage.sprite = heldItem.icon;
			iconImage.color = Color.white; // Full color for active items
			
			if (amountText != null)
			{
				if (slotType != SlotTag.None)
				{
					amountText.text = "";
					amountText.gameObject.SetActive(false);
				}
				else
				{
					amountText.text = itemAmount > 1 ? itemAmount.ToString() : "";
					amountText.gameObject.SetActive(itemAmount > 1);
				}
			}
		}
		else
		{
			// --- SLOT IS EMPTY: Show the placeholder silhouette ---
			if (defaultIcon != null)
			{
				iconImage.enabled = true;
				iconImage.sprite = defaultIcon;
				iconImage.color = new Color(1f, 1f, 1f, 0.4f); // Semi-transparent watermark look
			}
			else
			{
				iconImage.enabled = false;
				iconImage.sprite = null;
			}
			
			if (amountText != null)
			{
				amountText.text = "";
				amountText.gameObject.SetActive(false);
			}
		}
	}
}