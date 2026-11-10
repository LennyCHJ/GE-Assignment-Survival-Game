using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject enemyPrefab;
    public Transform player;                 // leave empty to find the PlayerStats object automatically

    [Header("Spawn Area (around the player)")]
    public float minSpawnRadius = 15f;       // enemies never spawn closer than this
    public float spawnRadius = 30f;          // enemies never spawn farther than this

    [Header("Limit")]
    public int maxEnemies = 10;              // max alive spawned enemies at once

    [Header("Timing")]
    public float spawnInterval = 30f;        // seconds between waves
    public bool spawnOnStart = true;         // spawn a first wave immediately

    [Header("Despawn")]
    public float despawnDistance = 60f;      // enemies farther than this from the player are removed (0 = never)

    [Header("Patrol of spawned enemies")]
    public int patrolPointsPerEnemy = 4;
    public float patrolRadius = 10f;

    [Header("Placement")]
    public int placementAttempts = 15;       // tries to find a valid spot per enemy
    public float navMeshSampleDistance = 4f; // how far from the random point to look for the NavMesh

    // Everything the spawner needs to remember about one enemy
    class SpawnedEnemy
    {
        public GameObject gameObject;
        public EnemyHealth health;
        public List<GameObject> patrolPoints = new List<GameObject>();
    }

    readonly List<SpawnedEnemy> m_Enemies = new List<SpawnedEnemy>();
    Transform m_PointsRoot;                  // keeps the Hierarchy tidy
    PlayerStats m_PlayerStats;
    float m_Timer;

    void Awake()
    {
        m_PointsRoot = new GameObject("SpawnedPatrolPoints").transform;
    }

    void Start()
    {
        FindPlayer();
        m_Timer = spawnInterval;

        if (spawnOnStart)
            SpawnWave();
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        // Pause everything while the player is dead
        if (m_PlayerStats != null && m_PlayerStats.isDead) return;

        DespawnFarEnemies();

        m_Timer -= Time.deltaTime;
        if (m_Timer <= 0f)
        {
            SpawnWave();
            m_Timer = spawnInterval;
        }
    }

    void FindPlayer()
    {
        if (player != null)
        {
            m_PlayerStats = player.GetComponentInParent<PlayerStats>();
            return;
        }

        m_PlayerStats = FindFirstObjectByType<PlayerStats>();
        if (m_PlayerStats != null)
            player = m_PlayerStats.transform;
    }

    // Spawns only as many enemies as are missing from the limit
    void SpawnWave()
    {
        if (enemyPrefab == null || player == null) return;

        RemoveDeadEnemies();

        int missing = maxEnemies - m_Enemies.Count;
        for (int i = 0; i < missing; i++)
            TrySpawnOne();
    }

    void TrySpawnOne()
    {
        if (!TryGetSpawnPosition(out Vector3 spawnPos))
            return;

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));

        SpawnedEnemy entry = new SpawnedEnemy
        {
            gameObject = enemy,
            health = enemy.GetComponent<EnemyHealth>()
        };

        // AIController needs waypoints, and a prefab can't hold scene references,
        // so create some around the spawn position. This runs before the enemy's Start().
        List<Transform> points = new List<Transform>();
        for (int i = 0; i < Mathf.Max(1, patrolPointsPerEnemy); i++)
        {
            Vector3 p = RandomNavMeshPoint(spawnPos, patrolRadius);
            GameObject point = new GameObject("PatrolPoint");
            point.transform.position = p;
            point.transform.SetParent(m_PointsRoot);
            entry.patrolPoints.Add(point);
            points.Add(point.transform);
        }

        AIController ai = enemy.GetComponent<AIController>();
        if (ai != null)
            ai.waypoints = points.ToArray();
        else
            Debug.LogWarning("EnemySpawner: the enemy prefab has no AIController on its root object.");

        m_Enemies.Add(entry);
    }

    // Picks a random point in the ring around the player that lies on the NavMesh
    bool TryGetSpawnPosition(out Vector3 result)
    {
        for (int i = 0; i < placementAttempts; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            // Square root gives an even spread over the ring instead of bunching up near the inside
            float dist = Mathf.Sqrt(Random.Range(minSpawnRadius * minSpawnRadius, spawnRadius * spawnRadius));

            Vector3 candidate = player.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, navMeshSampleDistance, NavMesh.AllAreas))
            {
                // Snapping to the NavMesh can move the point, so check the distance again
                Vector3 flat = hit.position - player.position;
                flat.y = 0f;
                if (flat.magnitude >= minSpawnRadius)
                {
                    result = hit.position;
                    return true;
                }
            }
        }

        result = Vector3.zero;
        return false;
    }

    Vector3 RandomNavMeshPoint(Vector3 center, float radius)
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        Vector3 candidate = center + new Vector3(offset.x, 0f, offset.y);

        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, navMeshSampleDistance, NavMesh.AllAreas))
            return hit.position;

        return center;
    }

    // Forgets enemies that were destroyed or killed, and cleans up their patrol points
    void RemoveDeadEnemies()
    {
        for (int i = m_Enemies.Count - 1; i >= 0; i--)
        {
            SpawnedEnemy e = m_Enemies[i];
            bool gone = e.gameObject == null;
            bool dead = !gone && e.health != null && e.health.IsDead;

            if (gone || dead)
            {
                DestroyPatrolPoints(e);
                m_Enemies.RemoveAt(i);
            }
        }
    }

    // Removes enemies the player has left far behind, so they don't block new spawns
    void DespawnFarEnemies()
    {
        if (despawnDistance <= 0f) return;

        for (int i = m_Enemies.Count - 1; i >= 0; i--)
        {
            SpawnedEnemy e = m_Enemies[i];

            if (e.gameObject == null)
            {
                DestroyPatrolPoints(e);
                m_Enemies.RemoveAt(i);
                continue;
            }

            if (e.health != null && e.health.IsDead) continue;

            Vector3 flat = e.gameObject.transform.position - player.position;
            flat.y = 0f;
            if (flat.magnitude > despawnDistance)
            {
                Destroy(e.gameObject);
                DestroyPatrolPoints(e);
                m_Enemies.RemoveAt(i);
            }
        }
    }

    void DestroyPatrolPoints(SpawnedEnemy e)
    {
        foreach (GameObject p in e.patrolPoints)
            if (p != null) Destroy(p);
        e.patrolPoints.Clear();
    }

    // Keeps the Inspector values sensible
    void OnValidate()
    {
        minSpawnRadius = Mathf.Max(0f, minSpawnRadius);
        spawnRadius = Mathf.Max(minSpawnRadius, spawnRadius);
        maxEnemies = Mathf.Max(0, maxEnemies);
        spawnInterval = Mathf.Max(1f, spawnInterval);
        if (despawnDistance > 0f)
            despawnDistance = Mathf.Max(despawnDistance, spawnRadius + 5f);
    }

    // Select the spawner to see the spawn ring in the Scene view
    void OnDrawGizmosSelected()
    {
        Transform center = player != null ? player : transform;

        Gizmos.color = Color.yellow;
        DrawCircle(center.position, minSpawnRadius);
        Gizmos.color = Color.red;
        DrawCircle(center.position, spawnRadius);
    }

    void DrawCircle(Vector3 center, float radius)
    {
        const int segments = 48;
        Vector3 prev = center + new Vector3(radius, 0f, 0f);
        for (int i = 1; i <= segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            Vector3 next = center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}