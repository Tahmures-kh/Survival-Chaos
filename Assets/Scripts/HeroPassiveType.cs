public enum HeroPassiveType
{
    None,

    BonusArmor,
    BonusMoveSpeed,
    BonusProjectileSpeed,
    BonusSpellAmplification,
    BonusAttackSpeed,
    BonusGoldGain,
    BonusXPGain,

    // V25 content expansion passives. Appended at the end so existing
    // serialized hero assets keep their original enum values.
    Lifesteal,
    BonusCritChance,
    BonusHPRegen,
    BonusEvasion
}