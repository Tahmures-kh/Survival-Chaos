using UnityEngine;

// A real visual "light" for a Built-in Render Pipeline 2D project (this
// project has no URP / Light2D available - see chat for why). Spawns a
// soft, additively-blended radial glow sprite as a child, which visually
// brightens whatever's behind/around it the same way an actual light
// would, plus optional flicker for torches/embers/spell glow.
//
// Usage: add this component to any GameObject (a torch post, a rune
// altar, a projectile, an explosion VFX) and it sets itself up in Awake.
// No manual sprite/material assignment needed.
public class GlowLight : MonoBehaviour
{
    [Header("Look")]
    public Color color = new Color(1f, 0.55f, 0.2f, 0.85f);
    public float radius = 3f;
    public int sortingOrder = 50;

    [Header("Flicker (torches, fire)")]
    public bool flicker = true;
    public float flickerSpeed = 6f;
    public float flickerAmount = 0.15f;

    [Header("Pulse (magic, runes)")]
    public bool pulse = false;
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.2f;

    private SpriteRenderer sr;
    private float baseScale;
    private float seed;

    // Cached procedural sprite shared by every GlowLight of a given
    // resolution, so repeated use (many torches) doesn't generate a new
    // texture per instance.
    private static Sprite sharedGlowSprite;

    void Awake()
    {
        GameObject go = new GameObject("Glow");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = Vector3.zero;

        sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetGlowSprite();
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        // Built-in RP's default additive sprite shader/material - always
        // available, no packages required. Brightens whatever it overlaps
        // instead of just drawing a flat circle on top.
        Shader additive = Shader.Find("Particles/Additive") ?? Shader.Find("Legacy Shaders/Particles/Additive");
        if (additive != null)
            sr.material = new Material(additive);

        baseScale = radius * 2f; // sprite is a unit circle at pixelsPerUnit=size/2
        go.transform.localScale = new Vector3(baseScale, baseScale, 1f);

        seed = Random.Range(0f, 100f);
    }

    void Update()
    {
        if (sr == null) return;

        float scaleMul = 1f;
        float alphaMul = 1f;

        if (flicker)
        {
            float n = Mathf.PerlinNoise(Time.unscaledTime * flickerSpeed, seed);
            alphaMul *= 1f - flickerAmount * 0.5f + n * flickerAmount;
        }

        if (pulse)
        {
            float p = Mathf.Sin((Time.unscaledTime * pulseSpeed) + seed);
            scaleMul *= 1f + p * pulseAmount;
        }

        sr.transform.localScale = new Vector3(baseScale * scaleMul, baseScale * scaleMul, 1f);

        Color c = color;
        c.a *= alphaMul;
        sr.color = c;
    }

    static Sprite GetGlowSprite()
    {
        if (sharedGlowSprite != null) return sharedGlowSprite;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(size / 2f, size / 2f);
        float maxR = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center) / maxR;
                float a = Mathf.Clamp01(1f - d);
                a = a * a; // softer falloff, brighter core
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();

        sharedGlowSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size / 2f);
        sharedGlowSprite.name = "GlowLight_Radial";
        return sharedGlowSprite;
    }
}
