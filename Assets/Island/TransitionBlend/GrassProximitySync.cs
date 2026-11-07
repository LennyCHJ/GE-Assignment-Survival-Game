using UnityEngine;

[ExecuteAlways]
public class GrassProximitySync : MonoBehaviour
{
    public Transform grassObject;   // Drag your separate grass mesh here
    public Material sandMaterial;   // Drag your sand material here

    void Update()
    {
        if (grassObject != null && sandMaterial != null)
        {
            // Send the grass object's world position to the sand shader
            sandMaterial.SetVector("_GrassPos", grassObject.position);
        }
    }
}