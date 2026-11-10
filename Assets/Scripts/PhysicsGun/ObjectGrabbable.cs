using UnityEngine;
using System.Collections.Generic;

public class ObjectGrabbable : MonoBehaviour
{
    [Header("Item Settings")]
    [Tooltip("The ScriptableObject defining the inventory item. Leave null if it cannot be stored.")]
    public ItemSO itemToStore;
    public int itemAmount = 1;
    
    [Tooltip("Manual override to allow or disallow storing this object.")]
    public bool allowStorage = true;

    [Header("Respawn Settings")]
    [Tooltip("If true, this object will respawn back in the world after being stored.")]
    public bool respawnOnStore = false;
    [Tooltip("Time in seconds before the object respawns.")]
    public float respawnDelay = 30f;

    [HideInInspector] public Vector3 spawnPosition;
    [HideInInspector] public Quaternion spawnRotation;

    [Header("Highlight Settings")]
    [Tooltip("Leave empty to automatically grab all renderers in children.")]
    public Renderer[] objectRenderers;
    public Color highlightColor = Color.green;

    // Internal class to track each individual renderer and its materials/colors
    private class RendererInfo
    {
        public Renderer renderer;
        public Material[] materials;
        public Color[] originalColors;
    }
    
    private List<RendererInfo> rendererInfoList = new List<RendererInfo>();

    // A clean boolean property to check if it can be stored
    public bool CanBeStored => allowStorage && itemToStore != null;

    void Start()
    {
        // Cache original spawn position and rotation for respawning
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;

        // If not assigned manually in the inspector, grab all renderers in this object and its children
        if (objectRenderers == null || objectRenderers.Length == 0)
        {
            objectRenderers = GetComponentsInChildren<Renderer>();
        }

        foreach (Renderer rend in objectRenderers)
        {
            if (rend == null) continue;

            // Using .materials safely instantiates unique material copies for this object 
            // so it doesn't accidentally modify the source asset file in your project folder.
            Material[] mats = rend.materials; 
            Color[] colors = new Color[mats.Length];

            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i].HasProperty("_BaseColor"))
                    colors[i] = mats[i].GetColor("_BaseColor");
                else
                    colors[i] = mats[i].color;
            }

            rendererInfoList.Add(new RendererInfo
            {
                renderer = rend,
                materials = mats,
                originalColors = colors
            });
        }
    }

    public void SetHighlighted(bool highlighted)
    {
        foreach (var info in rendererInfoList)
        {
            if (info.renderer == null) continue;

            for (int i = 0; i < info.materials.Length; i++)
            {
                Color targetColor = highlighted ? highlightColor : info.originalColors[i];

                if (info.materials[i].HasProperty("_BaseColor"))
                    info.materials[i].SetColor("_BaseColor", targetColor);
                else
                    info.materials[i].color = targetColor;
            }
        }
    }
}