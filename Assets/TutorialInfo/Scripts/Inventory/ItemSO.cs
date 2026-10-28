using UnityEngine;

public enum SlotTag { None, Helmet, Chestplate, Leggings}

[CreateAssetMenu(menuName = "Scriptable Objects/Item")]
public class ItemSO : ScriptableObject
{
    public string ItemName;
	public Sprite icon;
    public SlotTag itemTag;
	public int maxStackSize;
	public GameObject itemPrefab;
	public GameObject heldItemPrefab;
	public string itemDesc;
	public int defense = 0;

    [Header("If the item can be equipped")]
    public GameObject equipmentPrefab;
	
	[Header("Consumable Stats")]
	public bool isConsumable = false;
	public float hungerRestoreAmount = 25f;
}