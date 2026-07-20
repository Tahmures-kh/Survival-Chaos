using UnityEngine;

public class ScheduledBossDirector : MonoBehaviour
{
    [Header("Scheduled Boss Timeline")]
    public float bossOneTime = 300f;
    public float bossTwoTime = 600f;
    public float bossThreeTime = 900f;

    [Header("Boss Prefab")]
    public GameObject scheduledBossPrefab;
    public Transform player;
    public float spawnDistance = 7f;

    [Header("Boss Rewards")]
    public int bossOneGoldReward = 180;
    public int bossTwoGoldReward = 280;
    public int bossThreeGoldReward = 420;
    public int bossOneShardReward = 1;
    public int bossTwoShardReward = 2;
    public int bossThreeShardReward = 3;

    [Header("Runtime")]
    public int nextBossIndex = 1;
    public bool bossOneDefeated;
    public bool bossTwoDefeated;
    public bool bossThreeDefeated;

    private GameObject activeBoss;
    private EnemyHealth activeBossHealth;
    private int activeBossIndex;
    private bool rewardPending;

    public bool IsBossActive
    {
        get { return activeBoss != null; }
    }

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (scheduledBossPrefab == null && RunManager.Instance != null)
            scheduledBossPrefab = RunManager.Instance.finalBossPrefab;
    }

    void Update()
    {
        if (RunManager.Instance == null)
            return;

        if (RunManager.Instance.currentState != RunState.Running)
            return;

        if (activeBoss != null)
        {
            if (activeBossHealth == null || activeBossHealth.currentHealth <= 0)
                CompleteActiveBoss();

            return;
        }

        TrySpawnScheduledBoss(RunManager.Instance.runTimer);
    }

    void TrySpawnScheduledBoss(float runTime)
    {
        if (nextBossIndex == 1 && runTime >= bossOneTime && !bossOneDefeated)
        {
            SpawnBoss(1);
            return;
        }

        if (nextBossIndex == 2 && runTime >= bossTwoTime && !bossTwoDefeated)
        {
            SpawnBoss(2);
            return;
        }

        if (nextBossIndex == 3 && runTime >= bossThreeTime && !bossThreeDefeated)
        {
            SpawnBoss(3);
        }
    }

    void SpawnBoss(int index)
    {
        if (scheduledBossPrefab == null)
        {
            Debug.LogWarning("ScheduledBossDirector has no scheduledBossPrefab. Assign a boss prefab or RunManager.finalBossPrefab.");
            MarkBossSkipped(index);
            return;
        }

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        Vector3 spawnPosition = Vector3.zero;
        if (player != null)
            spawnPosition = player.position + (Vector3)(Random.insideUnitCircle.normalized * spawnDistance);

        activeBoss = Instantiate(scheduledBossPrefab, spawnPosition, Quaternion.identity);
        activeBoss.name = "Scheduled Boss " + index;
        activeBossIndex = index;
        rewardPending = true;

        // Important: if we reuse the final boss prefab, scheduled bosses must NOT trigger victory.
        FinalBoss finalBossComponent = activeBoss.GetComponent<FinalBoss>();
        if (finalBossComponent != null)
            Destroy(finalBossComponent);

        // If the reused prefab has FinalBoss BossAI, remove it so it does not overwrite scheduled boss stats.
        BossAI bossAI = activeBoss.GetComponent<BossAI>();
        if (bossAI != null)
            Destroy(bossAI);

        activeBossHealth = activeBoss.GetComponent<EnemyHealth>();
        if (activeBossHealth == null)
            activeBossHealth = activeBoss.AddComponent<EnemyHealth>();

        int hp = 700;
        int damage = 18;
        float scale = 1.8f;

        if (index == 2)
        {
            hp = 1200;
            damage = 24;
            scale = 2.05f;
        }
        else if (index == 3)
        {
            hp = 1800;
            damage = 32;
            scale = 2.35f;
        }

        activeBossHealth.maxHealth = hp;
        activeBossHealth.currentHealth = hp;
        activeBossHealth.xpAmount = 0;

        EnemyDamage enemyDamage = activeBoss.GetComponent<EnemyDamage>();
        if (enemyDamage == null)
            enemyDamage = activeBoss.AddComponent<EnemyDamage>();
        enemyDamage.damage = damage;

        EnemyFollow follow = activeBoss.GetComponent<EnemyFollow>();
        if (follow != null)
            follow.moveSpeed = index == 1 ? 1.1f : index == 2 ? 1.25f : 1.4f;

        activeBoss.transform.localScale = new Vector3(scale, scale, 1f);

        SpriteRenderer sr = activeBoss.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (index == 1) sr.color = new Color(1f, 0.55f, 0.2f, 1f);
            if (index == 2) sr.color = new Color(0.75f, 0.25f, 1f, 1f);
            if (index == 3) sr.color = new Color(1f, 0.15f, 0.15f, 1f);
        }

        Debug.Log("Scheduled Boss " + index + " spawned.");
    }

    void CompleteActiveBoss()
    {
        if (rewardPending && RunManager.Instance != null)
        {
            RunManager.Instance.AddRunCoins(GetGoldReward(activeBossIndex));
            RunManager.Instance.AddChaosShards(GetShardReward(activeBossIndex));
            rewardPending = false;
        }

        if (activeBossIndex == 1) bossOneDefeated = true;
        if (activeBossIndex == 2) bossTwoDefeated = true;
        if (activeBossIndex == 3) bossThreeDefeated = true;

        nextBossIndex = Mathf.Clamp(activeBossIndex + 1, 1, 4);

        activeBoss = null;
        activeBossHealth = null;
        activeBossIndex = 0;

        Debug.Log("Scheduled Boss defeated. Next boss index: " + nextBossIndex);
    }

    void MarkBossSkipped(int index)
    {
        if (index == 1) bossOneDefeated = true;
        if (index == 2) bossTwoDefeated = true;
        if (index == 3) bossThreeDefeated = true;
        nextBossIndex = Mathf.Clamp(index + 1, 1, 4);
    }

    int GetGoldReward(int index)
    {
        if (index == 1) return bossOneGoldReward;
        if (index == 2) return bossTwoGoldReward;
        return bossThreeGoldReward;
    }

    int GetShardReward(int index)
    {
        if (index == 1) return bossOneShardReward;
        if (index == 2) return bossTwoShardReward;
        return bossThreeShardReward;
    }

    public float GetNextPendingBossTime(float currentRunTime)
    {
        if (!bossOneDefeated && nextBossIndex <= 1) return bossOneTime;
        if (!bossTwoDefeated && nextBossIndex <= 2) return bossTwoTime;
        if (!bossThreeDefeated && nextBossIndex <= 3) return bossThreeTime;
        return -1f;
    }
}
