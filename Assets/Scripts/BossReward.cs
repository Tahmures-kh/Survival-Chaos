using UnityEngine;

public class BossReward : MonoBehaviour
{
    [Header("Boss Type")]
    public BossRewardType bossRewardType = BossRewardType.GenericBoss;

    [Header("Challenge Boss")]
    public bool isChallengeBossReward = false;
    public int challengeNumber = 1;

    [Header("Chaos Shards")]
    public int chaosShardReward = 1;

    [Header("Gold Boss")]
    public int goldReward = 50;

    [Header("XP Boss")]
    public int xpReward = 100;
    public GameObject xpPrefab;

    [Header("Weapon Boss")]
    public WeaponTier weaponDropTier = WeaponTier.Common;
    public bool rollWeaponTierByChance = true;
    public int weaponBossChallengeNumber = 1;

    [Header("Database")]
    public WeaponDatabase weaponDatabase;

    private bool rewardGiven = false;

    public void GiveReward()
    {
        if (rewardGiven) return;
        rewardGiven = true;

        if (RunManager.Instance != null)
            RunManager.Instance.AddChaosShards(chaosShardReward);

        switch (bossRewardType)
        {
            case BossRewardType.GoldBoss:
                GiveGoldReward();
                break;

            case BossRewardType.XPBoss:
                GiveXPReward();
                break;

            case BossRewardType.WeaponBoss:
                GiveWeaponReward();
                break;

            case BossRewardType.GenericBoss:
                break;
        }

        if (isChallengeBossReward && ChallengeBossDirector.Instance != null)
            ChallengeBossDirector.Instance.OnChallengeBossDefeated(this);
    }

    void GiveGoldReward()
    {
        if (RunManager.Instance != null)
            RunManager.Instance.AddRunCoins(goldReward);
    }

    void GiveXPReward()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            PlayerXP playerXP = player.GetComponent<PlayerXP>();

            if (playerXP != null)
            {
                playerXP.AddXP(xpReward);
                return;
            }
        }

        if (xpPrefab != null)
        {
            GameObject xp = Instantiate(xpPrefab, transform.position, Quaternion.identity);
            XPCollectible collectible = xp.GetComponent<XPCollectible>();

            if (collectible != null)
                collectible.xpAmount = xpReward;
        }
    }

    void GiveWeaponReward()
    {
        WeaponInventory inventory = FindObjectOfType<WeaponInventory>();

        if (weaponDatabase == null && inventory != null)
            weaponDatabase = inventory.weaponDatabase;

        if (weaponDatabase == null)
            weaponDatabase = Resources.Load<WeaponDatabase>("WeaponDatabase");

        if (inventory == null)
        {
            Debug.LogWarning("WeaponInventory not found. Weapon Boss could not drop weapon.");
            return;
        }

        if (inventory.IsInventoryFull())
        {
            Debug.Log("Inventory full. Weapon Boss reward could not be added yet.");
            return;
        }

        WeaponTier tier = rollWeaponTierByChance ? RollWeaponBossTier() : weaponDropTier;
        WeaponData weapon = GetRandomWeaponForBoss(tier, inventory);

        if (weapon == null)
        {
            Debug.LogWarning("No weapon found for Weapon Boss tier: " + tier);
            return;
        }

        inventory.AddWeapon(weapon);
        Debug.Log("Weapon Boss dropped: " + weapon.weaponName + " (" + tier + ")");
    }

    WeaponData GetRandomWeaponForBoss(WeaponTier tier, WeaponInventory inventory)
    {
        if (weaponDatabase != null)
        {
            WeaponData databaseWeapon = weaponDatabase.GetRandomWeaponByTier(tier);
            if (databaseWeapon != null)
                return databaseWeapon;
        }

        if (inventory != null)
            return inventory.GetRandomWeaponByTier(tier);

        return null;
    }

    WeaponTier RollWeaponBossTier()
    {
        int n = Mathf.Clamp(weaponBossChallengeNumber, 1, 7);
        int roll = Random.Range(1, 101);

        switch (n)
        {
            case 1:
                return WeaponTier.Common;

            case 2:
                return roll <= 70 ? WeaponTier.Common : WeaponTier.Uncommon;

            case 3:
                return WeaponTier.Uncommon;

            case 4:
                return roll <= 70 ? WeaponTier.Uncommon : WeaponTier.Rare;

            case 5:
                return WeaponTier.Rare;

            case 6:
                return roll <= 60 ? WeaponTier.Rare : WeaponTier.Epic;

            default:
                return roll <= 30 ? WeaponTier.Rare : WeaponTier.Epic;
        }
    }
}
