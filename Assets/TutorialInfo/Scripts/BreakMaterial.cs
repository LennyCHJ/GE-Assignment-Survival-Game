using UnityEngine;
using UnityEngine.InputSystem; // Keep this if using the New Input System

public class BreakMaterial : MonoBehaviour
{
    [Header("References")]
    public GameObject particlePrefab; 
    public GameObject spawnPoint; 
	public GameObject OreItem; 
	
	[Header("Mineral Stats")]
	public float Health;
	private float MaxHealth = 100f;
	public int Level;
	public float DamageTaken;

    [Header("Position Offset Settings")]
    public Vector3 spawnOffset = Vector3.zero;

    [Header("Rotation Offset Settings")]
    // Adjust the X, Y, and Z rotation angles directly in the Unity Inspector
    public Vector3 rotationOffset = Vector3.zero;
	void Awake()
	{
		Level = Random.Range(1,4);
		if (Level == 4)
		{
			Health = 360;
		}
		else if (Level == 3)
		{
			Health = 240;
		}
		else if (Level == 2)
		{
			Health = 180;
		}
		else if (Level == 1)
		{
			Health = 90;
		}
		else
		{
			Health = 1;
		}
	}
	
	void Start()
	{
		MaxHealth = Health;
		DamageTaken = 30f;
	}

    void Update()
    {
        // For Legacy Input use: if (Input.GetKeyDown(KeyCode.E))
        if (Input.GetKeyDown(KeyCode.E))
        {
            SpawnParticlesWithOffsets();
			DamageMineral();
        }
    }
	
	void DamageMineral()
	{
		Health = Health - DamageTaken;
		
		if (Health <= 0)
		{
			SpawnParticlesWithOffsets();
			SpawnItemWhenDestroyed();
			Destroy(spawnPoint);
		}
	}

    void SpawnParticlesWithOffsets()
    {
        if (particlePrefab != null)
        {
            // 1. Determine our base position and rotation
            Vector3 basePosition = (spawnPoint != null) ? spawnPoint.transform.position : transform.position;
            Quaternion baseRotation = (spawnPoint != null) ? spawnPoint.transform.rotation : transform.rotation;

            // 2. Apply the XYZ position offset to the base position
            Vector3 finalPosition = basePosition + spawnOffset;

            // 3. Convert the Vector3 Euler degrees into a Quaternion rotation
            Quaternion eulerOffset = Quaternion.Euler(rotationOffset);

            // 4. Combine the base rotation with our custom rotation offset
            // (Note: In Quaternion math, multiplying applies the rotation sequentially)
            Quaternion finalRotation = baseRotation * eulerOffset;

            // 5. Spawn the clone with both position and rotation offsets applied
            Instantiate(particlePrefab, finalPosition, finalRotation);
        }
    }
	void SpawnItemWhenDestroyed()
	{
		if (OreItem != null)
		{
			// 1. Determine our base position and rotation
            Vector3 basePosition = (spawnPoint != null) ? spawnPoint.transform.position : transform.position;
            Quaternion baseRotation = (spawnPoint != null) ? spawnPoint.transform.rotation : transform.rotation;

            // 2. Apply the XYZ position offset to the base position
            Vector3 finalPosition = basePosition + spawnOffset;

            // 3. Convert the Vector3 Euler degrees into a Quaternion rotation
            Quaternion eulerOffset = Quaternion.Euler(rotationOffset);

            // 4. Combine the base rotation with our custom rotation offset
            // (Note: In Quaternion math, multiplying applies the rotation sequentially)
            Quaternion finalRotation = baseRotation * eulerOffset;

            // 5. Spawn the clone with both position and rotation offsets applied
            Instantiate(OreItem, finalPosition, finalRotation);
		}
	}
}
