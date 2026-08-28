using UnityEngine;
using UnityEngine.InputSystem; // Keep this if using the New Input System

public class BreakMaterial : MonoBehaviour
{
    [Header("References")]
    public GameObject particlePrefab; 
    public GameObject spawnPoint; 
    
	[Header("Ore Harvest Level Prefabs")]
	[Tooltip("Assign prefabs in order: Level 1 at Index 0, Level 2 at Index 1, etc.")]
	public GameObject[] oreHarvestPrefabs;
	
    [Header("Ore Level Prefabs")]
    [Tooltip("Assign prefabs in order: Level 1 at Index 0, Level 2 at Index 1, etc.")]
    public GameObject[] orePrefabs; 

    [Header("Mineral Stats")]
    public float Health;
    private float MaxHealth = 100f;
    public int Level;
    public float DamageTaken;

    [Header("Position Offset Settings")]
    public Vector3 spawnOffset = Vector3.zero;

    [Header("Rotation Offset Settings")]
    public Vector3 rotationOffset = Vector3.zero;

    void Awake()
    {
        // Random.Range(int, int) max is EXCLUSIVE. (1, 5) generates 1, 2, 3, or 4.
        Level = Random.Range(1, 5);

        switch (Level)
        {
            case 4:
                Health = 360f;
                break;
            case 3:
                Health = 240f;
                break;
            case 2:
                Health = 180f;
                break;
            case 1:
                Health = 90f;
                break;
            default:
                Health = 1f;
                break;
        }
    }

    void Start()
    {
        MaxHealth = Health;
        DamageTaken = 30f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SpawnParticlesWithOffsets();
            DamageMineral();
        }
    }

    void DamageMineral()
    {
        Health -= DamageTaken;

        if (Health <= 0)
        {
            SpawnParticlesWithOffsets();
            SpawnItemWhenDestroyed();
            
            // Note: Destroying spawnPoint only destroys the child marker, 
            // destroy transform.gameObject to remove the full rock.
            if (spawnPoint != null)
            {
                Destroy(spawnPoint);
            }
            Destroy(gameObject);
        }
    }

    void SpawnParticlesWithOffsets()
    {
        if (particlePrefab != null)
        {
            GetSpawnTransforms(out Vector3 finalPosition, out Quaternion finalRotation);
            Instantiate(particlePrefab, finalPosition, finalRotation);
        }
    }

    void SpawnItemWhenDestroyed()
    {
        if (orePrefabs != null && orePrefabs.Length > 0)
        {
            // Convert Level (1-4) to 0-based array index (0-3)
            int prefabIndex = Mathf.Clamp(Level - 1, 0, orePrefabs.Length - 1);
            GameObject itemToSpawn = orePrefabs[prefabIndex];

            if (itemToSpawn != null)
            {
                GetSpawnTransforms(out Vector3 finalPosition, out Quaternion finalRotation);
                Instantiate(itemToSpawn, finalPosition, finalRotation);
            }
        }
    }

    // Helper method to eliminate duplicate offset math
    private void GetSpawnTransforms(out Vector3 position, out Quaternion rotation)
    {
        Vector3 basePosition = (spawnPoint != null) ? spawnPoint.transform.position : transform.position;
        Quaternion baseRotation = (spawnPoint != null) ? spawnPoint.transform.rotation : transform.rotation;

        position = basePosition + spawnOffset;
        rotation = baseRotation * Quaternion.Euler(rotationOffset);
    }
}