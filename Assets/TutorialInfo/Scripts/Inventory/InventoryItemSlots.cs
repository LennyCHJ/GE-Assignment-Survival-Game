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
		if (iconImage != null)
		{
			iconImage = transform.GetChild(0).GetComponent<Image>();
			amountText = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
		}
		
		if (heldItem != null)
		{
			iconImage.enabled = true;
			iconImage.sprite = heldItem.icon;
			amountText.text = itemAmount.ToString();
		}
		else
		{
			iconImage.enabled = false;
			amountText.text = "";
		}
	}
	
	public int AddAmount(int amountToAdd)
	{
		itemAmount += amountToAdd;
		UpdateSlots();
		return itemAmount;
	}
	
	public int RemoveAmount(int amountToRemove)
	{
		itemAmount -= amountToRemove;
		if (itemAmount <= 0)
		{
			ClearSlot();
		}
		else
		{
			UpdateSlots();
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
        if (heldItem != null)
        {
            // Show the image slot and set the sprite
            if (iconImage != null)
            {
                iconImage.enabled = true;
                iconImage.sprite = heldItem.icon;
            }
        }
        else
        {
            // Hide the image slot
            if (iconImage != null)
            {
                iconImage.enabled = false;
                iconImage.sprite = null;
            }
        }
	}
}