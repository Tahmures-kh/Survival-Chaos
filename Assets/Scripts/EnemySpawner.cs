using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Elite Settings")]
    public float eliteChance = 0.006f;
    public float eliteStartTime = 60f;

    [Header("Elite Shard Reward")]
    public int eliteMinShards = 1;
    public int eliteMaxShards = 1;

    [Range(0f, 1f)]
    public float eliteShardDropChance = 0.06f;

    [Header("Base Enemy Prefabs")]
    public GameObject slimeNormal;
    public GameObject goblinFast;
    public GameObject ogreTank;

    [Header("Optional Dedicated Enemy Prefabs")]
    public GameObject ratSwarmPrefab;
    public GameObject orcBruiserPrefab;
    public GameObject archerPrefab;
    public GameObject shamanPrefab;
    public GameObject berserkerPrefab;
    public GameObject assassinPrefab;
    public GameObject stoneGolemPrefab;
    public GameObject necromancerPrefab;

    [Header("References")]
    public Transform player;
    public WaveDirector waveDirector;

    [Header("Spawn Area")]
    public float spawnDistance = 6f;

    [Header("Arena Bounds")]
    // Keep spawns inside the walled map. Half-size of the playable square,
    // minus a margin so enemies never appear inside/behind the boundary walls.
    public float arenaHalfSize = 30f;
    public float arenaEdgeMargin = 1.5f;

    [Header("Spawn Scaling")]
    public float startingSpawnInterval = 2.1f;
    public float minimumSpawnInterval = 0.72f;
    public float spawnIntervalDecreasePerSecond = 0.0025f;

    [Header("Wave Life / Pressure Bursts")]
    public bool enablePressureBursts = true;
    public float firstBurstDelay = 18f;
    public float burstInterval = 28f;
    public int maxLivingEnemies = 90;

    private float nextSpawnTime;
    private float nextBurstTime;
    private float gameTimer;

    void Start()
    {
        nextSpawnTime = Time.time + startingSpawnInterval;
        nextBurstTime = Time.time + firstBurstDelay;

        if (waveDirector == null)
            waveDirector = FindObjectOfType<WaveDirector>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        gameTimer += Time.deltaTime;

        if (waveDirector != null && !waveDirector.ShouldSpawnNormalEnemies())
            return;

        if (CountLivingEnemies() >= maxLivingEnemies)
            return;

        if (enablePressureBursts && Time.time >= nextBurstTime)
        {
            SpawnPressureBurst();
            nextBurstTime = Time.time + burstInterval;
        }

        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + GetCurrentSpawnInterval();
        }
    }

    float GetCurrentSpawnInterval()
    {
        float interval = startingSpawnInterval - gameTimer * spawnIntervalDecreasePerSecond;
        interval = Mathf.Max(interval, minimumSpawnInterval);

        if (waveDirector != null)
            interval *= waveDirector.GetSpawnIntervalMultiplier();

        return Mathf.Max(minimumSpawnInterval, interval);
    }

    void SpawnEnemy()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (player == null) return;

        EnemyArchetypeType archetype = ChooseArchetypeByWave();
        GameObject enemyToSpawn = GetPrefabForArchetype(archetype);
        if (enemyToSpawn == null) return;

        Vector2 spawnPosition = GetSpawnPosition(spawnDistance);

        GameObject spawnedEnemy = Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);

        EnemyArchetypeRuntime runtime = spawnedEnemy.GetComponent<EnemyArchetypeRuntime>();
        if (runtime == null)
            runtime = spawnedEnemy.AddComponent<EnemyArchetypeRuntime>();

        runtime.ApplyArchetype(archetype, slimeNormal);

        TryMakeElite(spawnedEnemy, archetype);
    }

    // Picks a point around the player at the given distance, then clamps it to
    // the arena so enemies never spawn outside (or inside) the boundary walls.
    // Tries a few random directions first so clamping rarely changes the shape
    // of the spawn ring; falls back to a hard clamp if the player hugs a wall.
    Vector2 GetSpawnPosition(float distance)
    {
        float limit = arenaHalfSize - arenaEdgeMargin;
        Vector2 playerPos = player.position;

        for (int attempt = 0; attempt < 6; attempt++)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;
            if (dir == Vector2.zero) dir = Vector2.right;

            Vector2 candidate = playerPos + dir * distance;

            if (Mathf.Abs(candidate.x) <= limit && Mathf.Abs(candidate.y) <= limit)
                return candidate;
        }

        Vector2 fallbackDir = Random.insideUnitCircle.normalized;
        if (fallbackDir == Vector2.zero) fallbackDir = Vector2.right;

        Vector2 clamped = playerPos + fallbackDir * distance;
        clamped.x = Mathf.Clamp(clamped.x, -limit, limit);
        clamped.y = Mathf.Clamp(clamped.y, -limit, limit);
        return clamped;
    }


    void SpawnPressureBurst()
    {
        if (waveDirector == null) return;
        if (!waveDirector.ShouldSpawnNormalEnemies()) return;

        int count = waveDirector.GetPressureBurstCount();
        if (count <= 0) return;

        EnemyArchetypeType preferred = waveDirector.GetPressureBurstArchetype();

        for (int i = 0; i < count; i++)
        {
            if (CountLivingEnemies() >= maxLivingEnemies) break;
            SpawnSpecificEnemy(preferred, 7.0f + Random.Range(-0.6f, 0.8f));
        }

        Debug.Log("Pressure burst spawned: " + count + " x " + preferred);
    }

    void SpawnSpecificEnemy(EnemyArchetypeType archetype, float distance)
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (player == null) return;

        GameObject enemyToSpawn = GetPrefabForArchetype(archetype);
        if (enemyToSpawn == null) return;

        Vector2 spawnPosition = GetSpawnPosition(distance);
        GameObject spawnedEnemy = Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);

        EnemyArchetypeRuntime runtime = spawnedEnemy.GetComponent<EnemyArchetypeRuntime>();
        if (runtime == null)
            runtime = spawnedEnemy.AddComponent<EnemyArchetypeRuntime>();

        runtime.ApplyArchetype(archetype, slimeNormal);
        TryMakeElite(spawnedEnemy, archetype);
    }

    int CountLivingEnemies()
    {
        return EnemyHealth.Living.Count;
    }

    EnemyArchetypeType ChooseArchetypeByWave()
    {
        if (waveDirector == null)
            return EnemyArchetypeType.Slime;

        return waveDirector.PickEnemyArchetype();
    }

    GameObject GetPrefabForArchetype(EnemyArchetypeType archetype)
    {
        switch (archetype)
        {
            case EnemyArchetypeType.Slime:
                return slimeNormal;
            case EnemyArchetypeType.Goblin:
                return goblinFast != null ? goblinFast : slimeNormal;
            case EnemyArchetypeType.RatSwarm:
                return ratSwarmPrefab != null ? ratSwarmPrefab : slimeNormal;
            case EnemyArchetypeType.OrcBruiser:
                return orcBruiserPrefab != null ? orcBruiserPrefab : (ogreTank != null ? ogreTank : slimeNormal);
            case EnemyArchetypeType.Archer:
                return archerPrefab != null ? archerPrefab : (goblinFast != null ? goblinFast : slimeNormal);
            case EnemyArchetypeType.Shaman:
                return shamanPrefab != null ? shamanPrefab : (ogreTank != null ? ogreTank : slimeNormal);
            case EnemyArchetypeType.Berserker:
                return berserkerPrefab != null ? berserkerPrefab : (ogreTank != null ? ogreTank : slimeNormal);
            case EnemyArchetypeType.Assassin:
                return assassinPrefab != null ? assassinPrefab : (goblinFast != null ? goblinFast : slimeNormal);
            case EnemyArchetypeType.StoneGolem:
                return stoneGolemPrefab != null ? stoneGolemPrefab : (ogreTank != null ? ogreTank : slimeNormal);
            case EnemyArchetypeType.Necromancer:
                return necromancerPrefab != null ? necromancerPrefab : (ogreTank != null ? ogreTank : slimeNormal);
        }

        return slimeNormal;
    }

    void TryMakeElite(GameObject enemy, EnemyArchetypeType archetype)
    {
        if (enemy == null) return;
        if (gameTimer < eliteStartTime) return;

        // Do not turn tiny swarm units into elites; it makes horde waves feel wrong.
        if (archetype == EnemyArchetypeType.RatSwarm)
            return;

        float finalEliteChance = eliteChance;

        if (waveDirector != null)
            finalEliteChance += waveDirector.GetEliteChanceBonus();

        if (Random.value > finalEliteChance)
            return;

        EliteEnemy elite = enemy.GetComponent<EliteEnemy>();

        if (elite == null)
            elite = enemy.AddComponent<EliteEnemy>();

        int randomEliteType = Random.Range(1, 5);
        elite.eliteType = (EliteType)randomEliteType;

        ChaosShardReward shardReward = enemy.GetComponent<ChaosShardReward>();

        if (shardReward == null)
            shardReward = enemy.AddComponent<ChaosShardReward>();

        shardReward.minShards = eliteMinShards;
        shardReward.maxShards = eliteMaxShards;
        shardReward.dropChance = eliteShardDropChance;

        Debug.Log("Elite created: " + archetype + " | shard reward chance: " + eliteShardDropChance);
    }
}
