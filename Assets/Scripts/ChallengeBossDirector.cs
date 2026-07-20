using UnityEngine;

public class ChallengeBossDirector : MonoBehaviour
{
    public static ChallengeBossDirector Instance;

    [Header("Challenge Boss UI Runtime Restore")]
    public bool autoRestoreChallengeBossUI = true;
    private ChallengeBossSummonUI runtimeChallengeBossUI;

    [Header("Challenge Timing")]
    public bool enableChallengeBosses = true;
    public bool autoSummonWhenReady = false;
    public float firstChallengeDelay = 30f;
    public float minCooldownAfterDefeat = 120f;
    public float maxCooldownAfterDefeat = 150f;

    [Tooltip("Kept for backwards compatibility. V24 uses maxChallengesPerType instead.")]
    public int maxChallengeBossesPerRun = 21;

    [Tooltip("Each boss category can be summoned this many times per run. Gold 7 + XP 7 + Weapon 7 is possible if the player is greedy and strong enough.")]
    public int maxChallengesPerType = 7;

    [Header("Spawn")]
    public Transform player;
    public float spawnDistance = 7.5f;
    public GameObject goldChallengeBossPrefab;
    public GameObject xpChallengeBossPrefab;
    public GameObject weaponChallengeBossPrefab;

    [Header("Base Rewards")]
    public int baseChaosShards = 1;
    public int baseGoldReward = 60;
    public int baseXPReward = 80;

    [Header("Difficulty Scaling")]
    public float healthIncreasePerChallenge = 0.55f;
    public float damageIncreasePerChallenge = 0.32f;
    public float speedIncreasePerChallenge = 0.06f;

    [Header("Runtime - Read Only")]
    public int challengeBossesSpawned = 0;
    public int challengeBossesDefeated = 0;

    [Tooltip("True if at least one challenge boss is alive. Use the per-type alive flags for gameplay.")]
    public bool challengeBossAlive = false;

    [Tooltip("Kept for old UI compatibility. V24 uses per-type ready times.")]
    public float nextChallengeTime = 0f;

    [Header("Runtime - Per Type")]
    public int goldBossesSpawned = 0;
    public int xpBossesSpawned = 0;
    public int weaponBossesSpawned = 0;

    public bool goldBossAlive = false;
    public bool xpBossAlive = false;
    public bool weaponBossAlive = false;

    public float nextGoldChallengeTime = 0f;
    public float nextXPChallengeTime = 0f;
    public float nextWeaponChallengeTime = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        FindPlayerIfNeeded();
        EnsureChallengeBossUIForCombat();

        float readyTime = Time.time + firstChallengeDelay;
        nextChallengeTime = readyTime;
        nextGoldChallengeTime = readyTime;
        nextXPChallengeTime = readyTime;
        nextWeaponChallengeTime = readyTime;
    }

    void Update()
    {
        UpdateGlobalAliveFlag();
        EnsureChallengeBossUIForCombat();

        if (!enableChallengeBosses) return;
        if (!autoSummonWhenReady) return;

        // Debug/auto mode only. Real gameplay uses the UI buttons.
        if (CanSummonChallenge(ChallengeBossType.Gold))
            SummonChallengeBoss(ChallengeBossType.Gold);
        if (CanSummonChallenge(ChallengeBossType.XP))
            SummonChallengeBoss(ChallengeBossType.XP);
        if (CanSummonChallenge(ChallengeBossType.Weapon))
            SummonChallengeBoss(ChallengeBossType.Weapon);
    }

    void FindPlayerIfNeeded()
    {
        if (player != null) return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;
    }

    public bool CanSummonChallenge()
    {
        return CanSummonChallenge(ChallengeBossType.Gold) ||
               CanSummonChallenge(ChallengeBossType.XP) ||
               CanSummonChallenge(ChallengeBossType.Weapon);
    }

    public bool CanSummonChallenge(ChallengeBossType bossType)
    {
        if (!enableChallengeBosses) return false;

        if (RunManager.Instance != null && RunManager.Instance.currentState != RunState.Running)
            return false;

        if (GetSpawnedCount(bossType) >= maxChallengesPerType)
            return false;

        if (IsBossAlive(bossType))
            return false;

        return Time.time >= GetNextReadyTime(bossType);
    }

    public float GetTimeUntilReady()
    {
        return Mathf.Min(
            GetTimeUntilReady(ChallengeBossType.Gold),
            GetTimeUntilReady(ChallengeBossType.XP),
            GetTimeUntilReady(ChallengeBossType.Weapon)
        );
    }

    public float GetTimeUntilReady(ChallengeBossType bossType)
    {
        if (GetSpawnedCount(bossType) >= maxChallengesPerType)
            return 0f;

        if (IsBossAlive(bossType))
            return 0f;

        return Mathf.Max(0f, GetNextReadyTime(bossType) - Time.time);
    }

    public string GetChallengeStatusText()
    {
        if (!enableChallengeBosses)
            return "Challenges disabled";

        if (AllChallengeTypesFinished())
            return "No challenges left";

        if (CanSummonChallenge())
            return "Challenge ready";

        return "Cooldowns running";
    }

    public string GetChallengeStatusText(ChallengeBossType bossType)
    {
        if (!enableChallengeBosses)
            return "Disabled";

        if (GetSpawnedCount(bossType) >= maxChallengesPerType)
            return "Done";

        if (IsBossAlive(bossType))
            return "Alive";

        float remaining = GetTimeUntilReady(bossType);
        if (remaining <= 0f)
            return "Ready";

        return FormatTime(remaining);
    }

    public string GetDangerText()
    {
        int nextNumber = Mathf.Clamp(challengeBossesSpawned + 1, 1, maxChallengesPerType * 3);

        if (nextNumber <= 3)
            return "Danger: Low";
        if (nextNumber <= 7)
            return "Danger: Medium";
        if (nextNumber <= 13)
            return "Danger: High";

        return "Danger: Extreme";
    }

    public string GetCounterText()
    {
        // V24 removed visible summon count from UI, but this remains for old references/debug.
        return "";
    }

    public void SpawnNextChallengeBoss()
    {
        ChallengeBossType bossType = RollReadyChallengeBossType();
        SummonChallengeBoss(bossType);
    }

    public bool SummonChallengeBoss(ChallengeBossType bossType)
    {
        if (!CanSummonChallenge(bossType))
            return false;

        FindPlayerIfNeeded();

        if (player == null)
        {
            Debug.LogWarning("ChallengeBossDirector: Player not found.");
            ScheduleNextChallenge(bossType);
            return false;
        }

        GameObject prefab = GetPrefabForType(bossType);

        if (prefab == null)
        {
            Debug.LogWarning("ChallengeBossDirector: Missing prefab for " + bossType + " Challenge Boss.");
            ScheduleNextChallenge(bossType);
            return false;
        }

        IncrementSpawnedCount(bossType);
        challengeBossesSpawned++;

        int challengeNumber = challengeBossesSpawned;

        Vector3 spawnPosition = GetSafeSpawnPosition();
        GameObject boss = Instantiate(prefab, spawnPosition, Quaternion.identity);
        boss.name = bossType + " Challenge Boss #" + challengeNumber;

        ConfigureChallengeBoss(boss, bossType, challengeNumber);

        SetBossAlive(bossType, true);
        UpdateGlobalAliveFlag();

        Debug.Log("CHALLENGE BOSS SUMMONED | Type: " + bossType + " | Total Challenge #: " + challengeNumber);
        return true;
    }

    ChallengeBossType RollReadyChallengeBossType()
    {
        bool goldReady = CanSummonChallenge(ChallengeBossType.Gold);
        bool xpReady = CanSummonChallenge(ChallengeBossType.XP);
        bool weaponReady = CanSummonChallenge(ChallengeBossType.Weapon);

        for (int i = 0; i < 8; i++)
        {
            int roll = Random.Range(0, 3);
            if (roll == 0 && goldReady) return ChallengeBossType.Gold;
            if (roll == 1 && xpReady) return ChallengeBossType.XP;
            if (roll == 2 && weaponReady) return ChallengeBossType.Weapon;
        }

        if (goldReady) return ChallengeBossType.Gold;
        if (xpReady) return ChallengeBossType.XP;
        return ChallengeBossType.Weapon;
    }

    GameObject GetPrefabForType(ChallengeBossType bossType)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold:
                return goldChallengeBossPrefab;

            case ChallengeBossType.XP:
                return xpChallengeBossPrefab;

            case ChallengeBossType.Weapon:
                return weaponChallengeBossPrefab;
        }

        return null;
    }

    Vector3 GetSafeSpawnPosition()
    {
        Vector2 direction = Random.insideUnitCircle;

        if (direction.sqrMagnitude < 0.0001f)
            direction = Vector2.right;

        direction.Normalize();

        Vector3 position = player.position + (Vector3)(direction * spawnDistance);
        position.z = 0f;

        if (float.IsNaN(position.x) || float.IsNaN(position.y) ||
            float.IsInfinity(position.x) || float.IsInfinity(position.y))
        {
            position = player.position + Vector3.right * spawnDistance;
            position.z = 0f;
        }

        return position;
    }

    void ConfigureChallengeBoss(GameObject boss, ChallengeBossType bossType, int challengeNumber)
    {
        ApplyDifficultyScaling(boss, challengeNumber);
        ApplyChallengeVisual(boss, bossType, challengeNumber);
        SetupReward(boss, bossType, challengeNumber);
    }

    void ApplyDifficultyScaling(GameObject boss, int challengeNumber)
    {
        int levelIndex = Mathf.Max(0, challengeNumber - 1);

        float healthMultiplier = 1f + levelIndex * healthIncreasePerChallenge;
        float damageMultiplier = 1f + levelIndex * damageIncreasePerChallenge;
        float speedMultiplier = 1f + levelIndex * speedIncreasePerChallenge;

        EnemyHealth health = boss.GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.maxHealth = Mathf.RoundToInt(health.maxHealth * healthMultiplier);
            health.currentHealth = health.maxHealth;
            health.xpAmount = Mathf.RoundToInt(health.xpAmount * (1f + levelIndex * 0.25f));
        }

        EnemyDamage damage = boss.GetComponent<EnemyDamage>();
        if (damage != null)
            damage.damage = Mathf.RoundToInt(damage.damage * damageMultiplier);

        EnemyFollow follow = boss.GetComponent<EnemyFollow>();
        if (follow != null)
            follow.moveSpeed *= speedMultiplier;

        boss.transform.localScale *= 1.2f + levelIndex * 0.06f;
    }

    void ApplyChallengeVisual(GameObject boss, ChallengeBossType bossType, int challengeNumber)
    {
        SpriteRenderer renderer = boss.GetComponent<SpriteRenderer>();
        if (renderer != null)
            renderer.color = GetChallengeColor(bossType);

        GameObject ring = VisualIndicatorFactory.CreateRing(
            boss.transform,
            bossType + " Challenge Ring",
            GetChallengeRingColor(bossType),
            2.6f + challengeNumber * 0.06f,
            -4
        );

        if (ring != null)
        {
            VisualIndicatorMotion motion = ring.AddComponent<VisualIndicatorMotion>();
            motion.pulse = true;
            motion.pulseAmount = 0.18f;
            motion.pulseSpeed = 6.5f + challengeNumber * 0.25f;
            motion.rotate = true;
            motion.rotationSpeed = 20f + challengeNumber * 4f;
        }
    }

    Color GetChallengeColor(ChallengeBossType bossType)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold:
                return new Color(1f, 0.82f, 0.25f, 1f);

            case ChallengeBossType.XP:
                return new Color(0.35f, 1f, 0.35f, 1f);

            case ChallengeBossType.Weapon:
                return new Color(0.95f, 0.25f, 1f, 1f);
        }

        return Color.white;
    }

    Color GetChallengeRingColor(ChallengeBossType bossType)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold:
                return new Color(1f, 0.75f, 0.05f, 0.45f);

            case ChallengeBossType.XP:
                return new Color(0.2f, 1f, 0.25f, 0.45f);

            case ChallengeBossType.Weapon:
                return new Color(0.95f, 0.15f, 1f, 0.50f);
        }

        return new Color(1f, 1f, 1f, 0.35f);
    }

    void SetupReward(GameObject boss, ChallengeBossType bossType, int challengeNumber)
    {
        BossReward reward = boss.GetComponent<BossReward>();
        if (reward == null)
            reward = boss.AddComponent<BossReward>();

        reward.isChallengeBossReward = true;
        reward.challengeNumber = challengeNumber;
        reward.chaosShardReward = GetChaosShardReward(challengeNumber);
        reward.goldReward = GetGoldReward(challengeNumber);
        reward.xpReward = GetXPReward(challengeNumber);
        reward.rollWeaponTierByChance = true;
        reward.weaponBossChallengeNumber = challengeNumber;

        switch (bossType)
        {
            case ChallengeBossType.Gold:
                reward.bossRewardType = BossRewardType.GoldBoss;
                break;

            case ChallengeBossType.XP:
                reward.bossRewardType = BossRewardType.XPBoss;
                break;

            case ChallengeBossType.Weapon:
                reward.bossRewardType = BossRewardType.WeaponBoss;
                break;
        }
    }

    int GetChaosShardReward(int challengeNumber)
    {
        return baseChaosShards + Mathf.FloorToInt((challengeNumber - 1) / 2f);
    }

    int GetGoldReward(int challengeNumber)
    {
        float multiplier = 1f + (challengeNumber - 1) * 0.45f;
        return Mathf.RoundToInt(baseGoldReward * multiplier);
    }

    int GetXPReward(int challengeNumber)
    {
        float multiplier = 1f + (challengeNumber - 1) * 0.50f;
        return Mathf.RoundToInt(baseXPReward * multiplier);
    }

    public void OnChallengeBossDefeated(BossReward reward)
    {
        ChallengeBossType bossType = GetTypeFromReward(reward);

        SetBossAlive(bossType, false);
        UpdateGlobalAliveFlag();

        challengeBossesDefeated++;
        ScheduleNextChallenge(bossType);

        Debug.Log("CHALLENGE BOSS DEFEATED | Type: " + bossType + " | Total Defeated: " + challengeBossesDefeated);
    }

    public void OnChallengeBossLostOrRemoved()
    {
        // Compatibility fallback. If something destroys a challenge boss without BossReward,
        // unlock all alive flags rather than permanently blocking buttons.
        goldBossAlive = false;
        xpBossAlive = false;
        weaponBossAlive = false;
        UpdateGlobalAliveFlag();
    }

    void ScheduleNextChallenge(ChallengeBossType bossType)
    {
        float cooldown = Random.Range(minCooldownAfterDefeat, maxCooldownAfterDefeat);
        SetNextReadyTime(bossType, Time.time + cooldown);
        nextChallengeTime = Mathf.Min(nextGoldChallengeTime, nextXPChallengeTime, nextWeaponChallengeTime);
    }

    bool AllChallengeTypesFinished()
    {
        return goldBossesSpawned >= maxChallengesPerType &&
               xpBossesSpawned >= maxChallengesPerType &&
               weaponBossesSpawned >= maxChallengesPerType;
    }

    int GetSpawnedCount(ChallengeBossType bossType)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold: return goldBossesSpawned;
            case ChallengeBossType.XP: return xpBossesSpawned;
            case ChallengeBossType.Weapon: return weaponBossesSpawned;
        }

        return 0;
    }

    void IncrementSpawnedCount(ChallengeBossType bossType)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold:
                goldBossesSpawned++;
                break;

            case ChallengeBossType.XP:
                xpBossesSpawned++;
                break;

            case ChallengeBossType.Weapon:
                weaponBossesSpawned++;
                break;
        }
    }

    bool IsBossAlive(ChallengeBossType bossType)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold: return goldBossAlive;
            case ChallengeBossType.XP: return xpBossAlive;
            case ChallengeBossType.Weapon: return weaponBossAlive;
        }

        return false;
    }

    void SetBossAlive(ChallengeBossType bossType, bool alive)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold:
                goldBossAlive = alive;
                break;

            case ChallengeBossType.XP:
                xpBossAlive = alive;
                break;

            case ChallengeBossType.Weapon:
                weaponBossAlive = alive;
                break;
        }
    }

    float GetNextReadyTime(ChallengeBossType bossType)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold: return nextGoldChallengeTime;
            case ChallengeBossType.XP: return nextXPChallengeTime;
            case ChallengeBossType.Weapon: return nextWeaponChallengeTime;
        }

        return 0f;
    }

    void SetNextReadyTime(ChallengeBossType bossType, float readyTime)
    {
        switch (bossType)
        {
            case ChallengeBossType.Gold:
                nextGoldChallengeTime = readyTime;
                break;

            case ChallengeBossType.XP:
                nextXPChallengeTime = readyTime;
                break;

            case ChallengeBossType.Weapon:
                nextWeaponChallengeTime = readyTime;
                break;
        }
    }

    ChallengeBossType GetTypeFromReward(BossReward reward)
    {
        if (reward == null)
            return ChallengeBossType.Gold;

        switch (reward.bossRewardType)
        {
            case BossRewardType.GoldBoss:
                return ChallengeBossType.Gold;

            case BossRewardType.XPBoss:
                return ChallengeBossType.XP;

            case BossRewardType.WeaponBoss:
                return ChallengeBossType.Weapon;
        }

        return ChallengeBossType.Gold;
    }

    void UpdateGlobalAliveFlag()
    {
        challengeBossAlive = goldBossAlive || xpBossAlive || weaponBossAlive;
    }

    void EnsureChallengeBossUIForCombat()
    {
        if (!autoRestoreChallengeBossUI)
            return;

        if (!enableChallengeBosses)
            return;

        bool shopOpen = IsSafeZoneShopOpen();

        if (runtimeChallengeBossUI == null)
        {
#if UNITY_2022_1_OR_NEWER
            ChallengeBossSummonUI[] allUIs = FindObjectsOfType<ChallengeBossSummonUI>(true);
#else
            ChallengeBossSummonUI[] allUIs = Resources.FindObjectsOfTypeAll<ChallengeBossSummonUI>();
#endif
            for (int i = 0; i < allUIs.Length; i++)
            {
                if (allUIs[i] == null) continue;
                if (!allUIs[i].gameObject.scene.IsValid()) continue;
                runtimeChallengeBossUI = allUIs[i];
                break;
            }
        }

        if (runtimeChallengeBossUI == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("Canvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
                canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            }

            GameObject uiObj = new GameObject("ChallengeBossSummonUI");
            uiObj.transform.SetParent(canvas.transform, false);
            runtimeChallengeBossUI = uiObj.AddComponent<ChallengeBossSummonUI>();
        }

        runtimeChallengeBossUI.director = this;

        // Important: previous fixes may have disabled the GameObject OR the component.
        // A disabled UI cannot reliably restore itself, so the director owns recovery.
        if (!runtimeChallengeBossUI.gameObject.activeSelf)
            runtimeChallengeBossUI.gameObject.SetActive(true);

        if (!runtimeChallengeBossUI.enabled)
            runtimeChallengeBossUI.enabled = true;

        if (shopOpen)
            runtimeChallengeBossUI.SetShopSuppressed(true);
        else
            runtimeChallengeBossUI.ForceShowDuringRun(this);
    }

    bool IsSafeZoneShopOpen()
    {
        GameObject generatedShop = GameObject.Find("GeneratedSafeZoneShopUI");
        if (generatedShop != null && generatedShop.activeInHierarchy)
            return true;

        WaveDirector waveDirector = FindObjectOfType<WaveDirector>();
        if (waveDirector != null && waveDirector.shopPhaseActive)
            return true;

        return false;
    }

    string FormatTime(float secondsFloat)
    {
        int seconds = Mathf.CeilToInt(secondsFloat);
        int min = seconds / 60;
        int sec = seconds % 60;
        return min.ToString("00") + ":" + sec.ToString("00");
    }
}
