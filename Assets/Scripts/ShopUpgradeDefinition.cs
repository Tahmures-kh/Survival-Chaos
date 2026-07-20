using UnityEngine;

[System.Serializable]
public class ShopUpgradeDefinition
{
    [Header("Identity")]
    public string upgradeName;

    [TextArea(2, 4)]
    public string description;

    [Header("Gameplay")]
    public ShopUpgradeType upgradeType;
    public ShopUpgradeValueMode valueMode = ShopUpgradeValueMode.Percent;

    [Tooltip("Base value before rarity multiplier. Percent values use decimals: 0.10 = 10%")]
    public float baseValue = 0.10f;

    [Tooltip("Only used by PrimaryAttribute upgrades. Example: +20 Primary, -10 Secondary Attributes.")]
    public float secondaryPenalty = 0f;

    [Tooltip("Disable for fixed tier upgrades like +20 Primary / -10 Secondary.")]
    public bool useTierMultiplier = true;

    [Header("Roll Rules")]
    public ShopManager.GoldUpgradeTier minimumTier = ShopManager.GoldUpgradeTier.Common;
    public ShopManager.GoldUpgradeTier maximumTier = ShopManager.GoldUpgradeTier.Legendary;
    public int weight = 10;

    [Header("Flavor")]
    public string cultHint;
    public string orderHint;

    public bool IsEligibleForTier(ShopManager.GoldUpgradeTier tier)
    {
        return tier >= minimumTier && tier <= maximumTier && weight > 0;
    }

    public float GetFinalValue(float tierMultiplier)
    {
        return baseValue * (useTierMultiplier ? tierMultiplier : 1f);
    }

    public float GetFinalSecondaryPenalty(float tierMultiplier)
    {
        return secondaryPenalty * (useTierMultiplier ? tierMultiplier : 1f);
    }

    public string GetValueText(float tierMultiplier)
    {
        float finalValue = GetFinalValue(tierMultiplier);

        if (valueMode == ShopUpgradeValueMode.Percent)
            return "+" + Mathf.RoundToInt(finalValue * 100f) + "%";

        return "+" + Mathf.RoundToInt(finalValue).ToString();
    }
}
