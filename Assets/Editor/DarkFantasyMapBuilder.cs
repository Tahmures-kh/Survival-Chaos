using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Auto-generates a simple dark-fantasy arena for SurvivorChaos.
// Run from Unity's menu: Tools > SurvivorChaos > Build Dark Fantasy Map
// It removes the old placeholder WallBlock / RockBlock / TreeBlock / North Ruins
// objects and builds a fresh ground, boundary, ruin centerpiece and sparse decor
// entirely from code (no external art needed). Everything is undoable (Ctrl+Z)
// and nothing is saved to disk until you save the scene (Ctrl+S).
public static class DarkFantasyMapBuilder
{
    // --- Tunables -----------------------------------------------------
    private const float ArenaSize = 60f;      // playable square, world units
    private const float WallThickness = 2f;
    private const float TileWorldSize = 4f;   // world units covered by one ground tile
    private const int TilePixelSize = 128;
    private const int Seed = 1337;

    private static readonly Color StoneBase = new Color(0.086f, 0.078f, 0.098f);
    private static readonly Color StoneFleck = new Color(0.16f, 0.14f, 0.19f);
    private static readonly Color StoneCrack = new Color(0.02f, 0.02f, 0.03f);
    private static readonly Color WallColor = new Color(0.05f, 0.045f, 0.06f);
    private static readonly Color RuneGlow = new Color(0.55f, 0.25f, 0.85f);

    [MenuItem("Tools/SurvivorChaos/Build Dark Fantasy Map")]
    public static void BuildMap()
    {
        Random.InitState(Seed);

        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Build Dark Fantasy Map");

        ClearOldProps();

        GameObject root = new GameObject("DarkFantasyMap");
        Undo.RegisterCreatedObjectUndo(root, "Build Dark Fantasy Map");

        BuildGround(root.transform);
        BuildBoundary(root.transform);
        BuildFog(root.transform);
        BuildRuin(root.transform);
        BuildDecor(root.transform);
        BuildTorches(root.transform);
        CenterPlayer();
        MoodCamera();

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Dark fantasy map built. Press Ctrl+S to save the scene. (Ctrl+Z undoes everything.)");
    }

    // --- Cleanup --------------------------------------------------------

    private static void ClearOldProps()
    {
        string[] prefixes = { "WallBlock", "RockBlock", "TreeBlock", "North Ruins", "DarkFantasyMap" };
        GameObject[] all = Object.FindObjectsOfType<GameObject>(true);

        foreach (var go in all)
        {
            if (go == null || go.transform.parent != null) continue; // only root-level world objects

            foreach (var prefix in prefixes)
            {
                if (go.name == prefix || go.name.StartsWith(prefix + " ("))
                {
                    Undo.DestroyObjectImmediate(go);
                    break;
                }
            }
        }
    }

    // --- Ground -----------------------------------------------------------

    private static void BuildGround(Transform parent)
    {
        Sprite sprite = CreateGroundTileSprite();

        GameObject go = new GameObject("Ground");
        go.transform.SetParent(parent);
        go.transform.position = Vector3.zero;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(ArenaSize, ArenaSize);
        sr.sortingOrder = -100;
    }

    private static Sprite CreateGroundTileSprite()
    {
        Texture2D tex = new Texture2D(TilePixelSize, TilePixelSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < TilePixelSize; y++)
        {
            for (int x = 0; x < TilePixelSize; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.06f, y * 0.06f);
                Color c = Color.Lerp(StoneBase, StoneFleck, n * 0.5f);

                float crackNoise = Mathf.PerlinNoise(x * 0.14f + 91.7f, y * 0.14f + 91.7f);
                if (crackNoise > 0.8f)
                    c = Color.Lerp(c, StoneCrack, (crackNoise - 0.8f) * 5f);

                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();

        Sprite sprite = Sprite.Create(
            tex,
            new Rect(0, 0, TilePixelSize, TilePixelSize),
            new Vector2(0.5f, 0.5f),
            TilePixelSize / TileWorldSize
        );
        sprite.name = "GroundTile_DarkFantasy";
        return sprite;
    }

    // --- Boundary walls ---------------------------------------------------

    private static void BuildBoundary(Transform parent)
    {
        Sprite wallSprite = CreateWallTileSprite();
        float half = ArenaSize / 2f;
        float span = ArenaSize + WallThickness * 2f;

        CreateWallSegment(parent, wallSprite, "Boundary_North", new Vector3(0, half + WallThickness / 2f, 0), new Vector2(span, WallThickness));
        CreateWallSegment(parent, wallSprite, "Boundary_South", new Vector3(0, -half - WallThickness / 2f, 0), new Vector2(span, WallThickness));
        CreateWallSegment(parent, wallSprite, "Boundary_East", new Vector3(half + WallThickness / 2f, 0, 0), new Vector2(WallThickness, span));
        CreateWallSegment(parent, wallSprite, "Boundary_West", new Vector3(-half - WallThickness / 2f, 0, 0), new Vector2(WallThickness, span));
    }

    private static void CreateWallSegment(Transform parent, Sprite sprite, string name, Vector3 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.sortingOrder = 20;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    private static Sprite CreateWallTileSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.2f, y * 0.2f);
                Color c = Color.Lerp(WallColor, StoneFleck * 0.6f, n * 0.35f);
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size / TileWorldSize);
        sprite.name = "WallTile_DarkFantasy";
        return sprite;
    }

    // --- Fog / vignette near the edges -------------------------------------

    private static void BuildFog(Transform parent)
    {
        float half = ArenaSize / 2f;
        float fogDepth = 10f;
        Sprite fogSprite = CreateFogGradientSprite();

        CreateFogStrip(parent, fogSprite, "Fog_North", new Vector3(0, half - fogDepth / 2f, 0), new Vector2(ArenaSize, fogDepth), 0f);
        CreateFogStrip(parent, fogSprite, "Fog_South", new Vector3(0, -half + fogDepth / 2f, 0), new Vector2(ArenaSize, fogDepth), 180f);
        CreateFogStrip(parent, fogSprite, "Fog_East", new Vector3(half - fogDepth / 2f, 0, 0), new Vector2(ArenaSize, fogDepth), -90f);
        CreateFogStrip(parent, fogSprite, "Fog_West", new Vector3(-half + fogDepth / 2f, 0, 0), new Vector2(ArenaSize, fogDepth), 90f);
    }

    private static void CreateFogStrip(Transform parent, Sprite sprite, string name, Vector3 pos, Vector2 size, float rotZ)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0, 0, rotZ);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = size;
        sr.sortingOrder = -5; // above ground, below player/enemies
    }

    private static Sprite CreateFogGradientSprite()
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < size; y++)
        {
            // y=0 (bottom, outer edge) fully dark, y=size-1 (top, inner edge) transparent
            float t = (float)y / (size - 1);
            float alpha = Mathf.Lerp(0.65f, 0f, t);
            Color c = new Color(0.01f, 0.01f, 0.02f, alpha);
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, c);
        }
        tex.Apply();

        // border sizes let SpriteDrawMode.Sliced stretch the strip without distorting the gradient
        Sprite sprite = Sprite.Create(
            tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0f), 100f,
            0, SpriteMeshType.FullRect, new Vector4(4, 4, 4, 4)
        );
        sprite.name = "FogGradient_DarkFantasy";
        return sprite;
    }

    // --- Ruin centerpiece ---------------------------------------------------

    private static void BuildRuin(Transform parent)
    {
        Sprite ruinSprite = CreateBlobSprite(96, 6.5f, new Color(0.07f, 0.065f, 0.08f), 0.55f, 5001, true);

        GameObject go = new GameObject("Ruin_Altar");
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(0f, 9f, 0f); // north of player spawn, near boss spawn point

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ruinSprite;
        sr.sortingOrder = -1;

        GlowLight glow = go.AddComponent<GlowLight>();
        glow.color = new Color(0.55f, 0.25f, 0.85f, 0.55f);
        glow.radius = 4.5f;
        glow.flicker = false;
        glow.pulse = true;
        glow.pulseSpeed = 1.4f;
        glow.pulseAmount = 0.12f;
        glow.sortingOrder = -1;
    }

    // --- Torches (real additive glow lighting - see GlowLight.cs) ---

    private static void BuildTorches(Transform parent)
    {
        float half = ArenaSize / 2f;
        float inset = 5f; // pull torches in from the wall so they read clearly against it

        Vector3[] positions =
        {
            new Vector3(-half + inset, -half + inset, 0f),
            new Vector3(half - inset, -half + inset, 0f),
            new Vector3(-half + inset, half - inset, 0f),
            new Vector3(half - inset, half - inset, 0f),
            new Vector3(0f, -half + inset, 0f),
            new Vector3(0f, half - inset, 0f),
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject post = new GameObject("Torch_" + i);
            post.transform.SetParent(parent);
            post.transform.position = positions[i];

            Sprite postSprite = CreateBlobSprite(24, 1.4f, new Color(0.06f, 0.05f, 0.06f), 0.2f, 7000 + i, false);
            SpriteRenderer postSr = post.AddComponent<SpriteRenderer>();
            postSr.sprite = postSprite;
            postSr.sortingOrder = 5;

            GameObject flame = new GameObject("Flame");
            flame.transform.SetParent(post.transform, false);
            flame.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            SpriteRenderer flameSr = flame.AddComponent<SpriteRenderer>();
            flameSr.sprite = CreateBlobSprite(16, 0.6f, new Color(1f, 0.55f, 0.15f), 0.5f, 8000 + i, false);
            flameSr.sortingOrder = 6;

            GlowLight glow = flame.AddComponent<GlowLight>();
            glow.color = new Color(1f, 0.5f, 0.15f, 0.8f);
            glow.radius = 3.5f;
            glow.flicker = true;
            glow.flickerSpeed = Random.Range(5f, 8f);
            glow.flickerAmount = 0.25f;
            glow.sortingOrder = 4;
        }
    }

    // --- Sparse atmospheric decor (no colliders, kept away from the open play area) ---

    private static void BuildDecor(Transform parent)
    {
        float innerRadius = 20f;
        float outerRadius = 27f;
        int count = 12;

        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i + Random.Range(-12f, 12f);
            float radius = Random.Range(innerRadius, outerRadius);
            Vector3 pos = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * radius,
                Mathf.Sin(angle * Mathf.Deg2Rad) * radius,
                0f
            );

            bool isRock = i % 2 == 0;
            Color tint = isRock ? new Color(0.10f, 0.09f, 0.11f) : new Color(0.12f, 0.08f, 0.07f);
            float worldSize = Random.Range(2.2f, 3.6f);

            Sprite decorSprite = CreateBlobSprite(48, worldSize, tint, isRock ? 0.4f : 0.75f, 6000 + i, false);

            GameObject go = new GameObject((isRock ? "Decor_Rock_" : "Decor_Withered_") + i);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = decorSprite;
            sr.sortingOrder = -2;
        }
    }

    // Procedural jagged silhouette: radius-per-angle noise carves an irregular blob,
    // with an optional glowing rune ring for the ruin centerpiece.
    private static Sprite CreateBlobSprite(int pixelSize, float worldSize, Color color, float jaggedness, int seedOffset, bool withRune)
    {
        Texture2D tex = new Texture2D(pixelSize, pixelSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color clear = new Color(0, 0, 0, 0);
        Vector2 center = new Vector2(pixelSize / 2f, pixelSize / 2f);
        float maxR = pixelSize / 2f * 0.9f;

        for (int y = 0; y < pixelSize; y++)
        {
            for (int x = 0; x < pixelSize; x++)
            {
                Vector2 p = new Vector2(x, y) - center;
                float dist = p.magnitude;
                float angle = Mathf.Atan2(p.y, p.x);

                float noise = Mathf.PerlinNoise(
                    Mathf.Cos(angle) * 2f + seedOffset,
                    Mathf.Sin(angle) * 2f + seedOffset
                );
                float shapeR = maxR * (1f - jaggedness * 0.5f + noise * jaggedness);

                if (dist <= shapeR)
                {
                    float shade = Mathf.PerlinNoise(x * 0.1f + seedOffset, y * 0.1f + seedOffset);
                    Color c = Color.Lerp(color * 0.7f, color * 1.3f, shade);
                    c.a = 1f;

                    if (withRune)
                    {
                        float ringDist = Mathf.Abs(dist - shapeR * 0.45f);
                        if (ringDist < 2.5f)
                            c = Color.Lerp(c, RuneGlow, 0.8f);
                    }

                    tex.SetPixel(x, y, c);
                }
                else
                {
                    tex.SetPixel(x, y, clear);
                }
            }
        }
        tex.Apply();

        Sprite sprite = Sprite.Create(
            tex, new Rect(0, 0, pixelSize, pixelSize), new Vector2(0.5f, 0.5f), pixelSize / worldSize
        );
        sprite.name = "Blob_" + seedOffset;
        return sprite;
    }

    // --- Player / camera ------------------------------------------------

    private static void CenterPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Undo.RecordObject(player.transform, "Center Player");
            Vector3 pos = player.transform.position;
            player.transform.position = new Vector3(0f, 0f, pos.z);
        }
    }

    private static void MoodCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Undo.RecordObject(cam, "Dark Fantasy Camera Mood");
        if (cam.clearFlags == CameraClearFlags.SolidColor || cam.clearFlags == CameraClearFlags.Skybox)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.035f, 0.03f, 0.045f, cam.backgroundColor.a);
        }
    }
}
