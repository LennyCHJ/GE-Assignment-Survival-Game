using UnityEngine;

public class HarvestSpawner : MonoBehaviour
{
    [Header("Ore Spawn Location")]
    public Vector3[] oreSpawnLocation;
	
    [Header("Ore level")]
    public int Level;
	
    [Header("Ore Harvest Level Prefabs")]
    [Tooltip("Assign prefabs in order: Level 1 at Index 0, Level 2 at Index 1, etc.")]
    public GameObject[] oreHarvestPrefabs;
	
    [Header("Tree Spawn Location")]
    public Vector3[] treeSpawnLocation;

    [Header("Obstruction Check Settings")]
    [Tooltip("How wide of an area to check for existing ores at the spawn point.")]
    public float checkRadius = 1.0f;
	
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            spawnNewOreHarvest();
        }
    }
	
    void spawnNewOreHarvest()
    {
        if (oreHarvestPrefabs == null || oreHarvestPrefabs.Length == 0)
        {
            Debug.LogWarning("No ore harvest prefabs assigned!");
            return;
        }

        foreach (Vector3 pos in oreSpawnLocation)
        {
            Collider[] colliders = Physics.OverlapSphere(pos, checkRadius);
            bool isObstructed = false;

            foreach (Collider col in colliders)
            {
                // ADDED FIX: Make sure the collider itself and its gameObject still exist legally in Unity memory
                if (col == null || col.gameObject == null) continue;

                BreakMaterial breakScript = col.GetComponent<BreakMaterial>();
                if (breakScript == null)
                {
                    breakScript = col.GetComponentInParent<BreakMaterial>();
                }

                // If a component was found, ensure the underlying object isn't flagged as destroyed/null
                if (breakScript != null && breakScript.gameObject != null)
                {
                    isObstructed = true;
                    break; 
                }
            }

            if (isObstructed)
            {
                continue; 
            }

            Level = Random.Range(1, 5);
		
            int prefabIndex = Level - 1; 
			
            if (prefabIndex >= oreHarvestPrefabs.Length)
            {
                Debug.LogError($"Level chosen was {Level}, but your array only has {oreHarvestPrefabs.Length} prefabs!");
                return;
            }
			
            GameObject prefabToSpawn = oreHarvestPrefabs[prefabIndex];
			
            // ADDED FIX: Final ultimate check ensuring the prefab data structure itself is safely loaded
            if (prefabToSpawn == null)
            {
                Debug.LogWarning($"The prefab at index {prefabIndex} is missing or null!");
                continue;
            }

            GameObject spawnedOre = Instantiate(prefabToSpawn, pos, Quaternion.identity);

            BreakMaterial spawnedScript = spawnedOre.GetComponent<BreakMaterial>();

            if (spawnedScript != null)
            {
                spawnedScript.Initialize(Level);
            }
            else
            {
                Debug.LogWarning($"Spawned {spawnedOre.name} is missing a BreakMaterial component!");
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (oreSpawnLocation == null) return;
        Gizmos.color = Color.red;
        foreach (Vector3 pos in oreSpawnLocation)
        {
            Gizmos.DrawWireSphere(pos, checkRadius);
        }
    }
}
