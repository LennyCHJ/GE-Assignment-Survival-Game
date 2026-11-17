using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIController : MonoBehaviour
{
    public NavMeshAgent navMeshAgent;
	public Inventory defStat;
    public float startWaitTime = 4;
    public float timeToRotate = 2;
    public float speedWalk = 6;
    public float speedRun = 9;

    public float viewRadius = 15;
    public float viewAngle = 90;
    public LayerMask playerMask;
    public LayerMask obstacleMask;
    public float meshResolution = 1f;
    public int edgeIterations = 4;
    public float edgeDistance = 0.5f;

    public float chaseStopDistance = 2.5f; 
    public float lookAroundTime = 5f;      
    public float lookInterval = 1f;        
    public float lookTurnSpeed = 5f;       

    [Header("Patrol Regeneration (after losing the player)")]
    public bool regeneratePatrolOnGiveUp = true;   // false = go back to the old waypoints like before
    public int newPatrolPointCount = 0;            // 0 = same number of points the enemy has now
    public float newPatrolRadius = 10f;            // how far from where it stands the new points can be
    public float navMeshSampleDistance = 4f;       // how far to look for NavMesh around a random point
    public int pointPlacementAttempts = 10;        // tries per point to find a valid NavMesh spot
    readonly List<GameObject> m_GeneratedPoints = new List<GameObject>();
    static Transform s_PointsRoot;                 // shared parent that keeps the Hierarchy tidy

    [Header("Alert (when hit)")]
    public float alertDuration = 3f;         // after being hit, the enemy senses the player in any direction for this long
    float m_AlertTimer;

    [Header("Stun (when hit)")]
    public float stunDuration = 0.4f;        // how long the enemy freezes after taking a hit
    public float stunCooldown = 1.5f;        // after a stun ends, hits can't stun again for this long (prevents stun-lock)
    float m_StunTimer;
    float m_NextStunTime;

    [Header("Combat")]
    public Animator animator;
    public int attackDamage = 15;
    public float attackCooldown = 1.5f;      // keep this at least as long as the attack clip
    public float attackHitDelay = 0.5f;      // seconds into the swing when the hit lands
    public float attackReach = 3.5f;         // player must still be this close when the hit lands
    float m_NextAttackTime;
    PlayerStats m_PlayerStats;

    // --- NEW ---
    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;                       // optional, one is added automatically if empty
    [SerializeField] private AudioClip attackClip;                          // enemy swing sound
    [SerializeField, Range(0f, 1f)] private float attackSoundVolume = 1f;   // base volume before the settings slider is applied
    [SerializeField] private float soundMaxDistance = 30f;                  // how far away the swing can be heard

    // --- NEW: footstep sounds ---
    [Header("Footstep Sounds")]
    [SerializeField] private AudioSource footstepSource;                    // optional, one is added automatically if empty
    [SerializeField] private AudioClip walkClip;                            // looping walking sound
    [SerializeField] private AudioClip runClip;                             // looping running sound
    [SerializeField, Range(0f, 1f)] private float footstepVolume = 0.8f;    // base volume before the settings slider is applied
    [SerializeField] private float footstepMaxDistance = 20f;               // beyond this distance the footsteps are silent

    public Transform[] waypoints;
    int m_CurrentWaypointIndex;

    Vector3 playerLastPosition = Vector3.zero;
    Vector3 m_PlayerPosition;

    float m_WaitTime;
    float m_TimeToRotate;
    float m_SearchTimer;
    float m_LookTimer;
    Quaternion m_TargetRotation;
    bool m_PlayerInRange;
    bool m_PlayerNear;
    bool m_IsPatrol;
    bool m_CaughtPlayer;

    void Start()
    {
		defStat = FindFirstObjectByType<Inventory>();
        m_PlayerPosition = Vector3.zero;
        m_IsPatrol = true;
        m_CaughtPlayer = false;
        m_PlayerInRange = false;
        m_WaitTime = startWaitTime;
        m_TimeToRotate = timeToRotate;
        m_SearchTimer = lookAroundTime;
        m_LookTimer = 0;
        m_TargetRotation = transform.rotation;

        m_CurrentWaypointIndex = 0;
        navMeshAgent = GetComponent<NavMeshAgent>();

        // Find the animator automatically if it wasn't assigned
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        // --- NEW: set up the enemy's AudioSource (3D, so it gets louder as the enemy gets closer) ---
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;
        audioSource.maxDistance = soundMaxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;   // so the sound really fades out at soundMaxDistance

        // --- NEW: separate looping AudioSource for footsteps, so they never cut off the attack sound ---
        if (footstepSource == null)
            footstepSource = gameObject.AddComponent<AudioSource>();

        footstepSource.playOnAwake = false;
        footstepSource.loop = true;
        footstepSource.spatialBlend = 1f;
        footstepSource.maxDistance = footstepMaxDistance;
        footstepSource.rolloffMode = AudioRolloffMode.Linear;

        navMeshAgent.isStopped = false;
        navMeshAgent.speed = speedWalk;
        navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
    }

    // When EnemyHealth disables this script on death, cancel any attack that is still waiting to land
    void OnDisable()
    {
        CancelInvoke();

        // --- NEW: a dead enemy must stop its footstep loop ---
        if (footstepSource != null)
            footstepSource.Stop();
    }

    // Removes the patrol points this enemy created when the enemy itself is destroyed
    void OnDestroy()
    {
        DestroyGeneratedPoints();
    }

    // --- NEW: reads the SFX slider value that the Settings menu saves (0 to 100) and returns 0 to 1 ---
    float GetSfxVolume()
    {
        return PlayerPrefs.GetInt("SavedSFXVolume", 50) / 100f;
    }

    // --- NEW: plays the enemy swing sound at the volume set by the SFX slider ---
    void PlayAttackSound()
    {
        if (attackClip == null || audioSource == null) return;

        audioSource.PlayOneShot(attackClip, attackSoundVolume * GetSfxVolume());
    }

    // --- NEW: plays the walk or run loop while the enemy is actually moving, and stops it when it stands still.
    // Running = the agent's speed is set above walk speed (chasing / searching), walking = patrol. ---
    void UpdateFootsteps()
    {
        if (footstepSource == null) return;

        bool moving = !navMeshAgent.isStopped && navMeshAgent.velocity.magnitude > 0.2f;
        if (!moving)
        {
            if (footstepSource.isPlaying)
                footstepSource.Stop();
            return;
        }

        bool running = navMeshAgent.speed > speedWalk + 0.01f;
        AudioClip desiredClip = running ? runClip : walkClip;

        if (desiredClip == null)
        {
            if (footstepSource.isPlaying)
                footstepSource.Stop();
            return;
        }

        // Switch between the walk and run loops
        if (footstepSource.clip != desiredClip)
        {
            footstepSource.clip = desiredClip;
            footstepSource.Play();
        }
        else if (!footstepSource.isPlaying)
        {
            footstepSource.Play();
        }

        // Updated every frame so moving the SFX slider changes the volume right away
        footstepSource.volume = footstepVolume * GetSfxVolume();
    }

    // Called by EnemyHealth when this enemy survives a hit.
    // Makes the enemy immediately aware of the attacker, and briefly stuns it.
    public void OnHit(Transform attacker)
    {
        if (attacker == null) return;

        // A dead player is not a target
        PlayerStats stats = attacker.GetComponentInParent<PlayerStats>();
        if (stats != null && stats.isDead) return;

        if (stats != null)
            m_PlayerStats = stats;

        m_PlayerPosition = attacker.position;

        // Leave patrol and start chasing
        m_IsPatrol = false;
        m_PlayerNear = false;
        m_SearchTimer = lookAroundTime;
        m_LookTimer = 0;

        // Open the alert window so the enemy can sense the player even from behind
        m_AlertTimer = alertDuration;

        // Stun, unless the enemy was stunned very recently
        if (Time.time >= m_NextStunTime)
        {
            m_StunTimer = stunDuration;
            m_NextStunTime = Time.time + stunDuration + stunCooldown;

            // Interrupt a swing that hasn't landed yet
            CancelInvoke(nameof(DealDamage));

            // Can't attack again until the stun is over
            m_NextAttackTime = Mathf.Max(m_NextAttackTime, Time.time + stunDuration);

            // Freeze in place immediately
            Stop();
            navMeshAgent.velocity = Vector3.zero;
        }
        else
        {
            // Stun-immune right now, so just keep running at the player
            Move(speedRun);
            navMeshAgent.SetDestination(m_PlayerPosition);
        }
    }

    void Update()
    {
        if (m_AlertTimer > 0)
            m_AlertTimer -= Time.deltaTime;

        // Keep sensing the player even while stunned
        EnvironmentView();

        // Stunned: stay frozen, skip patrol/chase/attack logic
        if (m_StunTimer > 0)
        {
            m_StunTimer -= Time.deltaTime;
            Stop();

            if (animator != null)
                animator.SetFloat("Speed", 0f);

            UpdateFootsteps();   // NEW: silences the footsteps while stunned
            return;
        }

        if (!m_IsPatrol)
        {
            Chasing();
        }
        else
        {
            Patroling();
        }

        // Drive the walk/idle animation from how fast the enemy is actually moving
        if (animator != null)
            animator.SetFloat("Speed", navMeshAgent.velocity.magnitude);

        UpdateFootsteps();   // NEW
    }

    private void Chasing()
    {
        m_PlayerNear = false;
        playerLastPosition = Vector3.zero;

        // When lose sight of the player: go to where they were last seen and look around
        if (!m_PlayerInRange && !m_CaughtPlayer)
        {
            SearchForPlayer();
            return;
        }

        // Player is visible, so reset the search timers
        m_SearchTimer = lookAroundTime;
        m_LookTimer = 0;

        if (!m_CaughtPlayer)
        {
            float distToPlayer = Vector3.Distance(transform.position, m_PlayerPosition);

            if (distToPlayer > chaseStopDistance)
            {
                Move(speedRun);
                navMeshAgent.SetDestination(m_PlayerPosition);
            }
            else
            {
                Stop();

                Vector3 lookDir = m_PlayerPosition - transform.position;
                lookDir.y = 0;
                if (lookDir != Vector3.zero)
                {
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(lookDir),
                        Time.deltaTime * 5f);
                }

                // Start an attack when close enough and off cooldown
                if (Time.time >= m_NextAttackTime && m_PlayerStats != null)
                {
                    m_NextAttackTime = Time.time + attackCooldown;

                    if (animator != null)
                        animator.SetTrigger("Attack");

                    // --- NEW: swing sound plays as the attack starts ---
                    PlayAttackSound();

                    // The damage lands part-way through the swing, giving the player time to block.
                    // Remove this line if you use an Animation Event to call DealDamage instead.
                    Invoke(nameof(DealDamage), attackHitDelay);
                }
            }
        }
    }

    // Applies the hit. Can be called by Invoke or by an Animation Event on the swing frame.
    public void DealDamage()
    {
        if (m_PlayerStats == null) return;

        // If the player has moved away during the swing, the attack misses
        float dist = Vector3.Distance(transform.position, m_PlayerStats.transform.position);
        if (dist > attackReach) return;

        // The blocked sound is now played inside PlayerStats.TakeDamage, where the game decides
        // whether the hit was really blocked (shield up AND the attacker in front).
        m_PlayerStats.TakeDamage(attackDamage - defStat.totalDefense, transform.position);
    }

    void SearchForPlayer()
    {
        navMeshAgent.SetDestination(m_PlayerPosition);

        if (navMeshAgent.pathPending) return;

        if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance + 0.5f)
        {
            // Arrived at the last known position: stand still and look around
            Stop();

            m_LookTimer -= Time.deltaTime;
            if (m_LookTimer <= 0)
            {
                // Choose a new random direction and hold it for interval seconds
                m_TargetRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                m_LookTimer = lookInterval;
            }

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                m_TargetRotation,
                Time.deltaTime * lookTurnSpeed);

            m_SearchTimer -= Time.deltaTime;

            if (m_SearchTimer <= 0)
            {
                // Give up and go back to patrolling
                m_IsPatrol = true;
                m_LookTimer = 0;
                m_WaitTime = startWaitTime;
                m_TimeToRotate = timeToRotate;

                // Build a new patrol route right where the enemy stands,
                // instead of walking back to the old waypoints
                if (regeneratePatrolOnGiveUp)
                    CreateNewPatrolPoints();

                Move(speedWalk);
                navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
            }
        }
        else
        {
            Move(speedRun);
        }
    }

    // Replaces the waypoints with new random ones around the enemy's current position
    void CreateNewPatrolPoints()
    {
        // Same number of points as now, unless a count is set in the Inspector
        int count = newPatrolPointCount > 0
            ? newPatrolPointCount
            : (waypoints != null ? waypoints.Length : 1);
        count = Mathf.Max(1, count);

        // Remove the points from the last time this ran (never the hand-placed or spawner ones)
        DestroyGeneratedPoints();

        Vector3 center = transform.position;
        Transform[] newPoints = new Transform[count];

        for (int i = 0; i < count; i++)
        {
            GameObject point = new GameObject("GeneratedPatrolPoint");
            point.transform.position = RandomNavMeshPoint(center);
            point.transform.SetParent(GetPointsRoot());

            m_GeneratedPoints.Add(point);
            newPoints[i] = point.transform;
        }

        waypoints = newPoints;
        m_CurrentWaypointIndex = 0;
    }

    // Random point in a ring around the center that lies on the NavMesh
    Vector3 RandomNavMeshPoint(Vector3 center)
    {
        for (int i = 0; i < pointPlacementAttempts; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float dist = Random.Range(newPatrolRadius * 0.3f, newPatrolRadius);
            Vector3 candidate = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, navMeshSampleDistance, NavMesh.AllAreas))
                return hit.position;
        }

        // Nowhere valid found, so use the spot the enemy is standing on
        return center;
    }

    void DestroyGeneratedPoints()
    {
        foreach (GameObject p in m_GeneratedPoints)
            if (p != null) Destroy(p);
        m_GeneratedPoints.Clear();
    }

    static Transform GetPointsRoot()
    {
        if (s_PointsRoot == null)
            s_PointsRoot = new GameObject("GeneratedPatrolPoints").transform;
        return s_PointsRoot;
    }

    private void Patroling()
    {
        if (m_PlayerNear)
        {
            if (m_TimeToRotate <= 0)
            {
                Move(speedWalk);
                LookingPlayer(playerLastPosition);
            }
            else
            {
                Stop();
                m_TimeToRotate -= Time.deltaTime;
            }
        }
        else
        {
            m_PlayerNear = false;
            playerLastPosition = Vector3.zero;
            navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
            if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
            {
                if (m_WaitTime <= 0)
                {
                    NextPoint();
                    Move(speedWalk);
                    m_WaitTime = startWaitTime;
                }
                else
                {
                    Stop();
                    m_WaitTime -= Time.deltaTime;
                }
            }
        }
    }

    void Move(float speed)
    {
        navMeshAgent.isStopped = false;
        navMeshAgent.speed = speed;
    }

    void Stop()
    {
        navMeshAgent.isStopped = true;
        navMeshAgent.speed = 0;
    }

    public void NextPoint()
    {
        m_CurrentWaypointIndex = (m_CurrentWaypointIndex + 1) % waypoints.Length;
        navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
    }

    void CaughtPlayer()
    {
        m_CaughtPlayer = true;
    }

    void LookingPlayer(Vector3 player)
    {
        navMeshAgent.SetDestination(player);
        if (Vector3.Distance(transform.position, player) <= 0.3)
        {
            if (m_WaitTime <= 0)
            {
                m_PlayerNear = false;
                Move(speedWalk);
                navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
                m_WaitTime = startWaitTime;
                m_TimeToRotate = timeToRotate;
            }
            else
            {
                Stop();
                m_WaitTime -= Time.deltaTime;
            }
        }
    }

    void EnvironmentView()
    {
        m_PlayerInRange = false;

        Collider[] playerInRange = Physics.OverlapSphere(transform.position, viewRadius, playerMask);

        for (int i = 0; i < playerInRange.Length; i++)
        {
            Transform player = playerInRange[i].transform;

            // A dead player is no longer a target
            PlayerStats stats = player.GetComponentInParent<PlayerStats>();
            if (stats != null && stats.isDead)
                continue;

            Vector3 dirToPlayer = (player.position - transform.position).normalized;

            // Normally the player must be inside the view cone.
            // While the alert timer is running (just got hit), any direction counts.
            bool inViewCone = Vector3.Angle(transform.forward, dirToPlayer) < viewAngle / 2;
            if (inViewCone || m_AlertTimer > 0)
            {
                float dstToPlayer = Vector3.Distance(transform.position, player.position);
                if (!Physics.Raycast(transform.position, dirToPlayer, dstToPlayer, obstacleMask))
                {
                    m_PlayerInRange = true;
                    m_IsPatrol = false;
                }
                else
                {
                    m_PlayerInRange = false;
                }
            }

            if (Vector3.Distance(transform.position, player.position) > viewRadius)
            {
                m_PlayerInRange = false;
            }

            if (m_PlayerInRange)
            {
                m_PlayerPosition = player.transform.position;
                m_PlayerStats = stats;
            }
        }
    }
}