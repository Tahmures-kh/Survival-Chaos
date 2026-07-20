#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static class V14StatusWeaponFixer
{
    private const string PrefabFolder = "Assets/Prefabs/StatusWeapons";
    private const string SpriteFolder = "Assets/Sprites/GeneratedStatusWeapons";

    [MenuItem("Survivor Chaos/V14 Force Fix Status Weapons")]
    public static void ForceFixStatusWeapons()
    {
        EnsureFolders();

        GameObject frostProjectile = CreateProjectilePrefab(
            "V14_FrostShardProjectile",
            CreateSpriteAsset("V14_FrostShardSprite", new Color(0.35f, 0.9f, 1f, 1f), SpriteShape.Diamond),
            new Color(0.35f, 0.9f, 1f, 1f),
            StatusWeaponRuntimeVFX.VfxTheme.Frost
        );

        GameObject thornProjectile = CreateProjectilePrefab(
            "V14_ThornbinderProjectile",
            CreateSpriteAsset("V14_ThornbinderSprite", new Color(0.18f, 0.9f, 0.25f, 1f), SpriteShape.Leaf),
            new Color(0.18f, 0.9f, 0.25f, 1f),
            StatusWeaponRuntimeVFX.VfxTheme.Vine
        );

        GameObject frostVisual = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/V14_FrostShardProjectile_Visual.prefab");
        GameObject thornVisual = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/V14_ThornbinderProjectile_Visual.prefab");

        ForceFixFrostShard(frostProjectile, frostVisual);
        ForceFixThornbinder(thornProjectile, thornVisual);
        ForceFixGlacialNova();
        ForceFixVinePrison();
        EnsurePlayerHasAreaWeaponScript();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.MarkAllScenesDirty();

        Debug.Log("✅ V14 fixed status weapons. Frost Shard/Thornbinder use unique projectiles. Glacial Nova/Vine Prison are real AoE and will not shoot fire bolts.");
    }

    private static void ForceFixFrostShard(GameObject projectilePrefab, GameObject visualPrefab)
    {
        WeaponData data = FindWeaponData("Frost Shard");
        if (data == null) { Debug.LogWarning("Frost Shard WeaponData not found."); return; }

        Undo.RecordObject(data, "V14 Fix Frost Shard");
        data.weaponName = "Frost Shard";
        data.description = "Fires an icy shard that slows enemies on hit.";
        data.behaviorType = WeaponBehaviorType.Projectile;
        data.cultType = CultType.CircleOfSkadi;
        data.attackType = AttackType.Spell;
        data.damageType = DamageType.Magical;
        data.scalingAttribute = ScalingAttribute.Intelligence;
        data.baseDamage = 7;
        data.baseCooldown = 0.85f;
        data.attackRange = 5f;
        data.projectilePrefab = projectilePrefab;
        data.projectileVisualPrefab = visualPrefab;
        data.projectileSpeed = 7.5f;
        data.projectileLifetime = 2.4f;
        data.projectileVisualScale = 0.75f;
        data.projectileVisualRotationOffset = 0f;
        data.explodesOnHit = false;
        data.canChain = false;
        data.canPierce = false;
        data.appliesSlow = true;
        data.slowChance = 1f;
        data.slowPercent = 0.35f;
        data.slowDuration = 1.8f;
        data.appliesFreeze = false;
        data.freezeChance = 0f;
        data.appliesRoot = false;
        EditorUtility.SetDirty(data);
    }

    private static void ForceFixThornbinder(GameObject projectilePrefab, GameObject visualPrefab)
    {
        WeaponData data = FindWeaponData("Thornbinder");
        if (data == null) { Debug.LogWarning("Thornbinder WeaponData not found."); return; }

        Undo.RecordObject(data, "V14 Fix Thornbinder");
        data.weaponName = "Thornbinder";
        data.description = "Fires a thorn projectile that can root enemies.";
        data.behaviorType = WeaponBehaviorType.Projectile;
        data.cultType = CultType.AncientGrove;
        data.attackType = AttackType.Spell;
        data.damageType = DamageType.Magical;
        data.scalingAttribute = ScalingAttribute.Intelligence;
        data.baseDamage = 6;
        data.baseCooldown = 1.05f;
        data.attackRange = 5f;
        data.projectilePrefab = projectilePrefab;
        data.projectileVisualPrefab = visualPrefab;
        data.projectileSpeed = 6.8f;
        data.projectileLifetime = 2.4f;
        data.projectileVisualScale = 0.75f;
        data.projectileVisualRotationOffset = 0f;
        data.explodesOnHit = false;
        data.canChain = false;
        data.canPierce = false;
        data.appliesRoot = true;
        data.rootChance = 0.65f;
        data.rootDuration = 0.75f;
        data.appliesSlow = false;
        data.appliesFreeze = false;
        EditorUtility.SetDirty(data);
    }

    private static void ForceFixGlacialNova()
    {
        WeaponData data = FindWeaponData("Glacial Nova");
        if (data == null) { Debug.LogWarning("Glacial Nova WeaponData not found."); return; }

        Undo.RecordObject(data, "V14 Fix Glacial Nova");
        data.weaponName = "Glacial Nova";
        data.description = "Creates an instant frost burst around the hero, damaging and freezing nearby enemies.";
        data.behaviorType = WeaponBehaviorType.Aura;
        data.cultType = CultType.CircleOfSkadi;
        data.attackType = AttackType.Spell;
        data.damageType = DamageType.Magical;
        data.scalingAttribute = ScalingAttribute.Intelligence;
        data.baseDamage = 10;
        data.baseCooldown = 3.25f;
        data.attackRange = 4.2f;
        data.explosionRadius = 2.4f;
        data.cleaveRadius = 2.4f;
        data.projectilePrefab = null;
        data.projectileVisualPrefab = null;
        data.explodesOnHit = false;
        data.canChain = false;
        data.canPierce = false;
        data.appliesFreeze = true;
        data.freezeChance = 1f;
        data.freezeDuration = 0.65f;
        data.appliesSlow = true;
        data.slowChance = 1f;
        data.slowPercent = 0.45f;
        data.slowDuration = 1.5f;
        data.appliesRoot = false;
        EditorUtility.SetDirty(data);
    }

    private static void ForceFixVinePrison()
    {
        WeaponData data = FindWeaponData("Vine Prison");
        if (data == null) { Debug.LogWarning("Vine Prison WeaponData not found."); return; }

        Undo.RecordObject(data, "V14 Fix Vine Prison");
        data.weaponName = "Vine Prison";
        data.description = "Roots erupt under the nearest enemy, trapping enemies in a circular area.";
        data.behaviorType = WeaponBehaviorType.Aura;
        data.cultType = CultType.AncientGrove;
        data.attackType = AttackType.Spell;
        data.damageType = DamageType.Magical;
        data.scalingAttribute = ScalingAttribute.Intelligence;
        data.baseDamage = 8;
        data.baseCooldown = 3.0f;
        data.attackRange = 5.2f;
        data.explosionRadius = 2.2f;
        data.cleaveRadius = 2.2f;
        data.projectilePrefab = null;
        data.projectileVisualPrefab = null;
        data.explodesOnHit = false;
        data.canChain = false;
        data.canPierce = false;
        data.appliesRoot = true;
        data.rootChance = 1f;
        data.rootDuration = 1.0f;
        data.appliesSlow = false;
        data.appliesFreeze = false;
        EditorUtility.SetDirty(data);
    }

    private static WeaponData FindWeaponData(string weaponName)
    {
        string[] guids = AssetDatabase.FindAssets("t:WeaponData");
        string target = Normalize(weaponName);

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            WeaponData data = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
            if (data == null) continue;

            string assetName = Path.GetFileNameWithoutExtension(path);
            if (Normalize(data.weaponName) == target || Normalize(assetName) == target)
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

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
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

    private enum SpriteShape { Diamond, Leaf }

    private static Sprite CreateSpriteAsset(string name, Color color, SpriteShape shape)
    {
        string pngPath = SpriteFolder + "/" + name + ".png";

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

        AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(pngPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 64f;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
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
