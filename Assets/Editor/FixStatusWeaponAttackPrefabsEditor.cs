#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class FixStatusWeaponAttackPrefabsEditor
{
    private const string StatusFolder = "Assets/WeaponData/Status Weapons";

    [MenuItem("Survivor Chaos/Fix Status Weapon Attack Prefabs")]
    public static void FixStatusWeaponAttackPrefabs()
    {
        GameObject genericProjectile = LoadPrefab("Assets/Prefabs/GenericProjectile.prefab");
        GameObject arrowVisual = LoadPrefab("Assets/Prefabs/ArrowVisual.prefab");
        GameObject fireballVisual = LoadPrefab("Assets/Prefabs/FireballVisual.prefab");

        if (genericProjectile == null)
        {
            Debug.LogError("Missing Assets/Prefabs/GenericProjectile.prefab. Status projectile weapons cannot shoot without it.");
            return;
        }

        FixProjectileWeapon("Thornbinder.asset", genericProjectile, arrowVisual, 0.9f, 0f);
        FixProjectileWeapon("Frost Shard.asset", genericProjectile, fireballVisual, 0.85f, 0f);
        FixProjectileWeapon("Vine Prison.asset", genericProjectile, fireballVisual, 1.15f, 0f);
        FixProjectileWeapon("Glacial Nova.asset", genericProjectile, fireballVisual, 1.25f, 0f);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Fixed projectilePrefab/projectileVisualPrefab for status weapons.");
    }

    private static void FixProjectileWeapon(string assetName, GameObject projectilePrefab, GameObject visualPrefab, float visualScale, float rotationOffset)
    {
        string path = StatusFolder + "/" + assetName;
        WeaponData weapon = AssetDatabase.LoadAssetAtPath<WeaponData>(path);

        if (weapon == null)
        {
            Debug.LogWarning("Could not find status weapon: " + path + ". Run Survivor Chaos > Create Missing Status Weapons first.");
            return;
        }

        weapon.behaviorType = WeaponBehaviorType.Projectile;
        weapon.projectilePrefab = projectilePrefab;
        weapon.projectileVisualPrefab = visualPrefab;
        weapon.projectileVisualScale = visualScale;
        weapon.projectileVisualRotationOffset = rotationOffset;

        EditorUtility.SetDirty(weapon);
        Debug.Log("Fixed attack prefab refs for: " + weapon.weaponName);
    }

    private static GameObject LoadPrefab(string path)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }
}
#endif
