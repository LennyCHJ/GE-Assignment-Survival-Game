using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IngredientSlotUI : MonoBehaviour
{
	public GameObject ingredientSlot;
    public Image ingredientIcon;
    public TextMeshProUGUI ingredientAmountText;

    public void Setup(ItemSO item, int requiredAmount, int playerHasAmount)
    {
        if (ingredientIcon != null && item != null)
        {
            ingredientIcon.enabled = true;
            ingredientIcon.sprite = item.icon;
        }

        if (ingredientAmountText != null)
        {
            // Displays format like "1 / 3" (Player has / Required)
            ingredientAmountText.text = $"{playerHasAmount} / {requiredAmount}";
            
            // Turns red if the player doesn't have enough, white if they do
            ingredientAmountText.color = playerHasAmount >= requiredAmount ? Color.white : Color.red;
        }
    }
}