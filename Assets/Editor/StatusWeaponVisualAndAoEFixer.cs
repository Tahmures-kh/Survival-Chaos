#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static class StatusWeaponVisualAndAoEFixer
{
    private const string PrefabFolder = "Assets/Prefabs/StatusWeapons";
    private const string SpriteFolder = "Assets/Sprites/GeneratedStatusWeapons";

    [MenuItem("Survivor Chaos/Fix Status Weapon Visuals + AoE")]
    public static void FixStatusWeaponVisualsAndAoE()
    {
        EnsureFolders();

        GameObject frostProjectile = CreateProjectilePrefab(
            "FrostShardProjectile",
            CreateSpriteAsset("FrostShardSprite", new Color(0.35f, 0.9f, 1f, 1f), SpriteShape.Diamond),
            new Color(0.35f, 0.9f, 1f, 1f),
            StatusWeaponRuntimeVFX.VfxTheme.Frost
        );

        GameObject thornProjectile = CreateProjectilePrefab(
            "ThornbinderProjectile",
            CreateSpriteAsset("ThornbinderSprite", new Color(0.18f, 0.9f, 0.25f, 1f), SpriteShape.Leaf),
            new Color(0.18f, 0.9f, 0.25f, 1f),
            StatusWeaponRuntimeVFX.VfxTheme.Vine
        );

        GameObject frostVisual = LoadPrefab(PrefabFolder + "/FrostShardProjectile_Visual.prefab");
        GameObject thornVisual = LoadPrefab(PrefabFolder + "/ThornbinderProjectile_Visual.prefab");

        FixWeaponData("Frost Shard", frostProjectile, frostVisual, WeaponBehaviorType.Projectile, CultType.CircleOfSkadi, 7, 0.85f, 5f, 2.5f);
        FixWeaponData("Thornbinder", thornProjectile, thornVisual, WeaponBehaviorType.Projectile, CultType.AncientGrove, 6, 1.05f, 5f, 2.5f);
        FixWeaponData("Glacial Nova", null, null, WeaponBehaviorType.Aura, CultType.CircleOfSkadi, 10, 3.25f, 4.2f, 2.4f);
        FixWeaponData("Vine Prison", null, null, WeaponBehaviorType.Aura, CultType.AncientGrove, 8, 3.0f, 5.2f, 2.2f);

        EnsurePlayerHasAreaWeaponScript();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.MarkAllScenesDirty();

        Debug.Log("✅ Status weapon visuals + AoE fixed. Frost Shard/Thornbinder have distinct projectiles. Glacial Nova/Vine Prison now use GenericAreaWeapon AoE behavior.");
    }

    private static void EnsureFolders()
    {
        CreateFolderIfMissing("Assets/Prefabs", "StatusWeapons");
        CreateFolderIfMissing("Assets/Sprites", "GeneratedStatusWeapons");
    }

    private static void CreateFolderIfMissing(string parent, string child)
    {
        string full = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(full))
            AssetDatabase.CreateFolder(parent, child);
    }

    private static GameObject CreateProjectilePrefab(string name, Sprite sprite, Color color, StatusWeaponRuntimeVFX.VfxTheme theme)
    {
        string visualPath = PrefabFolder + "/" + name + "_Visual.prefab";
        string projectilePath = PrefabFolder + "/" + name + ".prefab";

        GameObject visualRoot = new GameObject(name + "_Visual");
        SpriteRenderer visualRenderer = visualRoot.AddComponent<SpriteRenderer>();
        visualRenderer.sprite = sprite;
        visualRenderer.color = color;
        visualRenderer.sortingOrder = 12;
        visualRoot.transform.localScale = Vector3.one * 0.55f;
        visualRoot.AddComponent<StatusProjectileVisualPulse>();

        GameObject savedVisual = PrefabUtility.SaveAsPrefabAsset(visualRoot, visualPath);
        Object.DestroyImmediate(visualRoot);

        GameObject projectileRoot = new GameObject(name);
        Rigidbody2D rb = projectileRoot.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        CircleCollider2D collider = projectileRoot.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.18f;

        projectileRoot.AddComponent<GenericProjectile>();
        StatusProjectileImpactVFX impact = projectileRoot.AddComponent<StatusProjectileImpactVFX>();
        impact.theme = theme;

        GameObject savedProjectile = PrefabUtility.SaveAsPrefabAsset(projectileRoot, projectilePath);
        Object.DestroyImmediate(projectileRoot);

        return savedProjectile;
    }

    private static GameObject LoadPrefab(string path)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    private static void FixWeaponData(
        string weaponName,
        GameObject projectilePrefab,
        GameObject projectileVisualPrefab,
        WeaponBehaviorType behaviorType,
        CultType cultType,
        int baseDamage,
        float cooldown,
        float attackRange,
        float radius
    )
    {
        WeaponData data = FindWeaponData(weaponName);
        if (data == null)
        {
            Debug.LogWarning("Could not find WeaponData asset for: " + weaponName);
            return;
        }

        Undo.RecordObject(data, "Fix " + weaponName + " visuals");

        data.weaponName = weaponName;
        data.behaviorType = behaviorType;
        data.cultType = cultType;
        data.attackType = AttackType.Spell;
        data.damageType = DamageType.Magical;
        data.scalingAttribute = ScalingAttribute.Intelligence;
        data.baseDamage = baseDamage;
        data.baseCooldown = cooldown;
        data.attackRange = attackRange;
        data.explosionRadius = radius;
        data.cleaveRadius = radius;
        data.projectileSpeed = 7f;
        data.projectileLifetime = 2.2f;
        data.projectileVisualScale = 0.65f;
        data.projectileVisualRotationOffset = 0f;

        if (projectilePrefab != null)
            data.projectilePrefab = projectilePrefab;

        if (projectileVisualPrefab != null)
            data.projectileVisualPrefab = projectileVisualPrefab;

        if (weaponName == "Frost Shard")
        {
            data.appliesSlow = true;
            data.slowChance = 1f;
            data.slowPercent = 0.35f;
            data.slowDuration = 1.8f;
            data.appliesFreeze = false;
            data.freezeChance = 0f;
        }
        else if (weaponName == "Thornbinder")
        {
            data.appliesRoot = true;
            data.rootChance = 0.65f;
            data.rootDuration = 0.75f;
        }
        else if (weaponName == "Glacial Nova")
        {
            data.appliesFreeze = true;
            data.freezeChance = 1f;
            data.freezeDuration = 0.65f;
            data.appliesSlow = true;
            data.slowChance = 1f;
            data.slowPercent = 0.45f;
            data.slowDuration = 1.5f;
            data.description = "An instant frost burst around the hero, freezing nearby enemies.";
        }
        else if (weaponName == "Vine Prison")
        {
            data.appliesRoot = true;
            data.rootChance = 1f;
            data.rootDuration = 1.0f;
            data.description = "Roots erupt under the nearest enemy, trapping enemies in a circular area.";
        }

        EditorUtility.SetDirty(data);
    }

    private static WeaponData FindWeaponData(string weaponName)
    {
        string[] guids = AssetDatabase.FindAssets("t:WeaponData");
        string normalizedTarget = Normalize(weaponName);

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            WeaponData data = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
            if (data == null) continue;

            if (Normalize(data.weaponName) == normalizedTarget || Normalize(Path.GetFileNameWithoutExtension(path)) == normalizedTarget)
                return data;
        }

        return null;
    }

    private static string Normalize(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.ToLowerInvariant().Replace(" ", "").Replace("_", "").Replace("-", "");
    }

    private static void EnsurePlayerHasAreaWeaponScript()
    {
        GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj == null) continue;
            if (obj.GetComponent<WeaponInventory>() == null) continue;
            if (obj.GetComponent<GenericAreaWeapon>() == null)
            {
                Undo.AddComponent<GenericAreaWeapon>(obj);
                Debug.Log("Added GenericAreaWeapon to scene object: " + obj.name);
            }
        }

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab Player");
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            if (prefab.GetComponent<WeaponInventory>() == null) continue;
            if (prefab.GetComponent<GenericAreaWeapon>() != null) continue;

            GameObject instance = PrefabUtility.LoadPrefabContents(path);
            if (instance.GetComponent<GenericAreaWeapon>() == null)
                instance.AddComponent<GenericAreaWeapon>();
            PrefabUtility.SaveAsPrefabAsset(instance, path);
            PrefabUtility.UnloadPrefabContents(instance);
            Debug.Log("Added GenericAreaWeapon to prefab: " + path);
        }
    }

    private enum SpriteShape
    {
        Diamond,
        Leaf
    }

    private static Sprite CreateSpriteAsset(string name, Color color, SpriteShape shape)
    {
        string pngPath = SpriteFolder + "/" + name + ".png";
        string assetPath = pngPath;

        Texture2D texture = new Texture2D(64, 64, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
                texture.SetPixel(x, y, Color.clear);
        }

        if (shape == SpriteShape.Diamond)
            DrawDiamond(texture, color);
        else
            DrawLeaf(texture, color);

        texture.Apply();
        File.WriteAllBytes(pngPath, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 64f;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static void DrawDiamond(Texture2D texture, Color color)
    {
        Vector2 center = new Vector2(31.5f, 31.5f);
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float d = Mathf.Abs(x - center.x) * 0.85f + Mathf.Abs(y - center.y) * 1.25f;
                if (d < 23f)
                {
                    float alpha = d < 18f ? 1f : 0.65f;
                    texture.SetPixel(x, y, new Color(color.r, color.g, color.b, alpha));
                }
            }
        }
    }

    private static void DrawLeaf(Texture2D texture, Color color)
    {
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float nx = (x - 32f) / 22f;
                float ny = (y - 32f) / 14f;
                float curve = nx * nx + (ny - Mathf.Sin(nx * 2.2f) * 0.25f) * (ny - Mathf.Sin(nx * 2.2f) * 0.25f);
                if (curve < 1f && x > 9 && x < 56)
                    texture.SetPixel(x, y, color);
            }
        }

        for (int i = 10; i < 54; i++)
        {
            int y = Mathf.RoundToInt(Mathf.Lerp(18f, 46f, (i - 10f) / 44f));
            if (i >= 0 && i < 64 && y >= 0 && y < 64)
                texture.SetPixel(i, y, new Color(0.07f, 0.35f, 0.08f, 1f));
        }
    }
}
#endif
