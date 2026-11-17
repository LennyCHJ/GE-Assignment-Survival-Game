using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance;

    [System.Serializable]
    public class SpawnableItemData
    {
        public GameObject prefab;
        public ItemSO itemToGive;
        public string promptMessage = "Pick Up";
        public int itemAmount = 1;
    }

    [Header("Random Spawner Settings")]
    [Tooltip("Configure your prefabs, what item they give to inventory, and their custom prompt text here.")]
    public SpawnableItemData[] spawnableItems;

    [Tooltip("Number of items to spawn immediately when the game starts.")]
    public int initialSpawnCount = 5;

    [Tooltip("Time in seconds between each random spawn attempt.")]
    public float spawnInterval = 30f;

    [Tooltip("Maximum number of these spawned items allowed in the world at once.")]
    public int maxSpawnedItems = 20;

    [Header("Spawn Area Bounds")]
    [Tooltip("Center point of the map/area where items should spawn.")]
    public Transform spawnCenter;
    [Tooltip("The horizontal radius around the center point for random spawning.")]
    public float spawnRadius = 50f;
    [Tooltip("Height above the terrain to start the drop raycast.")]
    public float spawnRaycastHeight = 100f;

    [Header("UI Settings")]
    [Tooltip("Drag the exact TextMeshProUGUI component from your EKeyControl UI/Canvas here so spawned items use the correct text field.")]
    public TextMeshProUGUI sharedPromptText;

    private List<GameObject> activeSpawnedItems = new List<GameObject>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (spawnableItems != null && spawnableItems.Length > 0 && spawnCenter != null)
        {
            // 1. Spawn an initial batch immediately on game start
            for (int i = 0; i < initialSpawnCount; i++)
            {
                if (activeSpawnedItems.Count >= maxSpawnedItems) break;
                SpawnRandomItem();
            }

            // 2. Start the continuous random spawner loop for future intervals
            StartCoroutine(RandomSpawnerLoop());
        }
    }

    IEnumerator RandomSpawnerLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // Clean up nulls from the tracker if any items were destroyed/picked up
            activeSpawnedItems.RemoveAll(item => item == null);

            // Only spawn if we are under the map limit
            if (activeSpawnedItems.Count < maxSpawnedItems)
            {
                SpawnRandomItem();
            }
        }
    }

    void SpawnRandomItem()
    {
        if (spawnableItems.Length == 0) return;

        // 1. Pick a random configuration from your array
        SpawnableItemData selectedData = spawnableItems[Random.Range(0, spawnableItems.Length)];
        if (selectedData == null || selectedData.prefab == null) return;

        // 2. Pick a random horizontal position within the radius
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = spawnCenter.position + new Vector3(randomCircle.x, spawnRaycastHeight, randomCircle.y);

        // 3. Raycast downwards to find the exact terrain height/ground
        Ray ray = new Ray(spawnPos, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, spawnRaycastHeight * 2f))
        {
            Vector3 finalPosition = hit.point + Vector3.up * 0.2f;

            // Instantiate the item with a random rotation
            GameObject newItem = Instantiate(selectedData.prefab, finalPosition, Quaternion.Euler(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f)));
            
            // 4. Automatically configure the ObjectInteractable component on spawn!
            ObjectInteractable interactable = newItem.GetComponent<ObjectInteractable>();
            if (interactable != null)
            {
                interactable.itemToGive = selectedData.itemToGive;
                interactable.promptMessage = selectedData.promptMessage;
                interactable.itemAmount = selectedData.itemAmount;

                if (sharedPromptText != null)
                {
                    interactable.promptText = sharedPromptText;
                }
            }

            activeSpawnedItems.Add(newItem);
            Debug.Log($"RespawnManager: Spawned {newItem.name} at {finalPosition}");
        }
    }

    /// <summary>
    /// Handles timed respawning for items stored via ObjectGrabbable / PlayerRaycast.
    /// </summary>
    public void RespawnObjectAfterDelay(ObjectGrabbable grabbable, float delay)
    {
        StartCoroutine(RespawnCoroutine(grabbable, delay));
    }

    IEnumerator RespawnCoroutine(ObjectGrabbable grabbable, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (grabbable != null)
        {
            // Remove the Rigidbody so it returns to being static
            Rigidbody rb = grabbable.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Destroy(rb);
            }

            // Snap directly back to its original scene home position and rotation (No raycast!)
            grabbable.transform.position = grabbable.spawnPosition;
            grabbable.transform.rotation = grabbable.spawnRotation;

            grabbable.gameObject.SetActive(true);

            // Re-enable all colliders
            Collider[] colliders = grabbable.GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders)
            {
                col.enabled = true;
            }

            Debug.Log("Respawned object back to original home: " + grabbable.gameObject.name);
        }
    }
}