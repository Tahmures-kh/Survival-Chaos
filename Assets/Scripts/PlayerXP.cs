using UnityEngine;

public class PlayerXP : MonoBehaviour
{
    public int currentXP = 0;
    public int xpToNextLevel = 30;
    public int level = 1;

    [Header("Shard Reward")]
    public int shardsPerLevelUp = 1;

    [Header("Level Up Cards")]
    public bool showLevelUpCards = true;
    public LevelUpCardMenu levelUpCardMenu;

    [Header("Level Up Menu - Deprecated")]
    public LevelUpMenu levelUpMenu;

    private PlayerAttributes playerAttributes;

    void Start()
    {
        playerAttributes = GetComponent<PlayerAttributes>();

        if (levelUpCardMenu == null)
            levelUpCardMenu = FindObjectOfType<LevelUpCardMenu>();

        if (levelUpCardMenu == null)
            levelUpCardMenu = gameObject.AddComponent<LevelUpCardMenu>();
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        Debug.Log("XP: " + currentXP + " / " + xpToNextLevel);

        while (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;

        currentXP -= xpToNextLevel;

        // Mild exponential curve (~x1.10 + 10 per level).
        // Linear +20 gave ~41 levels per 20-min run (a card pick every ~20s);
        // this gives ~30 with a steadier early/late cadence.
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * 1.10f) + 10;

        if (playerAttributes != null)
        {
            playerAttributes.LevelUpAttributes();
        }

        if (RunManager.Instance != null)
        {
            RunManager.Instance.AddChaosShards(shardsPerLevelUp);
            Debug.Log("Level-up shards: +" + shardsPerLevelUp);
        }

        Debug.Log("LEVEL UP! Level: " + level + ". Opening growth cards.");

        if (showLevelUpCards)
        {
            if (levelUpCardMenu == null)
                levelUpCardMenu = FindObjectOfType<LevelUpCardMenu>();

            if (levelUpCardMenu == null)
                levelUpCardMenu = gameObject.AddComponent<LevelUpCardMenu>();

            if (levelUpCardMenu != null)
                levelUpCardMenu.ShowCards();
        }
    }
}
