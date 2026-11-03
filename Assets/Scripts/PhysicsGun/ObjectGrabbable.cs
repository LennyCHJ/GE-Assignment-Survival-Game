using UnityEngine;

public class ObjectGrabbable : MonoBehaviour
{
    [Header("Item Settings")]
    [Tooltip("The ScriptableObject defining the inventory item. Leave null if it cannot be stored.")]
    public ItemSO itemToStore;
    public int itemAmount = 1;
    
    [Tooltip("Manual override to allow or disallow storing this object.")]
    public bool allowStorage = true;

    [Header("Highlight Settings")]
    public Renderer objectRenderer;
    public Color highlightColor = Color.green;

    private Color originalColor;
    private Material objectMaterial;

    // A clean boolean property to check if it can be stored
    public bool CanBeStored => allowStorage && itemToStore != null;

    void Start()
    {
        if (objectRenderer == null)
            objectRenderer = GetComponentInChildren<Renderer>();

        if (objectRenderer != null)
        {
            objectMaterial = objectRenderer.material;

            if (objectMaterial.HasProperty("_BaseColor"))
                originalColor = objectMaterial.GetColor("_BaseColor");
            else
                originalColor = objectMaterial.color;
        }
    }

    public void SetHighlighted(bool highlighted)
    {
        if (objectMaterial == null) return;

        Color color = highlighted ? highlightColor : originalColor;

        if (objectMaterial.HasProperty("_BaseColor"))
            objectMaterial.SetColor("_BaseColor", color);
        else
            objectMaterial.color = color;
    }
}