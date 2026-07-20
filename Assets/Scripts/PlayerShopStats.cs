using UnityEngine;

public class PlayerShopStats : MonoBehaviour
{
    [Header("Offense / Combat")]
    public float attackSpeedPercent;
    public float cooldownReductionPercent;
    public float critChancePercent;
    public float critDamagePercent;
    public float spellAmpPercent;
    public float armorReductionFlat;
    public float attackRangePercent;
    public float castRangePercent;
    public float aoeRadiusPercent;
    public float cleaveRadiusPercent;

    [Header("Defense")]
    public float maxHealthFlat;
    public float armorFlat;
    public float magicResistFlat;
    public float hpRegenFlat;
    public float evasionPercent;
    public float lifestealPercent;
    public float spellLifestealPercent;

    [Header("Economy / Utility")]
    public float xpGainPercent;
    public float goldGainPercent;
    public float pickupRangeFlat;
    public float luckPercent;

    // Legacy fields kept so older UI/scripts do not break.
    [Header("Legacy - Do Not Use For New Shop")]
    public float meleeDamagePercent;
    public float rangedDamagePercent;
    public float spellDamagePercent;
    public float areaSizePercent;
    public float projectileSpeedPercent;
    public float regenerationFlat;
    public float damageReductionPercent;
    public float fireDamagePercent;
    public float lightningDamagePercent;
    public float frostDamagePercent;
    public float poisonDamagePercent;
    public float bloodDamagePercent;
    public float shadowDamagePercent;
    public float natureDamagePercent;
    public float bossDamagePercent;
    public float eliteDamagePercent;
    public float lowHealthDamagePercent;
    public float fullHealthDamagePercent;
    public float closeRangeDamagePercent;
    public float longRangeDamagePercent;

    public void ApplyUpgrade(ShopUpgradeType type, float value, ShopUpgradeValueMode valueMode)
    {
        switch (type)
        {
            case ShopUpgradeType.AttackSpeed: attackSpeedPercent += value; break;
            case ShopUpgradeType.CooldownReduction: cooldownReductionPercent += value; break;
            case ShopUpgradeType.CritChance: critChancePercent += value; break;
            case ShopUpgradeType.CritDamage: critDamagePercent += value; break;
            case ShopUpgradeType.SpellAmp: spellAmpPercent += value; break;
            case ShopUpgradeType.ArmorReduction: armorReductionFlat += value; break;
            case ShopUpgradeType.AttackRange: attackRangePercent += value; break;
            case ShopUpgradeType.CastRange: castRangePercent += value; break;
            case ShopUpgradeType.AOERadius: aoeRadiusPercent += value; areaSizePercent += value; break;
            case ShopUpgradeType.CleaveRadius: cleaveRadiusPercent += value; break;

            case ShopUpgradeType.MaxHealth: maxHealthFlat += value; break;
            case ShopUpgradeType.Armor: armorFlat += value; break;
            case ShopUpgradeType.MagicResist: magicResistFlat += value; break;
            case ShopUpgradeType.HPRegen: hpRegenFlat += value; regenerationFlat += value; break;
            case ShopUpgradeType.Evasion: evasionPercent += value; break;
            case ShopUpgradeType.Lifesteal: lifestealPercent += value; break;
            case ShopUpgradeType.SpellLifesteal: spellLifestealPercent += value; break;

            case ShopUpgradeType.XPGain: xpGainPercent += value; break;
            case ShopUpgradeType.GoldGain: goldGainPercent += value; break;
            case ShopUpgradeType.PickupRange: pickupRangeFlat += value; break;
            case ShopUpgradeType.Luck: luckPercent += value; break;

            // Legacy support only.
            case ShopUpgradeType.AreaSize: aoeRadiusPercent += value; areaSizePercent += value; break;
            case ShopUpgradeType.Regeneration: hpRegenFlat += value; regenerationFlat += value; break;
            case ShopUpgradeType.ProjectileSpeed: projectileSpeedPercent += value; break;
        }

        cooldownReductionPercent = Mathf.Clamp(cooldownReductionPercent, 0f, 0.75f);
        critChancePercent = Mathf.Clamp(critChancePercent, 0f, 1f);
        evasionPercent = Mathf.Clamp(evasionPercent, 0f, 0.75f);

        Debug.Log("SHOP STAT STORED | " + type + " +" + value);
    }

    public float GetSpellAmpMultiplier()
    {
        return 1f + Mathf.Max(0f, spellAmpPercent);
    }
}
