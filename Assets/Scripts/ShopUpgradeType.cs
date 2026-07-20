public enum ShopUpgradeType
{
    // Clean hero-stat shop types
    Damage,                 // Flat bonus hero damage. Does NOT modify weapons directly.
    PrimaryAttribute,       // +Primary Attribute, -Secondary Attributes
    AllAttributes,          // +STR +AGI +INT

    AttackSpeed,
    CooldownReduction,
    CritChance,
    CritDamage,
    SpellAmp,
    ArmorReduction,
    AttackRange,            // Ranged/projectile weapons only
    CastRange,              // Spell weapons only
    AOERadius,
    CleaveRadius,           // Melee cleave radius only

    MaxHealth,
    Armor,
    MagicResist,
    MoveSpeed,
    HPRegen,
    Evasion,
    Lifesteal,
    SpellLifesteal,

    XPGain,
    GoldGain,
    PickupRange,
    Luck,

    // Legacy values kept so old serialized data/scripts do not break.
    // These should NOT be used in the new shop pool.
    MeleeDamage,
    RangedDamage,
    SpellDamage,
    ProjectileSpeed,
    AreaSize,
    Regeneration,
    DamageReduction,
    FireDamage,
    LightningDamage,
    FrostDamage,
    PoisonDamage,
    BloodDamage,
    ShadowDamage,
    NatureDamage,
    BossDamage,
    EliteDamage,
    LowHealthDamage,
    FullHealthDamage,
    CloseRangeDamage,
    LongRangeDamage
}
