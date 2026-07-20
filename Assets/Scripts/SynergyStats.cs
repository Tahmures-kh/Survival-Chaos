using System;

[Serializable]
public class SynergyStats
{
    // Defensive
    public float maxHealthPercent;
    public float armorPercent;
    public float magicResistPercent;
    public float universalLifestealPercent;
    public int maxHealthBonus;
    public int armorBonus;
    public bool undyingUnlocked;

    // Attack category / orders
    public float meleeDamagePercent;
    public float projectileSpeedPercent;
    public float projectileDamagePercent;
    public int projectilePierceBonus;
    public bool deadeyeUnlocked;

    public float spellDamagePercent;
    public float spellCooldownReductionPercent;
    public float doubleCastChance;
    public bool arcaneEchoUnlocked;

    public float summonDamagePercent;
    public float summonAttackSpeedPercent;
    public int additionalSummons;
    public bool summonBonusAbilitiesUnlocked;

    public float dotDamagePercent;
    public float dotDurationPercent;
    public bool dotSpreadUnlocked;
    public float dotVulnerabilityPercent;

    public float critChancePercent;
    public float critDamagePercent;
    public bool shadowMarkUnlocked;
    public bool executionUnlocked;
    public float executionThresholdPercent;

    // Cults
    public float burnDamagePercent;
    public float burnDurationPercent;
    public bool igniteExplosionUnlocked;
    public bool worldfireUnlocked;

    public float slowStrengthPercent;
    public float slowDurationPercent;
    public bool freezeUnlocked;
    public bool shatterUnlocked;

    public float lightningDamagePercent;
    public float chainRangePercent;
    public int chainBonus;
    public bool thunderstormUnlocked;

    public float rootDurationPercent;
    public float natureDamagePercent;
    public bool ancientGroveRootUnlocked;
    public bool groveBloomUnlocked;

    public float bleedDamagePercent;
    public float bleedDurationPercent;
    public bool bloodHealUnlocked;
    public bool bloodFeastUnlocked;

    public void Reset()
    {
        maxHealthPercent = 0f;
        armorPercent = 0f;
        magicResistPercent = 0f;
        universalLifestealPercent = 0f;
        maxHealthBonus = 0;
        armorBonus = 0;
        undyingUnlocked = false;

        meleeDamagePercent = 0f;
        projectileSpeedPercent = 0f;
        projectileDamagePercent = 0f;
        projectilePierceBonus = 0;
        deadeyeUnlocked = false;

        spellDamagePercent = 0f;
        spellCooldownReductionPercent = 0f;
        doubleCastChance = 0f;
        arcaneEchoUnlocked = false;

        summonDamagePercent = 0f;
        summonAttackSpeedPercent = 0f;
        additionalSummons = 0;
        summonBonusAbilitiesUnlocked = false;

        dotDamagePercent = 0f;
        dotDurationPercent = 0f;
        dotSpreadUnlocked = false;
        dotVulnerabilityPercent = 0f;

        critChancePercent = 0f;
        critDamagePercent = 0f;
        shadowMarkUnlocked = false;
        executionUnlocked = false;
        executionThresholdPercent = 0f;

        burnDamagePercent = 0f;
        burnDurationPercent = 0f;
        igniteExplosionUnlocked = false;
        worldfireUnlocked = false;

        slowStrengthPercent = 0f;
        slowDurationPercent = 0f;
        freezeUnlocked = false;
        shatterUnlocked = false;

        lightningDamagePercent = 0f;
        chainRangePercent = 0f;
        chainBonus = 0;
        thunderstormUnlocked = false;

        rootDurationPercent = 0f;
        natureDamagePercent = 0f;
        ancientGroveRootUnlocked = false;
        groveBloomUnlocked = false;

        bleedDamagePercent = 0f;
        bleedDurationPercent = 0f;
        bloodHealUnlocked = false;
        bloodFeastUnlocked = false;
    }
}
