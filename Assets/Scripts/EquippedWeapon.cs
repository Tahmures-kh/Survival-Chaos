using UnityEngine;

[System.Serializable]
public class EquippedWeapon
{
    public float attackDelayOffset = 0f;
    public WeaponData weaponData;

    [Header("Inventory State")]
    public bool isLocked = false;

    [HideInInspector]
    public float lastAttackTime = 0f;

    public int totalDamageDone = 0;

    // Physical attack speed had two uncapped multiplicative sources
    // (agility scaling + card/shop attack-speed stacking). With the fixed
    // 0.15s absolute floor, a handful of level-up cards could already push
    // cooldown to that floor by wave 1-2 - "high attack speed early game".
    // This caps the combined speed bonus at 4x (matching the spell side's
    // implicit 4x cap from its 0.25 cooldown-multiplier floor), so hitting
    // max attack speed now requires real late-game investment.
    private const float MaxPhysicalSpeedMultiplier = 4f;

    public float GetCurrentCooldown(PlayerAttributes attributes, WeaponInventory weaponInventory)
    {
        if (weaponData == null)
            return 1f;

        float cooldown = weaponData.baseCooldown;

        if (weaponData.attackType == AttackType.Spell)
        {
            if (attributes != null)
                cooldown *= attributes.spellCooldownMultiplier;

            if (weaponInventory != null)
                cooldown *= 1f - weaponInventory.cooldownReduction;
        }
        else
        {
            float speedMultiplier = attributes != null ? attributes.attackSpeedMultiplier : 1f;

            if (weaponInventory != null)
                speedMultiplier *= 1f + weaponInventory.attackSpeedModifier;

            speedMultiplier = Mathf.Min(speedMultiplier, MaxPhysicalSpeedMultiplier);

            cooldown /= speedMultiplier;
        }

        SynergyStats synergyStats = null;
        if (SynergyManager.Instance != null)
            synergyStats = SynergyManager.Instance.GetStats();

        if (synergyStats != null)
        {
            if (weaponData.attackType == AttackType.Spell)
                cooldown *= 1f - Mathf.Clamp01(synergyStats.spellCooldownReductionPercent / 100f);

            if (weaponData.behaviorType == WeaponBehaviorType.Summon)
                cooldown /= 1f + Mathf.Max(0f, synergyStats.summonAttackSpeedPercent / 100f);
        }

        return Mathf.Max(cooldown, 0.15f);
    }

    public string DisplayName
    {
        get
        {
            if (weaponData == null)
                return "Empty";

            return weaponData.weaponName;
        }
    }

    public string DamageKey
    {
        get
        {
            if (weaponData == null)
                return "Unknown Weapon";

            return weaponData.weaponName;
        }
    }
}
