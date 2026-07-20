using UnityEngine;

public static class DamageCalculator
{
    public static bool LastHitWasCritical { get; private set; } = false;

    public static int CalculateWeaponDamage(WeaponData weaponData, PlayerAttributes attributes, int bonusDamage)
    {
        return CalculateWeaponDamage(weaponData, attributes, bonusDamage, null);
    }

    public static int CalculateWeaponDamage(WeaponData weaponData, PlayerAttributes attributes, int bonusDamage, WeaponInventory weaponInventory)
    {
        LastHitWasCritical = false;

        if (weaponData == null)
            return 0;

        int finalDamage = weaponData.baseDamage + bonusDamage;

        PlayerShopStats shopStats = null;
        if (weaponInventory != null)
            shopStats = weaponInventory.GetComponent<PlayerShopStats>();
        if (shopStats == null && attributes != null)
            shopStats = attributes.GetComponent<PlayerShopStats>();

        if (attributes != null)
        {
            float scalingAttributeValue = attributes.GetAttributeValue(weaponData.scalingAttribute);
            int scalingDamage = Mathf.RoundToInt(scalingAttributeValue * weaponData.attributeScaling);

            finalDamage += attributes.heroDamage;
            finalDamage += scalingDamage;

            if (weaponData.attackType == AttackType.Spell)
            {
                float spellAmp = attributes.spellAmpMultiplier;
                if (shopStats != null)
                    spellAmp *= shopStats.GetSpellAmpMultiplier();

                finalDamage = Mathf.RoundToInt(finalDamage * spellAmp);
            }
        }

        SynergyStats synergyStats = GetSynergyStats();
        if (synergyStats != null)
        {
            float multiplier = 1f;

            if (weaponData.attackType == AttackType.Melee)
                multiplier += synergyStats.meleeDamagePercent / 100f;

            if (weaponData.behaviorType == WeaponBehaviorType.Projectile || weaponData.attackType == AttackType.Ranged)
                multiplier += synergyStats.projectileDamagePercent / 100f;

            if (weaponData.attackType == AttackType.Spell)
                multiplier += synergyStats.spellDamagePercent / 100f;

            if (weaponData.behaviorType == WeaponBehaviorType.Summon)
                multiplier += synergyStats.summonDamagePercent / 100f;

            if (weaponData.cultType == CultType.ThunderTribe || weaponData.appliesShock || weaponData.canChain)
                multiplier += synergyStats.lightningDamagePercent / 100f;

            if (weaponData.cultType == CultType.AncientGrove || weaponData.appliesRoot)
                multiplier += synergyStats.natureDamagePercent / 100f;

            finalDamage = Mathf.RoundToInt(finalDamage * multiplier);
        }

        float critChance = 0f;
        float critDamageBonus = 0.50f;

        if (shopStats != null)
        {
            critChance += shopStats.critChancePercent;
            critDamageBonus += Mathf.Max(0f, shopStats.critDamagePercent);
        }

        if (synergyStats != null)
        {
            critChance += synergyStats.critChancePercent / 100f;
            critDamageBonus += synergyStats.critDamagePercent / 100f;
        }

        critChance = Mathf.Clamp01(critChance);
        if (critChance > 0f && Random.value < critChance)
        {
            finalDamage = Mathf.RoundToInt(finalDamage * (1f + critDamageBonus));
            LastHitWasCritical = true;
        }

        return Mathf.Max(0, finalDamage);
    }

    static SynergyStats GetSynergyStats()
    {
        if (SynergyManager.Instance == null)
            return null;

        return SynergyManager.Instance.GetStats();
    }
}
