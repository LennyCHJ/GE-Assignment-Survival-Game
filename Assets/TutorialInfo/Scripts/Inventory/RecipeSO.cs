using System.Collections.Generic;
using UnityEngine;

// REQUIRED: Allows you to right-click in Unity -> Create -> Recipes -> New Recipe Database
[CreateAssetMenu(menuName = "Scriptable Objects/Recipe")]
public class RecipeSO : ScriptableObject
{
    public string recipeName;
    public Sprite recipeIcon; 
    public int craftOutputAmount;
	public ItemSO itemOutput;
    public List<Recipe> itemsRequired;
}