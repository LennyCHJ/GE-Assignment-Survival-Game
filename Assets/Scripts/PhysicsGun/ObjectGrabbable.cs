
using UnityEngine;

public class ObjectGrabbable : MonoBehaviour
{
    [Header("Item Settings")]
    public ItemSO itemToStore;
    public int itemAmount = 1;

    [Header("Highlight Settings")]
    public Renderer objectRenderer;
    public Color highlightColor = Color.green;

    private Color originalColor;
    private Material objectMaterial;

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
