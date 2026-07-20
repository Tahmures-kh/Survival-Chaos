using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance;

    [Header("Run Settings")]
    public float runDuration = 90f;

    [Header("Run Currency")]
    public int runCoins = 0;
    public int chaosShards = 0;

    [Header("End Rewards")]
    public int victoryCoins = 100;
    public int victoryFragments = 5;
    public int defeatCoins = 25;
    public int defeatFragments = 0;

    [Header("Final Boss")]
    public GameObject finalBossPrefab;
    public Transform finalBossSpawnPoint;

    [Header("UI")]
    public EndScreenUI endScreenUI;

    [Header("Runtime")]
    public RunState currentState = RunState.NotStarted;
    public float runTimer = 0f;

    private GameObject spawnedFinalBoss;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        StartRun();
    }

    void Update()
    {
        if (currentState != RunState.Running)
            return;

        runTimer += Time.deltaTime;

        if (runTimer >= runDuration)
            SpawnFinalBoss();
    }

    public void StartRun()
    {
        runTimer = 0f;
        runCoins = 0;
        chaosShards = 0;
        currentState = RunState.Running;
        Debug.Log("Run started.");
    }

    public void EnterShopPhase()
    {
        if (currentState != RunState.Running)
            return;

        currentState = RunState.Shopping;
        Debug.Log("Run entered shop phase.");
    }

    public void ExitShopPhase()
    {
        if (currentState != RunState.Shopping)
            return;

        currentState = RunState.Running;
        Debug.Log("Run returned to combat phase.");
    }

    public bool IsCombatRunning()
    {
        return currentState == RunState.Running;
    }

    public void AddRunCoins(int amount)
    {
        if (amount <= 0) return;

        runCoins += amount;
        Debug.Log("Run Coins: " + runCoins);
    }

    public bool SpendRunCoins(int amount)
    {
        if (amount <= 0) return true;

        if (runCoins < amount)
        {
            Debug.Log("Not enough gold. Need: " + amount + " | Have: " + runCoins);
            return false;
        }

        runCoins -= amount;
        Debug.Log("Spent Gold: " + amount + " | Remaining Gold: " + runCoins);
        return true;
    }

    public void AddChaosShards(int amount)
    {
        if (amount <= 0) return;

        chaosShards += amount;
        Debug.Log("Chaos Shards: " + chaosShards);
    }

    public bool SpendChaosShards(int amount)
    {
        if (amount <= 0) return true;

        if (chaosShards < amount)
        {
            Debug.Log("Not enough Chaos Shards. Need: " + amount + " | Have: " + chaosShards);
            return false;
        }

        chaosShards -= amount;
        Debug.Log("Spent Chaos Shards: " + amount + " | Remaining Shards: " + chaosShards);
        return true;
    }

    void SpawnFinalBoss()
    {
        if (currentState == RunState.FinalBossActive)
            return;

        currentState = RunState.FinalBossActive;

        if (finalBossPrefab == null)
        {
            Debug.LogWarning("Final boss prefab is missing.");
            return;
        }

        Vector3 spawnPosition = finalBossSpawnPoint != null
            ? finalBossSpawnPoint.position
            : Vector3.zero;

        spawnedFinalBoss = Instantiate(finalBossPrefab, spawnPosition, Quaternion.identity);

        Debug.Log("Final boss spawned.");
    }

    public void Victory()
    {
        if (currentState == RunState.Victory) return;

        currentState = RunState.Victory;

        int totalCoins = runCoins + victoryCoins;

        GiveRewards(totalCoins, victoryFragments);

        if (endScreenUI != null)
            endScreenUI.ShowVictory(totalCoins, victoryFragments);

        Debug.Log("Victory!");
    }

    public void Defeat()
    {
        if (currentState == RunState.Defeat) return;

        currentState = RunState.Defeat;

        int totalCoins = runCoins + defeatCoins;

        GiveRewards(totalCoins, defeatFragments);

        if (endScreenUI != null)
            endScreenUI.ShowDefeat(totalCoins, defeatFragments);

        Debug.Log("Defeat.");
    }

    void GiveRewards(int coins, int fragments)
    {
        if (PlayerProfile.Instance == null)
        {
            Debug.LogWarning("PlayerProfile not found. Rewards not saved.");
            return;
        }

        PlayerProfile.Instance.AddRewards(coins, fragments);
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(runTimer / 60f);
        int seconds = Mathf.FloorToInt(runTimer % 60f);

        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
