using UnityEngine;

public class InventoryItemButton : MonoBehaviour
{
    //[SerializeField] private List<GameObject> ItemButtons = new List<GameObject>(); 
	[SerializeField] private GameObject ButtonPrefab;   
    [SerializeField] private Transform ItemListParent; 
	
    void AddNewItemButton()
    {
        GameObject NewItemButton = Instantiate(ButtonPrefab,ItemListParent);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
