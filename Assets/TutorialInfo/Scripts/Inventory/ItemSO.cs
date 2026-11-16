using UnityEngine;

public enum SlotTag { None, Helmet, Chestplate, Leggings}
public enum armorType {None, Copper, Iron, Gold}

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
	public armorType materialTag;
	
	[Header("Consumable Stats")]
	public bool isConsumable = false;
	public float hungerRestoreAmount = 25f;
	
	[Header("Placeables")]
	public bool isPlaceable = false;
	public GameObject placeableObject;
	public Vector3 placementOffset;
	public Vector3 rotationOffset;
}