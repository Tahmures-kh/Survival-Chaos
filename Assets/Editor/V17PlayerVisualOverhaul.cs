using UnityEditor;
using UnityEngine;
using System.IO;

public static class V17PlayerVisualOverhaul
{
    private const string SpriteFolder = "Assets/Sprites/Generated";
    private const string PlayerSpritePath = SpriteFolder + "/PlayerHero_Knight.png";

    [MenuItem("Survivor Chaos/V17 Apply Player Visual Overhaul")]
    public static void Apply()
    {
        EnsureFolder("Assets/Sprites");
        EnsureFolder(SpriteFolder);

        CreatePlayerSprite(PlayerSpritePath);
        AssetDatabase.Refresh();

        Sprite playerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlayerSpritePath);
        if (playerSprite == null)
        {
            Debug.LogError("V17 failed: Player sprite was not created or imported correctly.");
            return;
        }

        ApplyToScenePlayer(playerSprite);
        ApplyToPrefabIfExists(playerSprite, "Assets/Prefabs/Player.prefab");
        ApplyToPrefabIfExists(playerSprite, "Assets/Prefabs/Player/Player.prefab");

        AssetDatabase.SaveAssets();
        Debug.Log("V17 Player Visual Overhaul applied. Player should no longer be a plain white square.");
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static void SetupTextureImporter(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
    }

    private static void CreatePlayerSprite(string path)
    {
        Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        Color clear = new Color(0f, 0f, 0f, 0f);
        Color[] pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;
        tex.SetPixels(pixels);

        Color outline = new Color(0.05f, 0.07f, 0.10f, 1f);
        Color armorDark = new Color(0.20f, 0.24f, 0.28f, 1f);
        Color armor = new Color(0.55f, 0.65f, 0.72f, 1f);
        Color armorLight = new Color(0.82f, 0.90f, 0.95f, 1f);
        Color face = new Color(0.95f, 0.72f, 0.50f, 1f);
        Color red = new Color(0.75f, 0.12f, 0.10f, 1f);
        Color sword = new Color(0.88f, 0.92f, 0.95f, 1f);
        Color gold = new Color(0.95f, 0.70f, 0.12f, 1f);

        // shadow
        FillEllipse(tex, 32, 10, 17, 5, new Color(0f, 0f, 0f, 0.35f));

        // sword behind body
        FillRect(tex, 47, 18, 51, 47, outline);
        FillRect(tex, 48, 20, 50, 46, sword);
        FillRect(tex, 45, 42, 53, 45, outline);
        FillRect(tex, 46, 43, 52, 44, gold);

        // legs
        FillRect(tex, 23, 10, 29, 23, outline);
        FillRect(tex, 35, 10, 41, 23, outline);
        FillRect(tex, 24, 11, 28, 23, armorDark);
        FillRect(tex, 36, 11, 40, 23, armorDark);

        // cape
        FillRect(tex, 18, 18, 46, 45, outline);
        FillRect(tex, 20, 19, 44, 43, red);
        FillRect(tex, 22, 19, 42, 24, new Color(0.55f, 0.05f, 0.05f, 1f));

        // body armor
        FillRect(tex, 21, 20, 43, 42, outline);
        FillRect(tex, 23, 22, 41, 40, armor);
        FillRect(tex, 26, 28, 38, 39, armorLight);
        FillRect(tex, 29, 22, 35, 40, armorDark);
        FillRect(tex, 30, 23, 34, 38, armor);

        // shoulders
        FillRect(tex, 15, 29, 24, 39, outline);
        FillRect(tex, 40, 29, 49, 39, outline);
        FillRect(tex, 16, 31, 24, 38, armorDark);
        FillRect(tex, 40, 31, 48, 38, armorDark);

        // head/helmet
        FillRect(tex, 23, 41, 41, 56, outline);
        FillRect(tex, 25, 42, 39, 54, armorDark);
        FillRect(tex, 27, 40, 37, 48, face);
        FillRect(tex, 24, 51, 40, 56, armorLight);
        FillRect(tex, 30, 50, 34, 58, gold);
        FillRect(tex, 21, 47, 26, 53, armorLight);
        FillRect(tex, 38, 47, 43, 53, armorLight);

        // eyes
        FillRect(tex, 28, 45, 29, 46, outline);
        FillRect(tex, 35, 45, 36, 46, outline);

        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        SetupTextureImporter(path);
    }

    private static void ApplyToScenePlayer(Sprite playerSprite)
    {
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogWarning("V17: No scene object named Player found. Prefab only will be updated if it exists.");
            return;
        }

        ApplyToObject(player, playerSprite);
        EditorUtility.SetDirty(player);
    }

    private static void ApplyToPrefabIfExists(Sprite playerSprite, string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) return;

        ApplyToObject(prefab, playerSprite);
        EditorUtility.SetDirty(prefab);
    }

    private static void ApplyToObject(GameObject obj, Sprite sprite)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.AddComponent<SpriteRenderer>();

        sr.sprite = sprite;
        sr.color = Color.white;
        sr.sortingOrder = 5;

        PlayerVisualPolish polish = obj.GetComponent<PlayerVisualPolish>();
        if (polish == null) polish = obj.AddComponent<PlayerVisualPolish>();

        obj.transform.localScale = Vector3.one;
    }

    private static void FillRect(Texture2D tex, int x0, int y0, int x1, int y1, Color color)
    {
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
                    tex.SetPixel(x, y, color);
            }
        }
    }

    private static void FillEllipse(Texture2D tex, int cx, int cy, int rx, int ry, Color color)
    {
        for (int y = cy - ry; y <= cy + ry; y++)
        {
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float dx = (x - cx) / (float)rx;
                float dy = (y - cy) / (float)ry;
                if (dx * dx + dy * dy <= 1f && x >= 0 && x < tex.width && y >= 0 && y < tex.height)
                    tex.SetPixel(x, y, color);
            }
        }
    }
}
