using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecipeButton : MonoBehaviour
{
    public RecipeSO itemOutput;
    [SerializeField] private Inventory craftModeBool;
    
    public Button recipeSelectButton; // The button for this recipe in the list
    public TextMeshProUGUI buttonRecipeText;
    public Image buttonRecipeIcon;
    public TextMeshProUGUI outputAmount;    
    
    public void Initialize(RecipeSO recipe, Inventory inventory)
    {
        itemOutput = recipe;
        craftModeBool = inventory;
        
        if (recipeSelectButton == null) recipeSelectButton = GetComponent<Button>();
        
        SetupUI();
    }

    void Awake()
    {
        if (itemOutput != null && craftModeBool != null)
        {
            SetupUI();
        }
    }

    private void SetupUI()
    {
        if (itemOutput == null) return;

        if (buttonRecipeText != null) 
            buttonRecipeText.text = itemOutput.recipeName;
            
        if (buttonRecipeIcon != null && itemOutput.recipeIcon != null)
        {
            buttonRecipeIcon.enabled = true;
            buttonRecipeIcon.sprite = itemOutput.recipeIcon;
        }
        
        if (outputAmount != null) 
            outputAmount.text = "x" + itemOutput.craftOutputAmount.ToString();
        
        if (recipeSelectButton != null)
        {
            recipeSelectButton.onClick.RemoveAllListeners();
            recipeSelectButton.onClick.AddListener(DisplayCraftingOnClick);
        }
    }
    
    private void DisplayCraftingOnClick()
    {   
        if (craftModeBool == null || itemOutput == null) return;

        Image buttonImage = recipeSelectButton.targetGraphic as Image;
        
        if (craftModeBool.currentSelectedButton == this)
        {
            craftModeBool.currentSelectedButton = null;
            craftModeBool.craftMode = false;
            if (buttonImage != null) buttonImage.color = new Color(0.2f, 0.2f, 0.2f, 0.6f);
            return;
        }
        
        if (craftModeBool.currentSelectedButton != null)
        {
            craftModeBool.currentSelectedButton.ResetButtonStyle();
        }

        craftModeBool.currentSelectedButton = this;
        craftModeBool.craftMode = true;
        craftModeBool.UpdateCraftingDescription(itemOutput);
        
        if (buttonImage != null) 
            buttonImage.color = new Color(1f, 1f, 0f, 1f); // Selected yellow

        // --- HOOK UP MAIN CRAFT BUTTON ---
        SetupMainCraftButton();
    }

    private void SetupMainCraftButton()
    {
        if (craftModeBool.craftButton == null) return;

        // Clear previous listeners from the main craft button
        craftModeBool.craftButton.onClick.RemoveAllListeners();

        // Check if player has enough ingredients to light up the main craft button
        bool hasEnough = HasEnoughIngredients();
        Image mainCraftImg = craftModeBool.craftButton.targetGraphic as Image;

        if (mainCraftImg != null)
        {
            // Yellow if sufficient, Gray if insufficient
            mainCraftImg.color = hasEnough ? new Color(1f, 1f, 0f, 1f) : new Color(0.5f, 0.5f, 0.5f, 1f);
        }

        craftModeBool.craftButton.interactable = hasEnough;

        if (hasEnough)
        {
            craftModeBool.craftButton.onClick.AddListener(() =>
            {
                craftModeBool.CraftItem(itemOutput);
                // Refresh button color states after crafting
                SetupMainCraftButton(); 
            });
        }
    }

    private bool HasEnoughIngredients()
    {
        foreach (Recipe ingredientReq in itemOutput.itemsRequired)
        {
            int playerAmount = craftModeBool.GetTotalItemAmount(ingredientReq.itemSO);
            if (playerAmount < ingredientReq.itemAmount)
            {
                return false;
            }
        }
        return true;
    }

    public void ResetButtonStyle()
    {
        if (recipeSelectButton != null)
        {
            Image buttonImage = recipeSelectButton.targetGraphic as Image;
            if (buttonImage != null)
            {
                buttonImage.color = new Color(0.2f, 0.2f, 0.2f, 0.6f);
            }
        }
    }
}