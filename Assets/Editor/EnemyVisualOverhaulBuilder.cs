#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public static class EnemyVisualOverhaulBuilder
{
    private const string SpriteFolder = "Assets/Sprites/Enemies";
    private const string PrefabFolder = "Assets/Prefabs";

    [MenuItem("Survivor Chaos/V16 Apply Enemy Visual Overhaul")]
    public static void Apply()
    {
        EnsureFolders();

        Sprite slime = CreateSlimeSprite();
        Sprite goblin = CreateGoblinSprite();
        Sprite ogre = CreateOgreSprite();
        Sprite boss = CreateBossSprite();

        ApplyToPrefab("Slime_Normal", slime, new Color(0.55f, 1f, 0.45f, 1f), new Vector3(0.85f, 0.85f, 1f), 0);
        ApplyToPrefab("Goblin_Fast", goblin, new Color(0.85f, 1f, 0.75f, 1f), new Vector3(0.9f, 0.9f, 1f), 1);
        ApplyToPrefab("Ogre_Tank", ogre, new Color(0.9f, 0.82f, 0.72f, 1f), new Vector3(1.18f, 1.18f, 1f), 2);
        ApplyToPrefab("GrukBoss", boss, new Color(1f, 0.85f, 0.95f, 1f), new Vector3(1.7f, 1.7f, 1f), 5);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("V16 Enemy Visual Overhaul applied. Prefabs now use rough creature sprites instead of plain blocks.");
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Sprites"))
            AssetDatabase.CreateFolder("Assets", "Sprites");
        if (!AssetDatabase.IsValidFolder(SpriteFolder))
            AssetDatabase.CreateFolder("Assets/Sprites", "Enemies");
    }

    private static void ApplyToPrefab(string prefabName, Sprite sprite, Color tint, Vector3 scale, int sortingOrder)
    {
        string[] guids = AssetDatabase.FindAssets(prefabName + " t:Prefab", new[] { PrefabFolder });
        if (guids == null || guids.Length == 0)
        {
            Debug.LogWarning("Could not find enemy prefab: " + prefabName);
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) return;

        SpriteRenderer sr = prefab.GetComponent<SpriteRenderer>();
        if (sr == null) sr = prefab.AddComponent<SpriteRenderer>();

        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = sortingOrder;
        sr.drawMode = SpriteDrawMode.Simple;

        prefab.transform.localScale = scale;

        EnemyVisualAnimator animator = prefab.GetComponent<EnemyVisualAnimator>();
        if (animator == null) animator = prefab.AddComponent<EnemyVisualAnimator>();

        if (prefabName.Contains("Slime"))
        {
            animator.bobAmount = 0.04f;
            animator.bobSpeed = 6.8f;
            animator.squashAmount = 0.09f;
        }
        else if (prefabName.Contains("Goblin"))
        {
            animator.bobAmount = 0.025f;
            animator.bobSpeed = 8.2f;
            animator.squashAmount = 0.045f;
        }
        else if (prefabName.Contains("Ogre"))
        {
            animator.bobAmount = 0.018f;
            animator.bobSpeed = 4.4f;
            animator.squashAmount = 0.025f;
        }
        else
        {
            animator.bobAmount = 0.015f;
            animator.bobSpeed = 3.8f;
            animator.squashAmount = 0.018f;
        }

        EditorUtility.SetDirty(prefab);
        Debug.Log("Updated enemy prefab visuals: " + prefabName);
    }

    private static Sprite CreateSlimeSprite()
    {
        Texture2D tex = NewTexture("Enemy_Slime_Normal.png");
        Color clear = new Color(0, 0, 0, 0);
        Fill(tex, clear);

        Color body = new Color(0.25f, 0.95f, 0.30f, 1f);
        Color dark = new Color(0.05f, 0.45f, 0.12f, 1f);
        Color light = new Color(0.70f, 1f, 0.55f, 1f);
        Color eye = new Color(0.02f, 0.06f, 0.02f, 1f);

        Ellipse(tex, 32, 33, 25, 21, body);
        Ellipse(tex, 32, 24, 28, 12, dark);
        Ellipse(tex, 24, 42, 8, 5, light);
        Ellipse(tex, 25, 34, 3, 4, eye);
        Ellipse(tex, 39, 34, 3, 4, eye);
        Rect(tex, 28, 25, 9, 2, eye);

        return SaveSprite(tex, "Enemy_Slime_Normal.png");
    }

    private static Sprite CreateGoblinSprite()
    {
        Texture2D tex = NewTexture("Enemy_Goblin_Raider.png");
        Fill(tex, new Color(0,0,0,0));

        Color skin = new Color(0.45f, 0.9f, 0.22f, 1f);
        Color dark = new Color(0.12f, 0.35f, 0.08f, 1f);
        Color cloth = new Color(0.45f, 0.22f, 0.10f, 1f);
        Color eye = new Color(1f, 0.95f, 0.25f, 1f);

        Ellipse(tex, 32, 38, 16, 15, skin);
        Triangle(tex, 16, 38, 29, 45, 29, 33, skin);
        Triangle(tex, 48, 38, 35, 45, 35, 33, skin);
        Ellipse(tex, 32, 20, 13, 15, cloth);
        Rect(tex, 24, 22, 16, 6, dark);
        Rect(tex, 25, 38, 5, 3, eye);
        Rect(tex, 35, 38, 5, 3, eye);
        Rect(tex, 27, 31, 10, 2, dark);
        Rect(tex, 20, 8, 8, 14, skin);
        Rect(tex, 37, 8, 8, 14, skin);

        return SaveSprite(tex, "Enemy_Goblin_Raider.png");
    }

    private static Sprite CreateOgreSprite()
    {
        Texture2D tex = NewTexture("Enemy_Ogre_Brute.png");
        Fill(tex, new Color(0,0,0,0));

        Color skin = new Color(0.62f, 0.72f, 0.65f, 1f);
        Color shadow = new Color(0.28f, 0.34f, 0.31f, 1f);
        Color armor = new Color(0.55f, 0.48f, 0.40f, 1f);
        Color eye = new Color(1f, 0.2f, 0.12f, 1f);

        Ellipse(tex, 32, 38, 21, 18, skin);
        Ellipse(tex, 32, 20, 24, 18, armor);
        Rect(tex, 14, 18, 9, 21, skin);
        Rect(tex, 42, 18, 9, 21, skin);
        Rect(tex, 24, 39, 5, 4, eye);
        Rect(tex, 36, 39, 5, 4, eye);
        Rect(tex, 25, 29, 15, 3, shadow);
        Rect(tex, 23, 52, 7, 8, shadow);
        Rect(tex, 36, 52, 7, 8, shadow);
        Rect(tex, 20, 15, 24, 5, shadow);

        return SaveSprite(tex, "Enemy_Ogre_Brute.png");
    }

    private static Sprite CreateBossSprite()
    {
        Texture2D tex = NewTexture("Enemy_Gruk_Boss.png");
        Fill(tex, new Color(0,0,0,0));

        Color body = new Color(0.75f, 0.18f, 0.80f, 1f);
        Color dark = new Color(0.28f, 0.05f, 0.35f, 1f);
        Color horn = new Color(0.85f, 0.82f, 0.62f, 1f);
        Color eye = new Color(1f, 0.05f, 0.05f, 1f);

        Ellipse(tex, 32, 36, 23, 20, body);
        Ellipse(tex, 32, 17, 27, 18, dark);
        Triangle(tex, 10, 48, 25, 57, 23, 42, horn);
        Triangle(tex, 54, 48, 39, 57, 41, 42, horn);
        Rect(tex, 22, 39, 7, 4, eye);
        Rect(tex, 36, 39, 7, 4, eye);
        Rect(tex, 22, 27, 20, 4, dark);
        Rect(tex, 12, 12, 11, 22, body);
        Rect(tex, 42, 12, 11, 22, body);

        return SaveSprite(tex, "Enemy_Gruk_Boss.png");
    }

    private static Texture2D NewTexture(string name)
    {
        Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        tex.name = name;
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        return tex;
    }

    private static Sprite SaveSprite(Texture2D tex, string filename)
    {
        tex.Apply();
        string path = SpriteFolder + "/" + filename;
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 64;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void Fill(Texture2D tex, Color c)
    {
        for (int y = 0; y < tex.height; y++)
            for (int x = 0; x < tex.width; x++)
                tex.SetPixel(x, y, c);
    }

    private static void Rect(Texture2D tex, int x, int y, int w, int h, Color c)
    {
        for (int yy = y; yy < y + h; yy++)
            for (int xx = x; xx < x + w; xx++)
                SafeSet(tex, xx, yy, c);
    }

    private static void Ellipse(Texture2D tex, int cx, int cy, int rx, int ry, Color c)
    {
        for (int y = cy - ry; y <= cy + ry; y++)
        {
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float dx = (x - cx) / (float)rx;
                float dy = (y - cy) / (float)ry;
                if (dx * dx + dy * dy <= 1f)
                    SafeSet(tex, x, y, c);
            }
        }
    }

    private static void Triangle(Texture2D tex, int x1, int y1, int x2, int y2, int x3, int y3, Color c)
    {
        int minX = Mathf.Min(x1, Mathf.Min(x2, x3));
        int maxX = Mathf.Max(x1, Mathf.Max(x2, x3));
        int minY = Mathf.Min(y1, Mathf.Min(y2, y3));
        int maxY = Mathf.Max(y1, Mathf.Max(y2, y3));

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                if (PointInTriangle(x, y, x1, y1, x2, y2, x3, y3))
                    SafeSet(tex, x, y, c);
            }
        }
    }

    private static bool PointInTriangle(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
    {
        float d1 = Sign(px, py, ax, ay, bx, by);
        float d2 = Sign(px, py, bx, by, cx, cy);
        float d3 = Sign(px, py, cx, cy, ax, ay);
        bool hasNeg = (d1 < 0) || (d2 < 0) || (d3 < 0);
        bool hasPos = (d1 > 0) || (d2 > 0) || (d3 > 0);
        return !(hasNeg && hasPos);
    }

    private static float Sign(float px, float py, float ax, float ay, float bx, float by)
    {
        return (px - bx) * (ay - by) - (ax - bx) * (py - by);
    }

    private static void SafeSet(Texture2D tex, int x, int y, Color c)
    {
        if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
            tex.SetPixel(x, y, c);
    }
}
#endif
