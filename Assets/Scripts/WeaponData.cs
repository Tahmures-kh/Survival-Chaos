using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    public string weaponName;

    [TextArea(2, 4)]
    public string description;

    [Header("Cult + Order")]
    public CultType cultType = CultType.None;
    public OrderType orderType = OrderType.None;

    [Header("Classification")]
    public AttackType attackType;
    public DamageType damageType;
    public ScalingAttribute scalingAttribute;
    public WeaponTier weaponTier = WeaponTier.Common;

    [Header("Behavior")]
    public WeaponBehaviorType behaviorType = WeaponBehaviorType.Projectile;

    [Header("Base Stats")]
    public int baseDamage = 10;
    public float baseCooldown = 1f;
    public float attackRange = 3f;

    [Header("Scaling")]
    public float attributeScaling = 1f;

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public GameObject projectileVisualPrefab;
    public float projectileSpeed = 8f;
    public float projectileLifetime = 3f;
    public float projectileVisualScale = 1f;
    public float projectileVisualRotationOffset = 0f;
    public int pierceCount = 0;

    [Header("Melee")]
    public float cleaveRadius = 1.5f;
    public GameObject attackVisualPrefab;

    [Header("Explosion / AoE")]
    public bool explodesOnHit = false;
    public float explosionRadius = 2f;
    public float explosionDamageMultiplier = 1f;

    [Header("Chain Lightning")]
    public bool canChain = false;
    public int chainCount = 2;
    public float chainRange = 4f;
    public float chainRadius = 4f;
    public float chainDamageMultiplier = 0.7f;
    public GameObject chainEffectPrefab;

    [Header("Pierce")]
    public bool canPierce = false;

    [Header("Bleed")]
    public bool appliesBleed = false;
    [Range(0f, 1f)] public float bleedChance = 0f;
    public int bleedDamage = 0;
    public int bleedDamagePerTick = 1;
    public float bleedDuration = 0f;
    public float bleedTickInterval = 1f;

    [Header("Burn")]
    public bool appliesBurn = false;
    [Range(0f, 1f)] public float burnChance = 0f;
    public int burnDamage = 0;
    public float burnDuration = 0f;
    public float burnTickInterval = 1f;

    [Header("Shock")]
    public bool appliesShock = false;
    [Range(0f, 1f)] public float shockChance = 0f;
    public float shockDuration = 0f;

    [Header("Slow / Freeze")]
    public bool appliesSlow = false;
    [Range(0f, 1f)] public float slowChance = 0f;
    [Range(0f, 1f)] public float slowPercent = 0f;
    public float slowDuration = 0f;

    public bool appliesFreeze = false;
    [Range(0f, 1f)] public float freezeChance = 0f;
    public float freezeDuration = 0f;

    [Header("Root")]
    public bool appliesRoot = false;
    [Range(0f, 1f)] public float rootChance = 0f;
    public float rootDuration = 0f;

    [Header("Lore")]
    [TextArea(3, 6)]
    public string lore;
}
