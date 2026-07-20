using UnityEngine;
using System.Globalization;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    public enum GoldUpgradeTier
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    [System.Serializable]
    public class GoldShopOffer
    {
        public ShopUpgradeDefinition definition;
        public GoldUpgradeTier tier;
        public int cost;
    }

    [Header("References")]
    public WeaponInventory weaponInventory;
    public PlayerHealth playerHealth;
    public PlayerXP playerXP;
    public PlayerMovement playerMovement;
    public PlayerAttributes playerAttributes;
    public PlayerShopStats playerShopStats;
    public ShopUpgradeDatabase upgradeDatabase;
    public WeaponDatabase weaponDatabase;

    [Header("Weapon Costs - Chaos Shards")]
    public int commonWeaponBaseCost = 2;
    public int uncommonWeaponBaseCost = 5;
    public int rareWeaponBaseCost = 10;
    public int epicWeaponBaseCost = 18;

    [Header("Weapon Cost Scaling")]
    public float weaponCostIncreasePerPurchase = 0.25f;

    [Header("Weapon Purchase Counts")]
    public int commonWeaponPurchaseCount;
    public int uncommonWeaponPurchaseCount;
    public int rareWeaponPurchaseCount;
    public int epicWeaponPurchaseCount;

    [Header("Gold Upgrade Costs")]
    public int commonGoldCost = 90;
    public int uncommonGoldCost = 160;
    public int rareGoldCost = 300;
    public int epicGoldCost = 520;
    public int legendaryGoldCost = 1250;

    [Header("Gold Shop Reroll")]
    public int goldShopRerollCost = 60;

    [Header("Gold Upgrade Power Multipliers")]
    public float commonValueMultiplier = 1.00f;
    public float uncommonValueMultiplier = 1.45f;
    public float rareValueMultiplier = 2.10f;
    public float epicValueMultiplier = 3.10f;
    public float legendaryValueMultiplier = 5.00f;

    [Header("Runtime")]
    public float luckBonus = 0f;
    public GoldShopOffer[] goldOffers = new GoldShopOffer[4];

    [Header("Currency UI")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI chaosShardText;

    [Header("Weapon Cost UI")]
    public TextMeshProUGUI commonWeaponCostText;
    public TextMeshProUGUI uncommonWeaponCostText;
    public TextMeshProUGUI rareWeaponCostText;
    public TextMeshProUGUI epicWeaponCostText;

    [Header("Gold Offer Label UI")]
    public TextMeshProUGUI offer1LabelText;
    public TextMeshProUGUI offer2LabelText;
    public TextMeshProUGUI offer3LabelText;
    public TextMeshProUGUI offer4LabelText;

    [Header("Gold Offer Cost UI")]
    public TextMeshProUGUI offer1CostText;
    public TextMeshProUGUI offer2CostText;
    public TextMeshProUGUI offer3CostText;
    public TextMeshProUGUI offer4CostText;

    void Awake()
    {
        RefreshReferences();
    }

    void OnEnable()
    {
        RefreshReferences();
        GenerateGoldOffers();
        RefreshUI();
    }

    void Update()
    {
        RefreshUI();
    }

    void RefreshReferences()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            if (weaponInventory == null) weaponInventory = player.GetComponent<WeaponInventory>();
            if (playerHealth == null) playerHealth = player.GetComponent<PlayerHealth>();
            if (playerXP == null) playerXP = player.GetComponent<PlayerXP>();
            if (playerMovement == null) playerMovement = player.GetComponent<PlayerMovement>();
            if (playerAttributes == null) playerAttributes = player.GetComponent<PlayerAttributes>();
            if (playerShopStats == null) playerShopStats = player.GetComponent<PlayerShopStats>();

            if (playerShopStats == null)
                playerShopStats = player.AddComponent<PlayerShopStats>();
        }

        if (weaponInventory == null) weaponInventory = FindObjectOfType<WeaponInventory>();
        if (playerHealth == null) playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerXP == null) playerXP = FindObjectOfType<PlayerXP>();
        if (playerMovement == null) playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerAttributes == null) playerAttributes = FindObjectOfType<PlayerAttributes>();
        if (playerShopStats == null) playerShopStats = FindObjectOfType<PlayerShopStats>();
        if (upgradeDatabase == null) upgradeDatabase = FindObjectOfType<ShopUpgradeDatabase>();

        if (weaponDatabase == null && weaponInventory != null)
            weaponDatabase = weaponInventory.weaponDatabase;

        if (weaponDatabase == null)
            weaponDatabase = Resources.Load<WeaponDatabase>("WeaponDatabase");

        if (weaponInventory != null && weaponInventory.weaponDatabase == null && weaponDatabase != null)
            weaponInventory.weaponDatabase = weaponDatabase;

        if (upgradeDatabase == null)
            upgradeDatabase = gameObject.AddComponent<ShopUpgradeDatabase>();
    }

    public void AddChaosShards(int amount)
    {
        if (RunManager.Instance == null) return;
        RunManager.Instance.AddChaosShards(amount);
    }

    public void AddGold(int amount)
    {
        if (RunManager.Instance == null) return;
        RunManager.Instance.AddRunCoins(amount);
    }

    public void GenerateGoldOffers()
    {
        RefreshReferences();

        List<ShopUpgradeType> usedTypes = new List<ShopUpgradeType>();

        for (int i = 0; i < goldOffers.Length; i++)
        {
            GoldUpgradeTier tier = RollTier();
            ShopUpgradeDefinition definition = upgradeDatabase.GetRandomUpgradeForTier(tier, usedTypes);

            goldOffers[i] = new GoldShopOffer();
            goldOffers[i].definition = definition;
            goldOffers[i].tier = tier;
            goldOffers[i].cost = GetGoldUpgradeCost(tier);

            if (definition != null)
                usedTypes.Add(definition.upgradeType);
        }
    }

    GoldUpgradeTier RollTier()
    {
        int level = playerXP != null ? playerXP.level : 1;
        float luck = luckBonus;

        if (playerShopStats != null)
            luck += playerShopStats.luckPercent;

        float legendaryChance = 0.2f + level * 0.08f + luck * 12f;
        float epicChance = 2f + level * 0.35f + luck * 20f;
        float rareChance = 8f + level * 0.8f + luck * 35f;
        float uncommonChance = 20f + level * 1.2f + luck * 45f;

        legendaryChance = Mathf.Clamp(legendaryChance, 0f, 6f);
        epicChance = Mathf.Clamp(epicChance, 0f, 16f);
        rareChance = Mathf.Clamp(rareChance, 0f, 30f);
        uncommonChance = Mathf.Clamp(uncommonChance, 0f, 50f);

        float roll = Random.Range(0f, 100f);

        if (roll < legendaryChance) return GoldUpgradeTier.Legendary;
        roll -= legendaryChance;

        if (roll < epicChance) return GoldUpgradeTier.Epic;
        roll -= epicChance;

        if (roll < rareChance) return GoldUpgradeTier.Rare;
        roll -= rareChance;

        if (roll < uncommonChance) return GoldUpgradeTier.Uncommon;

        return GoldUpgradeTier.Common;
    }

    public void BuyCommonWeapon() => BuyWeaponByTier(WeaponTier.Common);
    public void BuyUncommonWeapon() => BuyWeaponByTier(WeaponTier.Uncommon);
    public void BuyRareWeapon() => BuyWeaponByTier(WeaponTier.Rare);
    public void BuyEpicWeapon() => BuyWeaponByTier(WeaponTier.Epic);

    public bool BuyWeaponByTier(WeaponTier tier)
    {
        RefreshReferences();

        if (RunManager.Instance == null || weaponInventory == null)
            return false;

        if (weaponInventory.IsInventoryFull())
        {
            Debug.Log("Inventory is full.");
            return false;
        }

        int cost = GetWeaponCost(tier);

        if (!RunManager.Instance.SpendChaosShards(cost))
        {
            Debug.Log("Not enough shards. Need: " + cost);
            return false;
        }

        WeaponData weapon = GetRandomWeaponForShop(tier);

        if (weapon == null)
        {
            RunManager.Instance.AddChaosShards(cost);
            Debug.LogWarning("No weapon found for tier: " + tier);
            return false;
        }

        bool added = weaponInventory.AddWeapon(weapon);

        if (!added)
        {
            RunManager.Instance.AddChaosShards(cost);
            return false;
        }

        IncreaseWeaponPurchaseCount(tier);
        RefreshUI();

        Debug.Log("Bought random " + tier + " weapon: " + weapon.weaponName);
        return true;
    }


    WeaponData GetRandomWeaponForShop(WeaponTier tier)
    {
        RefreshReferences();

        if (weaponDatabase != null)
        {
            WeaponData databaseWeapon = weaponDatabase.GetRandomWeaponByTier(tier);
            if (databaseWeapon != null)
                return databaseWeapon;
        }

        if (weaponInventory != null)
            return weaponInventory.GetRandomWeaponByTier(tier);

        return null;
    }

    void IncreaseWeaponPurchaseCount(WeaponTier tier)
    {
        switch (tier)
        {
            case WeaponTier.Common: commonWeaponPurchaseCount++; break;
            case WeaponTier.Uncommon: uncommonWeaponPurchaseCount++; break;
            case WeaponTier.Rare: rareWeaponPurchaseCount++; break;
            case WeaponTier.Epic: epicWeaponPurchaseCount++; break;
        }
    }

    public int GetWeaponCost(WeaponTier tier)
    {
        int baseCost = GetWeaponBaseCost(tier);
        int count = GetWeaponPurchaseCount(tier);
        float multiplier = 1f + count * weaponCostIncreasePerPurchase;
        return Mathf.Max(1, Mathf.CeilToInt(baseCost * multiplier));
    }

    int GetWeaponBaseCost(WeaponTier tier)
    {
        switch (tier)
        {
            case WeaponTier.Common: return commonWeaponBaseCost;
            case WeaponTier.Uncommon: return uncommonWeaponBaseCost;
            case WeaponTier.Rare: return rareWeaponBaseCost;
            case WeaponTier.Epic: return epicWeaponBaseCost;
            default: return epicWeaponBaseCost;
        }
    }

    int GetWeaponPurchaseCount(WeaponTier tier)
    {
        switch (tier)
        {
            case WeaponTier.Common: return commonWeaponPurchaseCount;
            case WeaponTier.Uncommon: return uncommonWeaponPurchaseCount;
            case WeaponTier.Rare: return rareWeaponPurchaseCount;
            case WeaponTier.Epic: return epicWeaponPurchaseCount;
            default: return 0;
        }
    }

    public bool RerollGoldShopOffers()
    {
        RefreshReferences();

        if (RunManager.Instance == null) return false;

        if (!RunManager.Instance.SpendRunCoins(goldShopRerollCost))
        {
            Debug.Log("Not enough gold to reroll gold shop. Need: " + goldShopRerollCost);
            return false;
        }

        GenerateGoldOffers();
        RefreshUI();
        Debug.Log("Gold shop rerolled for " + goldShopRerollCost + " gold.");
        return true;
    }

    public void BuyGoldOffer1() => BuyGoldOffer(0);
    public void BuyGoldOffer2() => BuyGoldOffer(1);
    public void BuyGoldOffer3() => BuyGoldOffer(2);
    public void BuyGoldOffer4() => BuyGoldOffer(3);

    public bool BuyGoldOffer(int index)
    {
        RefreshReferences();

        if (index < 0 || index >= goldOffers.Length) return false;
        if (goldOffers[index] == null) return false;
        if (goldOffers[index].definition == null) return false;
        if (RunManager.Instance == null) return false;

        GoldShopOffer offer = goldOffers[index];

        if (!RunManager.Instance.SpendRunCoins(offer.cost))
        {
            Debug.Log("Not enough gold. Need: " + offer.cost);
            return false;
        }

        ApplyGoldUpgrade(offer.definition, offer.tier);

        Debug.Log("Bought " + offer.tier + " " + offer.definition.upgradeName);

        RerollSingleGoldOffer(index);
        RefreshUI();
        return true;
    }

    void RerollSingleGoldOffer(int index)
    {
        List<ShopUpgradeType> usedTypes = new List<ShopUpgradeType>();

        for (int i = 0; i < goldOffers.Length; i++)
        {
            if (i == index) continue;
            if (goldOffers[i] == null || goldOffers[i].definition == null) continue;
            usedTypes.Add(goldOffers[i].definition.upgradeType);
        }

        GoldUpgradeTier tier = RollTier();
        ShopUpgradeDefinition definition = upgradeDatabase.GetRandomUpgradeForTier(tier, usedTypes);

        goldOffers[index].tier = tier;
        goldOffers[index].definition = definition;
        goldOffers[index].cost = GetGoldUpgradeCost(tier);
    }

    void ApplyGoldUpgrade(ShopUpgradeDefinition definition, GoldUpgradeTier tier)
    {
        if (definition == null) return;

        float value = definition.GetFinalValue(GetTierValueMultiplier(tier));
        float secondaryPenalty = definition.GetFinalSecondaryPenalty(GetTierValueMultiplier(tier));
        int intValue = Mathf.RoundToInt(value);

        switch (definition.upgradeType)
        {
            case ShopUpgradeType.Damage:
                if (playerAttributes != null) playerAttributes.AddBonusHeroDamage(Mathf.Max(1, intValue));
                Debug.Log("HERO DAMAGE APPLIED | +" + Mathf.Max(1, intValue));
                break;

            case ShopUpgradeType.PrimaryAttribute:
                if (playerAttributes != null)
                    playerAttributes.AddPrimaryAttributeTradeoff(value, secondaryPenalty);
                Debug.Log("ATTRIBUTE TRADEOFF APPLIED | +" + value + " Primary | -" + secondaryPenalty + " Secondaries");
                break;

            case ShopUpgradeType.AllAttributes:
                if (playerAttributes != null)
                    playerAttributes.AddAllAttributes(value);
                Debug.Log("ALL ATTRIBUTES APPLIED | +" + value + " STR/AGI/INT");
                break;

            case ShopUpgradeType.Armor:
            case ShopUpgradeType.MaxHealth:
            case ShopUpgradeType.MagicResist:
                if (playerShopStats != null)
                    playerShopStats.ApplyUpgrade(definition.upgradeType, Mathf.Max(1f, value), definition.valueMode);
                ForceRefreshPlayerDefense();
                break;

            case ShopUpgradeType.MoveSpeed:
                if (playerMovement != null) playerMovement.AddMoveSpeed(value);
                break;

            case ShopUpgradeType.AttackSpeed:
                if (playerShopStats != null) playerShopStats.ApplyUpgrade(definition.upgradeType, value, definition.valueMode);
                if (weaponInventory != null) weaponInventory.AddAttackSpeedModifier(value);
                break;

            case ShopUpgradeType.CooldownReduction:
                if (playerShopStats != null) playerShopStats.ApplyUpgrade(definition.upgradeType, value, definition.valueMode);
                if (weaponInventory != null) weaponInventory.AddCooldownReduction(value);
                break;

            case ShopUpgradeType.Luck:
                if (playerShopStats != null) playerShopStats.ApplyUpgrade(definition.upgradeType, value, definition.valueMode);
                else luckBonus += value;
                break;

            default:
                if (playerShopStats != null)
                    playerShopStats.ApplyUpgrade(definition.upgradeType, value, definition.valueMode);
                else
                    Debug.Log("Stored upgrade has no receiver yet: " + definition.upgradeType + " +" + value);
                break;
        }
    }

    void ForceRefreshPlayerDefense()
    {
        RefreshReferences();

        if (playerHealth == null)
            return;

        playerHealth.RefreshDefenseStats();
    }

    int GetGoldUpgradeCost(GoldUpgradeTier tier)
    {
        switch (tier)
        {
            case GoldUpgradeTier.Common: return commonGoldCost;
            case GoldUpgradeTier.Uncommon: return uncommonGoldCost;
            case GoldUpgradeTier.Rare: return rareGoldCost;
            case GoldUpgradeTier.Epic: return epicGoldCost;
            case GoldUpgradeTier.Legendary: return legendaryGoldCost;
            default: return commonGoldCost;
        }
    }

    float GetTierValueMultiplier(GoldUpgradeTier tier)
    {
        switch (tier)
        {
            case GoldUpgradeTier.Common: return commonValueMultiplier;
            case GoldUpgradeTier.Uncommon: return uncommonValueMultiplier;
            case GoldUpgradeTier.Rare: return rareValueMultiplier;
            case GoldUpgradeTier.Epic: return epicValueMultiplier;
            case GoldUpgradeTier.Legendary: return legendaryValueMultiplier;
            default: return commonValueMultiplier;
        }
    }

    public void RefreshUI()
    {
        if (RunManager.Instance != null)
        {
            if (goldText != null)
                goldText.text = "Gold: " + RunManager.Instance.runCoins;

            if (chaosShardText != null)
                chaosShardText.text = "Shards: " + RunManager.Instance.chaosShards;
        }

        if (commonWeaponCostText != null)
            commonWeaponCostText.text = "Common Weapon\nRandom\n" + GetWeaponCost(WeaponTier.Common) + " Shards";

        if (uncommonWeaponCostText != null)
            uncommonWeaponCostText.text = "Uncommon Weapon\nRandom\n" + GetWeaponCost(WeaponTier.Uncommon) + " Shards";

        if (rareWeaponCostText != null)
            rareWeaponCostText.text = "Rare Weapon\nRandom\n" + GetWeaponCost(WeaponTier.Rare) + " Shards";

        if (epicWeaponCostText != null)
            epicWeaponCostText.text = "Epic Weapon\nRandom\n" + GetWeaponCost(WeaponTier.Epic) + " Shards";

        RefreshOfferUI(0, offer1LabelText, offer1CostText);
        RefreshOfferUI(1, offer2LabelText, offer2CostText);
        RefreshOfferUI(2, offer3LabelText, offer3CostText);
        RefreshOfferUI(3, offer4LabelText, offer4CostText);
    }

    void RefreshOfferUI(int index, TextMeshProUGUI label, TextMeshProUGUI cost)
    {
        if (index < 0 || index >= goldOffers.Length) return;
        if (goldOffers[index] == null) return;

        GoldShopOffer offer = goldOffers[index];

        if (label != null)
        {
            SetupCardText(label);

            if (offer.definition == null)
            {
                label.text = "Empty Offer";
            }
            else
            {
                string statName = GetShortStatName(offer.definition.upgradeType);
                string previewLine = GetUpgradePreviewLine(offer.definition, offer.tier);

                ApplyGoldOfferCardColor(label, offer.tier);

                label.text =
                    "<size=15><b>" + offer.definition.upgradeName + "</b></size>" +
                    "\n" +
                    "<size=12>" + statName + "</size>" +
                    "\n" +
                    "<size=14><b>" + previewLine + "</b></size>" +
                    "\n" +
                    "<size=11><color=#FFD58A>" + offer.cost + " Gold</color></size>";
            }
        }

        // We keep all card information inside the main label for now.
        // This prevents duplicate/overlapping cost text objects.
        if (cost != null)
            cost.text = "";
    }

    void ApplyGoldOfferCardColor(TextMeshProUGUI label, GoldUpgradeTier tier)
    {
        if (label == null) return;

        Image cardImage = label.transform.parent != null ? label.transform.parent.GetComponent<Image>() : null;
        if (cardImage != null)
            cardImage.color = GetTierBackgroundColor(tier);
    }

    Color GetTierBackgroundColor(GoldUpgradeTier tier)
    {
        switch (tier)
        {
            case GoldUpgradeTier.Common:
                return new Color(0.86f, 0.86f, 0.86f, 1f);
            case GoldUpgradeTier.Uncommon:
                return new Color(0.60f, 0.92f, 0.62f, 1f);
            case GoldUpgradeTier.Rare:
                return new Color(0.55f, 0.72f, 1.00f, 1f);
            case GoldUpgradeTier.Epic:
                return new Color(0.78f, 0.56f, 1.00f, 1f);
            case GoldUpgradeTier.Legendary:
                return new Color(1.00f, 0.78f, 0.28f, 1f);
            default:
                return Color.white;
        }
    }

    void SetupCardText(TextMeshProUGUI text)
    {
        if (text == null) return;

        text.richText = true;
        text.enableAutoSizing = true;
        text.fontSizeMax = 16f;
        text.fontSizeMin = 9f;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.lineSpacing = 4f;
    }

    string GetUpgradePreviewLine(ShopUpgradeDefinition definition, GoldUpgradeTier tier)
    {
        if (definition == null) return "";

        float value = definition.GetFinalValue(GetTierValueMultiplier(tier));
        float penalty = definition.GetFinalSecondaryPenalty(GetTierValueMultiplier(tier));

        if (definition.upgradeType == ShopUpgradeType.PrimaryAttribute)
            return "+" + Mathf.RoundToInt(value) + " Primary / -" + Mathf.RoundToInt(penalty) + " Secondaries";

        if (definition.upgradeType == ShopUpgradeType.AllAttributes)
            return "+" + Mathf.RoundToInt(value) + " All Attributes";

        float before = GetCurrentStatValue(definition.upgradeType);
        float after = before + value;

        return FormatStatValue(definition.upgradeType, before) + " -> " + FormatStatValue(definition.upgradeType, after);
    }

    float GetCurrentStatValue(ShopUpgradeType type)
    {
        switch (type)
        {
            case ShopUpgradeType.Damage:
                return playerAttributes != null ? playerAttributes.bonusHeroDamageFromShop : 0f;
            case ShopUpgradeType.PrimaryAttribute:
                return playerAttributes != null ? playerAttributes.GetPrimaryAttributeValue() : 0f;
            case ShopUpgradeType.AllAttributes:
                return playerAttributes != null ? playerAttributes.strength + playerAttributes.agility + playerAttributes.intelligence : 0f;

            case ShopUpgradeType.AttackSpeed:
                return (playerAttributes != null ? playerAttributes.attackSpeedMultiplier - 1f : 0f) +
                       (weaponInventory != null ? weaponInventory.attackSpeedModifier : 0f);
            case ShopUpgradeType.CooldownReduction:
                return weaponInventory != null ? weaponInventory.cooldownReduction : 0f;
            case ShopUpgradeType.CritChance:
                return playerShopStats != null ? playerShopStats.critChancePercent : 0f;
            case ShopUpgradeType.CritDamage:
                return playerShopStats != null ? playerShopStats.critDamagePercent : 0f;
            case ShopUpgradeType.SpellAmp:
                return playerShopStats != null ? playerShopStats.spellAmpPercent : 0f;
            case ShopUpgradeType.ArmorReduction:
                return playerShopStats != null ? playerShopStats.armorReductionFlat : 0f;
            case ShopUpgradeType.AttackRange:
                return playerShopStats != null ? playerShopStats.attackRangePercent : 0f;
            case ShopUpgradeType.CastRange:
                return playerShopStats != null ? playerShopStats.castRangePercent : 0f;
            case ShopUpgradeType.AOERadius:
                return playerShopStats != null ? playerShopStats.aoeRadiusPercent : 0f;
            case ShopUpgradeType.CleaveRadius:
                return playerShopStats != null ? playerShopStats.cleaveRadiusPercent : 0f;

            case ShopUpgradeType.MaxHealth:
                return playerHealth != null ? playerHealth.maxHealth : 0f;
            case ShopUpgradeType.Armor:
                return playerHealth != null ? playerHealth.armor : 0f;
            case ShopUpgradeType.MagicResist:
                return playerHealth != null ? playerHealth.magicResist : 0f;
            case ShopUpgradeType.MoveSpeed:
                return playerMovement != null ? playerMovement.moveSpeed : 0f;
            case ShopUpgradeType.HPRegen:
                return playerShopStats != null ? playerShopStats.hpRegenFlat : 0f;
            case ShopUpgradeType.Evasion:
                return playerShopStats != null ? playerShopStats.evasionPercent : 0f;
            case ShopUpgradeType.Lifesteal:
                return playerShopStats != null ? playerShopStats.lifestealPercent : 0f;
            case ShopUpgradeType.SpellLifesteal:
                return playerShopStats != null ? playerShopStats.spellLifestealPercent : 0f;

            case ShopUpgradeType.XPGain:
                return playerShopStats != null ? playerShopStats.xpGainPercent : 0f;
            case ShopUpgradeType.GoldGain:
                return playerShopStats != null ? playerShopStats.goldGainPercent : 0f;
            case ShopUpgradeType.PickupRange:
                return playerShopStats != null ? playerShopStats.pickupRangeFlat : 0f;
            case ShopUpgradeType.Luck:
                return playerShopStats != null ? playerShopStats.luckPercent : luckBonus;

            // Legacy support. These should not be rolled by the new database.
            case ShopUpgradeType.AreaSize:
                return playerShopStats != null ? playerShopStats.areaSizePercent : 0f;
            case ShopUpgradeType.ProjectileSpeed:
                return playerShopStats != null ? playerShopStats.projectileSpeedPercent : 0f;
            case ShopUpgradeType.Regeneration:
                return playerShopStats != null ? playerShopStats.regenerationFlat : 0f;
        }

        return 0f;
    }

    string FormatStatValue(ShopUpgradeType type, float value)
    {
        if (IsPercentStat(type))
            return Mathf.RoundToInt(value * 100f) + "%";

        if (type == ShopUpgradeType.MaxHealth || type == ShopUpgradeType.Armor)
            return Mathf.RoundToInt(value).ToString();

        return value.ToString("0.0", CultureInfo.InvariantCulture);
    }

    bool IsPercentStat(ShopUpgradeType type)
    {
        switch (type)
        {
            case ShopUpgradeType.Damage:
            case ShopUpgradeType.PrimaryAttribute:
            case ShopUpgradeType.AllAttributes:
            case ShopUpgradeType.MaxHealth:
            case ShopUpgradeType.Armor:
            case ShopUpgradeType.MagicResist:
            case ShopUpgradeType.MoveSpeed:
            case ShopUpgradeType.HPRegen:
            case ShopUpgradeType.ArmorReduction:
            case ShopUpgradeType.PickupRange:
            case ShopUpgradeType.Regeneration:
                return false;
            default:
                return true;
        }
    }

    string GetTierColorHex(GoldUpgradeTier tier)
    {
        switch (tier)
        {
            case GoldUpgradeTier.Common: return "#D6D6D6";
            case GoldUpgradeTier.Uncommon: return "#65FF65";
            case GoldUpgradeTier.Rare: return "#55AAFF";
            case GoldUpgradeTier.Epic: return "#C45CFF";
            case GoldUpgradeTier.Legendary: return "#FFB23F";
            default: return "#FFFFFF";
        }
    }

    string GetShortStatName(ShopUpgradeType type)
    {
        switch (type)
        {
            case ShopUpgradeType.Damage: return "Bonus Damage";
            case ShopUpgradeType.PrimaryAttribute: return "Primary / Secondary Attributes";
            case ShopUpgradeType.AllAttributes: return "All Attributes";
            case ShopUpgradeType.AttackSpeed: return "Attack Speed";
            case ShopUpgradeType.CooldownReduction: return "Cooldown Reduction";
            case ShopUpgradeType.CritChance: return "Crit Chance";
            case ShopUpgradeType.CritDamage: return "Crit Damage";
            case ShopUpgradeType.SpellAmp: return "Spell Amp";
            case ShopUpgradeType.ArmorReduction: return "Armor Reduction";
            case ShopUpgradeType.AttackRange: return "Attack Range - Ranged Only";
            case ShopUpgradeType.CastRange: return "Cast Range - Spells Only";
            case ShopUpgradeType.AOERadius: return "AOE Radius";
            case ShopUpgradeType.CleaveRadius: return "Cleave Radius";
            case ShopUpgradeType.MaxHealth: return "Max Health";
            case ShopUpgradeType.Armor: return "Armor";
            case ShopUpgradeType.MagicResist: return "Magic Resist";
            case ShopUpgradeType.MoveSpeed: return "Move Speed";
            case ShopUpgradeType.HPRegen: return "HP Regen";
            case ShopUpgradeType.Evasion: return "Evasion";
            case ShopUpgradeType.Lifesteal: return "Lifesteal";
            case ShopUpgradeType.SpellLifesteal: return "Spell Lifesteal";
            case ShopUpgradeType.XPGain: return "XP Gain";
            case ShopUpgradeType.GoldGain: return "Gold Gain";
            case ShopUpgradeType.PickupRange: return "Pickup Range";
            case ShopUpgradeType.Luck: return "Luck";
            default: return type.ToString();
        }
    }

}