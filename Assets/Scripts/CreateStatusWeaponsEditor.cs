#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;

public static class CreateStatusWeaponsEditor
{
    private const string FolderPath = "Assets/WeaponData/Status Weapons";

    [MenuItem("Survivor Chaos/Create Missing Status Weapons")]
    public static void CreateMissingStatusWeapons()
    {
        EnsureFolder("Assets/WeaponData");
        EnsureFolder(FolderPath);

        CreateOrUpdateThornbinder();
        CreateOrUpdateFrostShard();
        CreateOrUpdateVinePrison();
        CreateOrUpdateGlacialNova();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Created/updated missing status weapons in: " + FolderPath);
    }

    static void CreateOrUpdateThornbinder()
    {
        WeaponData weapon = GetOrCreate("Thornbinder.asset");

        weapon.weaponName = "Thornbinder";
        weapon.description = "A living bow that pins prey with thorned arrows.";
        weapon.cultType = CultType.AncientGrove;
        weapon.orderType = OrderType.Hawkeye;
        weapon.attackType = AttackType.Ranged;
        weapon.damageType = DamageType.Physical;
        weapon.scalingAttribute = ScalingAttribute.Agility;
        weapon.weaponTier = WeaponTier.Common;
        weapon.behaviorType = WeaponBehaviorType.Projectile;

        weapon.baseDamage = 9;
        weapon.baseCooldown = 1.15f;
        weapon.attackRange = 6f;
        weapon.attributeScaling = 0.85f;
        weapon.projectileSpeed = 8.5f;
        weapon.projectileLifetime = 2.4f;
        weapon.projectileVisualScale = 0.9f;
        weapon.canPierce = false;
        weapon.pierceCount = 0;

        weapon.appliesRoot = true;
        weapon.rootChance = 0.22f;
        weapon.rootDuration = 0.75f;

        weapon.lore = "The first Thornbinder was grown from the bowstring of a ranger who refused to retreat from the Ancient Grove.";

        EditorUtility.SetDirty(weapon);
    }

    static void CreateOrUpdateFrostShard()
    {
        WeaponData weapon = GetOrCreate("Frost Shard.asset");

        weapon.weaponName = "Frost Shard";
        weapon.description = "A cold splinter that slows enemies before they reach the caster.";
        weapon.cultType = CultType.CircleOfSkadi;
        weapon.orderType = OrderType.NinthSeal;
        weapon.attackType = AttackType.Spell;
        weapon.damageType = DamageType.Magical;
        weapon.scalingAttribute = ScalingAttribute.Intelligence;
        weapon.weaponTier = WeaponTier.Common;
        weapon.behaviorType = WeaponBehaviorType.Projectile;

        weapon.baseDamage = 10;
        weapon.baseCooldown = 1.25f;
        weapon.attackRange = 5.8f;
        weapon.attributeScaling = 0.95f;
        weapon.projectileSpeed = 7.25f;
        weapon.projectileLifetime = 2.4f;
        weapon.projectileVisualScale = 0.85f;
        weapon.canPierce = false;
        weapon.pierceCount = 0;

        weapon.appliesSlow = true;
        weapon.slowChance = 1f;
        weapon.slowPercent = 0.35f;
        weapon.slowDuration = 1.6f;

        weapon.lore = "A frozen fragment from Skadi's broken mirror. It remembers every step taken across winter ground.";

        EditorUtility.SetDirty(weapon);
    }

    static void CreateOrUpdateVinePrison()
    {
        WeaponData weapon = GetOrCreate("Vine Prison.asset");

        weapon.weaponName = "Vine Prison";
        weapon.description = "An area spell that bursts roots from the ground and traps nearby enemies.";
        weapon.cultType = CultType.AncientGrove;
        weapon.orderType = OrderType.AncientFiends;
        weapon.attackType = AttackType.Spell;
        weapon.damageType = DamageType.Magical;
        weapon.scalingAttribute = ScalingAttribute.Intelligence;
        weapon.weaponTier = WeaponTier.Rare;
        weapon.behaviorType = WeaponBehaviorType.Projectile;

        weapon.baseDamage = 18;
        weapon.baseCooldown = 2.6f;
        weapon.attackRange = 5.5f;
        weapon.attributeScaling = 1.15f;
        weapon.projectileSpeed = 6.5f;
        weapon.projectileLifetime = 2.2f;
        weapon.projectileVisualScale = 1.1f;

        weapon.explodesOnHit = true;
        weapon.explosionRadius = 2.3f;
        weapon.explosionDamageMultiplier = 0.75f;

        weapon.appliesRoot = true;
        weapon.rootChance = 1f;
        weapon.rootDuration = 1.15f;

        weapon.lore = "The Ancient Fiends do not build cages. They teach the ground to close its hand.";

        EditorUtility.SetDirty(weapon);
    }

    static void CreateOrUpdateGlacialNova()
    {
        WeaponData weapon = GetOrCreate("Glacial Nova.asset");

        weapon.weaponName = "Glacial Nova";
        weapon.description = "A cold blast that damages and heavily slows a cluster of enemies.";
        weapon.cultType = CultType.CircleOfSkadi;
        weapon.orderType = OrderType.NinthSeal;
        weapon.attackType = AttackType.Spell;
        weapon.damageType = DamageType.Magical;
        weapon.scalingAttribute = ScalingAttribute.Intelligence;
        weapon.weaponTier = WeaponTier.Rare;
        weapon.behaviorType = WeaponBehaviorType.Projectile;

        weapon.baseDamage = 20;
        weapon.baseCooldown = 2.8f;
        weapon.attackRange = 5.5f;
        weapon.attributeScaling = 1.2f;
        weapon.projectileSpeed = 6.25f;
        weapon.projectileLifetime = 2.25f;
        weapon.projectileVisualScale = 1.15f;

        weapon.explodesOnHit = true;
        weapon.explosionRadius = 2.5f;
        weapon.explosionDamageMultiplier = 0.8f;

        weapon.appliesSlow = true;
        weapon.slowChance = 1f;
        weapon.slowPercent = 0.55f;
        weapon.slowDuration = 2.1f;

        weapon.appliesFreeze = true;
        weapon.freezeChance = 0.18f;
        weapon.freezeDuration = 0.6f;

        weapon.lore = "When the Ninth Seal cracks under Skadi's moon, the battlefield exhales winter.";

        EditorUtility.SetDirty(weapon);
    }

    static WeaponData GetOrCreate(string assetName)
    {
        string path = FolderPath + "/" + assetName;
        WeaponData weapon = AssetDatabase.LoadAssetAtPath<WeaponData>(path);

        if (weapon == null)
        {
            weapon = ScriptableObject.CreateInstance<WeaponData>();
            AssetDatabase.CreateAsset(weapon, path);
        }

        return weapon;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;

        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folderName = Path.GetFileName(path);

        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);

        AssetDatabase.CreateFolder(parent, folderName);
    }
}
#endif
