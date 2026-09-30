using UnityEngine;

public enum SlotTag { None, Head, Chest, Legs, Feet }

[CreateAssetMenu(menuName = "Scriptable Objects/Item")]
public class ItemSO : ScriptableObject
{
    public string ItemName;
	public Sprite icon;
    public SlotTag itemTag;
	public int maxStackSize;
	public GameObject itemPrefab;
	public GameObject heldItemPrefab;

    [Header("If the item can be equipped")]
    public GameObject equipmentPrefab;
}