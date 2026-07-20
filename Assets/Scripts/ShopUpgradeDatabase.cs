using UnityEngine;
using System.Collections.Generic;

public class ShopUpgradeDatabase : MonoBehaviour
{
    [Header("Shop Upgrade Pool")]
    public bool forceCleanDefaultDatabase = true;
    public List<ShopUpgradeDefinition> upgrades = new List<ShopUpgradeDefinition>();

    void Awake()
    {
        if (upgrades == null)
            upgrades = new List<ShopUpgradeDefinition>();

        if (forceCleanDefaultDatabase || upgrades.Count == 0)
            BuildDefaultDatabase();
    }

    public ShopUpgradeDefinition GetRandomUpgradeForTier(ShopManager.GoldUpgradeTier tier, List<ShopUpgradeType> blockedTypes)
    {
        List<ShopUpgradeDefinition> eligible = new List<ShopUpgradeDefinition>();
        int totalWeight = 0;

        foreach (ShopUpgradeDefinition upgrade in upgrades)
        {
            if (upgrade == null) continue;
            if (!upgrade.IsEligibleForTier(tier)) continue;
            if (blockedTypes != null && blockedTypes.Contains(upgrade.upgradeType)) continue;

            eligible.Add(upgrade);
            totalWeight += Mathf.Max(1, upgrade.weight);
        }

        if (eligible.Count == 0)
        {
            foreach (ShopUpgradeDefinition upgrade in upgrades)
            {
                if (upgrade == null) continue;
                if (!upgrade.IsEligibleForTier(tier)) continue;

                eligible.Add(upgrade);
                totalWeight += Mathf.Max(1, upgrade.weight);
            }
        }

        if (eligible.Count == 0)
            return null;

        int roll = Random.Range(0, totalWeight);
        int cursor = 0;

        foreach (ShopUpgradeDefinition upgrade in eligible)
        {
            cursor += Mathf.Max(1, upgrade.weight);
            if (roll < cursor)
                return upgrade;
        }

        return eligible[Random.Range(0, eligible.Count)];
    }

    void Add(string name, string desc, ShopUpgradeType type, ShopUpgradeValueMode mode, float baseValue, int weight,
        ShopManager.GoldUpgradeTier minTier = ShopManager.GoldUpgradeTier.Common,
        ShopManager.GoldUpgradeTier maxTier = ShopManager.GoldUpgradeTier.Legendary,
        float secondaryPenalty = 0f,
        bool useTierMultiplier = true)
    {
        ShopUpgradeDefinition upgrade = new ShopUpgradeDefinition();
        upgrade.upgradeName = name;
        upgrade.description = desc;
        upgrade.upgradeType = type;
        upgrade.valueMode = mode;
        upgrade.baseValue = baseValue;
        upgrade.secondaryPenalty = secondaryPenalty;
        upgrade.useTierMultiplier = useTierMultiplier;
        upgrade.weight = weight;
        upgrade.minimumTier = minTier;
        upgrade.maximumTier = maxTier;
        upgrades.Add(upgrade);
    }

    public void BuildDefaultDatabase()
    {
        upgrades.Clear();

        // ATTRIBUTE SPECIALIZATION - one definition per tier, based on hero primary/secondary attributes.
        Add("Focused Training", "+20 Primary Attribute, -10 Secondary Attributes.", ShopUpgradeType.PrimaryAttribute, ShopUpgradeValueMode.Flat, 20f, 14, ShopManager.GoldUpgradeTier.Common, ShopManager.GoldUpgradeTier.Common, 10f, false);
        Add("Advanced Training", "+30 Primary Attribute, -10 Secondary Attributes.", ShopUpgradeType.PrimaryAttribute, ShopUpgradeValueMode.Flat, 30f, 12, ShopManager.GoldUpgradeTier.Uncommon, ShopManager.GoldUpgradeTier.Uncommon, 10f, false);
        Add("Elite Training", "+40 Primary Attribute, -10 Secondary Attributes.", ShopUpgradeType.PrimaryAttribute, ShopUpgradeValueMode.Flat, 40f, 10, ShopManager.GoldUpgradeTier.Rare, ShopManager.GoldUpgradeTier.Rare, 10f, false);
        Add("Perfect Balance", "+60 All Attributes.", ShopUpgradeType.AllAttributes, ShopUpgradeValueMode.Flat, 60f, 7, ShopManager.GoldUpgradeTier.Epic, ShopManager.GoldUpgradeTier.Epic, 0f, false);
        Add("Divine Ascension", "+150 All Attributes.", ShopUpgradeType.AllAttributes, ShopUpgradeValueMode.Flat, 150f, 3, ShopManager.GoldUpgradeTier.Legendary, ShopManager.GoldUpgradeTier.Legendary, 0f, false);

        // OFFENSE - hero stats only. No weapon/cult/order/element damage amps.
        Add("Sharpened Instinct", "Gain flat hero bonus damage.", ShopUpgradeType.Damage, ShopUpgradeValueMode.Flat, 8f, 12);
        Add("Battle Rhythm", "Weapons attack faster through hero attack speed.", ShopUpgradeType.AttackSpeed, ShopUpgradeValueMode.Percent, 0.06f, 11);
        Add("Predator's Eye", "Increase critical strike chance.", ShopUpgradeType.CritChance, ShopUpgradeValueMode.Percent, 0.04f, 9, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Execution Theory", "Critical strikes deal more damage.", ShopUpgradeType.CritDamage, ShopUpgradeValueMode.Percent, 0.18f, 9, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Arcane Pressure", "Increase Spell Amp after spell weapon damage is calculated.", ShopUpgradeType.SpellAmp, ShopUpgradeValueMode.Percent, 0.08f, 8, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Sundering Edge", "Reduce enemy armor effect for physical damage systems.", ShopUpgradeType.ArmorReduction, ShopUpgradeValueMode.Flat, 2f, 7, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Longbow Stance", "Increase ranged/projectile attack range only.", ShopUpgradeType.AttackRange, ShopUpgradeValueMode.Percent, 0.10f, 7, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Distant Invocation", "Increase spell cast range only.", ShopUpgradeType.CastRange, ShopUpgradeValueMode.Percent, 0.10f, 7, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Expanded Blast", "Increase AOE radius.", ShopUpgradeType.AOERadius, ShopUpgradeValueMode.Percent, 0.10f, 8, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Wide Cleave", "Increase melee cleave radius only.", ShopUpgradeType.CleaveRadius, ShopUpgradeValueMode.Percent, 0.10f, 8, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Accelerated Casting", "Reduce weapon cooldowns.", ShopUpgradeType.CooldownReduction, ShopUpgradeValueMode.Percent, 0.05f, 9, ShopManager.GoldUpgradeTier.Uncommon);

        // DEFENSE
        Add("Iron Skin", "Gain flat armor.", ShopUpgradeType.Armor, ShopUpgradeValueMode.Flat, 5f, 12);
        Add("Titan Blood", "Gain maximum health.", ShopUpgradeType.MaxHealth, ShopUpgradeValueMode.Flat, 35f, 12);
        Add("Warding Charm", "Gain magic resistance.", ShopUpgradeType.MagicResist, ShopUpgradeValueMode.Flat, 4f, 8, ShopManager.GoldUpgradeTier.Uncommon);
        Add("Second Breath", "Gain passive HP regeneration.", ShopUpgradeType.HPRegen, ShopUpgradeValueMode.Flat, 1f, 7, ShopManager.GoldUpgradeTier.Rare);
        Add("Ghost Step", "Gain evasion chance.", ShopUpgradeType.Evasion, ShopUpgradeValueMode.Percent, 0.04f, 7, ShopManager.GoldUpgradeTier.Rare);
        Add("Blood Sip", "Gain lifesteal.", ShopUpgradeType.Lifesteal, ShopUpgradeValueMode.Percent, 0.02f, 6, ShopManager.GoldUpgradeTier.Rare);
        Add("Soul Sip", "Gain spell lifesteal.", ShopUpgradeType.SpellLifesteal, ShopUpgradeValueMode.Percent, 0.02f, 6, ShopManager.GoldUpgradeTier.Rare);

        // UTILITY / ECONOMY - XP Gain stays because bad timing is a player decision.
        Add("Wind Step", "Move faster.", ShopUpgradeType.MoveSpeed, ShopUpgradeValueMode.Flat, 0.25f, 10);
        Add("Greedy Hands", "Gain more gold from drops.", ShopUpgradeType.GoldGain, ShopUpgradeValueMode.Percent, 0.10f, 9);
        Add("Scholar's Hunger", "Gain more experience.", ShopUpgradeType.XPGain, ShopUpgradeValueMode.Percent, 0.10f, 9);
        Add("Magnet Charm", "Increase pickup range.", ShopUpgradeType.PickupRange, ShopUpgradeValueMode.Flat, 0.75f, 8);
        Add("Lucky Coin", "Improves future shop rarity rolls.", ShopUpgradeType.Luck, ShopUpgradeValueMode.Percent, 0.08f, 8);
        Add("Fate Contract", "Large luck increase for rare shop builds.", ShopUpgradeType.Luck, ShopUpgradeValueMode.Percent, 0.14f, 4, ShopManager.GoldUpgradeTier.Epic);
    }
}
