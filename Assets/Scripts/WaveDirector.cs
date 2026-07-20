using UnityEngine;

public class WaveDirector : MonoBehaviour
{
    [Header("Run Timing")]
    public float finalBossTime = 1200f;

    [Header("Scheduled Boss Times")]
    public float bossOneTime = 300f;
    public float bossTwoTime = 600f;
    public float bossThreeTime = 900f;

    [Header("8 Wave Shop Loop")]
    public bool useWaveShopLoop = true;
    public int totalWaves = 8;
    public float baseWaveDuration = 105f;
    public float lateWaveDurationBonus = 10f;
    public int waveGoldReward = 85;
    public int waveShardReward = 1;

    [Header("References")]
    public LevelUpMenu levelUpMenu;
    public ScheduledBossDirector scheduledBossDirector;

    [Header("Current Wave State")]
    public WavePhase currentPhase;
    public WaveTheme currentTheme;
    public float runTime;
    public int currentWave = 1;
    public float currentWaveTimer;
    public bool waveClearPhaseActive;
    public bool shopPhaseActive;
    public int enemiesRemainingAtWaveEnd;

    public float BossSpawnTime
    {
        get { return finalBossTime; }
    }

    void Start()
    {
        if (levelUpMenu == null)
            levelUpMenu = FindObjectOfType<LevelUpMenu>();

        if (scheduledBossDirector == null)
            scheduledBossDirector = FindObjectOfType<ScheduledBossDirector>();

        ApplyWaveTheme();
    }

    void Update()
    {
        if (RunManager.Instance != null && !RunManager.Instance.IsCombatRunning())
            return;

        if (shopPhaseActive)
            return;

        runTime += Time.deltaTime;

        UpdatePhase();

        if (!useWaveShopLoop)
            return;

        if (currentPhase == WavePhase.BossPhase)
            return;

        if (IsScheduledBossActive())
            return;

        if (waveClearPhaseActive)
        {
            enemiesRemainingAtWaveEnd = CountLivingEnemies();

            if (enemiesRemainingAtWaveEnd <= 0)
                OpenShopAfterClear();

            return;
        }

        currentWaveTimer += Time.deltaTime;

        if (currentWaveTimer >= GetCurrentWaveDuration())
            StartWaveClearPhase();
    }

    void UpdatePhase()
    {
        if (runTime >= finalBossTime)
        {
            currentPhase = WavePhase.BossPhase;
            return;
        }

        if (currentWave <= 2)
            currentPhase = WavePhase.EarlySwarm;
        else if (currentWave <= 3)
            currentPhase = WavePhase.GoblinEntry;
        else if (currentWave <= 5)
            currentPhase = WavePhase.OgreEntry;
        else if (currentWave <= 7)
            currentPhase = WavePhase.ElitePressure;
        else
            currentPhase = WavePhase.HeavyMixedWaves;
    }

    void ApplyWaveTheme()
    {
        switch (Mathf.Clamp(currentWave, 1, totalWaves))
        {
            case 1: currentTheme = WaveTheme.Intro; break;
            case 2: currentTheme = WaveTheme.Horde; break;
            case 3: currentTheme = WaveTheme.Bruiser; break;
            case 4: currentTheme = WaveTheme.RangedPressure; break;
            case 5: currentTheme = WaveTheme.SupportLine; break;
            case 6: currentTheme = WaveTheme.Hunt; break;
            case 7: currentTheme = WaveTheme.Siege; break;
            default: currentTheme = WaveTheme.Chaos; break;
        }
    }

    public float GetCurrentWaveDuration()
    {
        float duration = baseWaveDuration;

        if (currentWave >= 6)
            duration += lateWaveDurationBonus;

        return duration;
    }

    public float GetRemainingWaveTime()
    {
        if (shopPhaseActive || waveClearPhaseActive)
            return 0f;

        if (currentPhase == WavePhase.BossPhase)
            return 0f;

        return Mathf.Max(0f, GetCurrentWaveDuration() - currentWaveTimer);
    }

    public float GetRemainingBossTime()
    {
        return Mathf.Max(0f, finalBossTime - runTime);
    }

    public float GetRemainingMajorEncounterTime()
    {
        float nextBoss = GetNextScheduledBossTime();

        if (nextBoss > 0f)
            return Mathf.Max(0f, nextBoss - runTime);

        return Mathf.Max(0f, finalBossTime - runTime);
    }

    public MajorEncounterType GetNextMajorEncounterType()
    {
        float nextBoss = GetNextScheduledBossTime();
        return nextBoss > 0f ? MajorEncounterType.Boss : MajorEncounterType.FinalBoss;
    }

    public string GetNextMajorEncounterLabel()
    {
        return GetNextMajorEncounterType() == MajorEncounterType.Boss ? "Boss" : "Final Boss";
    }

    public bool IsMajorEncounterActive()
    {
        if (scheduledBossDirector != null && scheduledBossDirector.IsBossActive)
            return true;

        return currentPhase == WavePhase.BossPhase;
    }

    float GetNextScheduledBossTime()
    {
        if (scheduledBossDirector != null)
            return scheduledBossDirector.GetNextPendingBossTime(runTime);

        if (runTime < bossOneTime) return bossOneTime;
        if (runTime < bossTwoTime) return bossTwoTime;
        if (runTime < bossThreeTime) return bossThreeTime;
        return -1f;
    }

    public string GetWaveTitle()
    {
        switch (currentTheme)
        {
            case WaveTheme.Intro: return "Intro Swarm";
            case WaveTheme.Horde: return "Rat Horde";
            case WaveTheme.Bruiser: return "Bruiser Check";
            case WaveTheme.RangedPressure: return "Ranged Pressure";
            case WaveTheme.SupportLine: return "Support Line";
            case WaveTheme.Hunt: return "Assassin Hunt";
            case WaveTheme.Siege: return "Siege Wave";
            case WaveTheme.Chaos: return "Chaos Wave";
        }

        return "Unknown";
    }

    void StartWaveClearPhase()
    {
        waveClearPhaseActive = true;
        currentWaveTimer = GetCurrentWaveDuration();
        enemiesRemainingAtWaveEnd = CountLivingEnemies();

        Debug.Log("Wave " + currentWave + " timer ended. Spawning stopped. Clear remaining enemies: " + enemiesRemainingAtWaveEnd);

        if (enemiesRemainingAtWaveEnd <= 0)
            OpenShopAfterClear();
    }

    void OpenShopAfterClear()
    {
        waveClearPhaseActive = false;
        shopPhaseActive = true;

        if (RunManager.Instance != null)
        {
            RunManager.Instance.AddRunCoins(GetCurrentWaveGoldReward());
            RunManager.Instance.AddChaosShards(GetCurrentWaveShardReward());
            RunManager.Instance.EnterShopPhase();
        }

        if (levelUpMenu == null)
            levelUpMenu = FindObjectOfType<LevelUpMenu>();

        if (levelUpMenu != null)
            levelUpMenu.ShowWaveShop(this);
        else
            Debug.LogWarning("Wave cleared, but LevelUpMenu/Shop panel was not found.");

        Debug.Log("Wave " + currentWave + " cleared. Safe Zone Shop opened.");
    }

    int CountLivingEnemies()
    {
        return EnemyHealth.Living.Count;
    }

    public void StartNextWave()
    {
        currentWave = Mathf.Min(currentWave + 1, totalWaves);
        currentWaveTimer = 0f;
        waveClearPhaseActive = false;
        shopPhaseActive = false;
        enemiesRemainingAtWaveEnd = 0;

        ApplyWaveTheme();

        if (RunManager.Instance != null)
            RunManager.Instance.ExitShopPhase();

        Debug.Log("Wave " + currentWave + " started: " + GetWaveTitle());
    }

    public bool ShouldSpawnNormalEnemies()
    {
        if (shopPhaseActive || waveClearPhaseActive)
            return false;

        if (IsScheduledBossActive())
            return false;

        if (RunManager.Instance != null && !RunManager.Instance.IsCombatRunning())
            return false;

        return currentPhase != WavePhase.BossPhase;
    }

    bool IsScheduledBossActive()
    {
        return scheduledBossDirector != null && scheduledBossDirector.IsBossActive;
    }

    public float GetEliteChanceBonus()
    {
        switch (currentTheme)
        {
            case WaveTheme.Intro:
            case WaveTheme.Horde:
                return 0f;
            case WaveTheme.Bruiser:
            case WaveTheme.RangedPressure:
                return 0.004f;
            case WaveTheme.SupportLine:
            case WaveTheme.Hunt:
                return 0.010f;
            case WaveTheme.Siege:
            case WaveTheme.Chaos:
                return 0.018f;
        }

        return 0f;
    }

    public float GetSpawnIntervalMultiplier()
    {
        switch (currentTheme)
        {
            case WaveTheme.Horde: return 0.48f;
            case WaveTheme.Intro: return 0.80f;
            case WaveTheme.Bruiser: return 1.35f;
            case WaveTheme.RangedPressure: return 0.95f;
            case WaveTheme.SupportLine: return 1.10f;
            case WaveTheme.Hunt: return 0.95f;
            case WaveTheme.Siege: return 1.45f;
            case WaveTheme.Chaos: return 0.70f;
        }

        return 1f;
    }

    public EnemyArchetypeType PickEnemyArchetype()
    {
        float r = Random.value;

        switch (currentTheme)
        {
            case WaveTheme.Intro:
                if (r < 0.80f) return EnemyArchetypeType.Slime;
                return EnemyArchetypeType.Goblin;

            case WaveTheme.Horde:
                if (r < 0.75f) return EnemyArchetypeType.RatSwarm;
                if (r < 0.90f) return EnemyArchetypeType.Slime;
                return EnemyArchetypeType.Goblin;

            case WaveTheme.Bruiser:
                if (r < 0.65f) return EnemyArchetypeType.OrcBruiser;
                if (r < 0.85f) return EnemyArchetypeType.Goblin;
                return EnemyArchetypeType.Slime;

            case WaveTheme.RangedPressure:
                if (r < 0.45f) return EnemyArchetypeType.Archer;
                if (r < 0.75f) return EnemyArchetypeType.Goblin;
                return EnemyArchetypeType.OrcBruiser;

            case WaveTheme.SupportLine:
                if (r < 0.18f) return EnemyArchetypeType.Shaman;
                if (r < 0.62f) return EnemyArchetypeType.OrcBruiser;
                if (r < 0.82f) return EnemyArchetypeType.Archer;
                return EnemyArchetypeType.Goblin;

            case WaveTheme.Hunt:
                if (r < 0.35f) return EnemyArchetypeType.Assassin;
                if (r < 0.70f) return EnemyArchetypeType.Berserker;
                if (r < 0.88f) return EnemyArchetypeType.Goblin;
                return EnemyArchetypeType.Archer;

            case WaveTheme.Siege:
                if (r < 0.38f) return EnemyArchetypeType.StoneGolem;
                if (r < 0.65f) return EnemyArchetypeType.Archer;
                if (r < 0.82f) return EnemyArchetypeType.Shaman;
                return EnemyArchetypeType.OrcBruiser;

            case WaveTheme.Chaos:
                if (r < 0.15f) return EnemyArchetypeType.Necromancer;
                if (r < 0.30f) return EnemyArchetypeType.StoneGolem;
                if (r < 0.45f) return EnemyArchetypeType.Assassin;
                if (r < 0.60f) return EnemyArchetypeType.Berserker;
                if (r < 0.75f) return EnemyArchetypeType.Archer;
                if (r < 0.88f) return EnemyArchetypeType.OrcBruiser;
                return EnemyArchetypeType.RatSwarm;
        }

        return EnemyArchetypeType.Slime;
    }


    public int GetCurrentWaveGoldReward()
    {
        // Shop economy target: player should usually afford 1-2 common/uncommon upgrades per shop,
        // while rare/epic purchases still require saving.
        return waveGoldReward + Mathf.Max(0, currentWave - 1) * 22;
    }

    public int GetCurrentWaveShardReward()
    {
        // Keep shards controlled. Weapon buying should be meaningful, not spammed every shop.
        if (currentWave >= 7) return waveShardReward + 1;
        return waveShardReward;
    }

    public int GetPressureBurstCount()
    {
        switch (currentTheme)
        {
            case WaveTheme.Intro: return 3;
            case WaveTheme.Horde: return 9;
            case WaveTheme.Bruiser: return 2;
            case WaveTheme.RangedPressure: return 4;
            case WaveTheme.SupportLine: return 3;
            case WaveTheme.Hunt: return 4;
            case WaveTheme.Siege: return 2;
            case WaveTheme.Chaos: return 7;
        }

        return 0;
    }

    public EnemyArchetypeType GetPressureBurstArchetype()
    {
        switch (currentTheme)
        {
            case WaveTheme.Intro: return EnemyArchetypeType.Goblin;
            case WaveTheme.Horde: return EnemyArchetypeType.RatSwarm;
            case WaveTheme.Bruiser: return EnemyArchetypeType.OrcBruiser;
            case WaveTheme.RangedPressure: return EnemyArchetypeType.Archer;
            case WaveTheme.SupportLine: return EnemyArchetypeType.Shaman;
            case WaveTheme.Hunt: return Random.value < 0.5f ? EnemyArchetypeType.Assassin : EnemyArchetypeType.Berserker;
            case WaveTheme.Siege: return EnemyArchetypeType.StoneGolem;
            case WaveTheme.Chaos: return Random.value < 0.5f ? EnemyArchetypeType.RatSwarm : EnemyArchetypeType.Assassin;
        }

        return EnemyArchetypeType.Slime;
    }


    // Kept for backward compatibility with older EnemySpawner versions.
    public float GetSlimeChance() { return 1f; }
    public float GetGoblinChance() { return 0f; }
    public float GetOgreChance() { return 0f; }
}
