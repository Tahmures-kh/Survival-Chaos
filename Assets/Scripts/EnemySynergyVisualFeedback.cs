using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySynergyVisualFeedback : MonoBehaviour
{
    public enum VisualTheme
    {
        Fire,
        Frost,
        Lightning,
        Nature,
        Blood,
        Shadow,
        Gold,
        White
    }

    private SpriteRenderer enemyRenderer;
    private Color originalColor;
    private Coroutine colorRoutine;

    private static Sprite circleSprite;
    private static Sprite ringSprite;
    private static Sprite diamondSprite;
    private static Sprite squareSprite;
    private static Sprite triangleSprite;
    private static Material spriteMaterial;

    void Awake()
    {
        enemyRenderer = GetComponent<SpriteRenderer>();
        if (enemyRenderer != null)
            originalColor = enemyRenderer.color;
    }

    public static EnemySynergyVisualFeedback GetOrAdd(GameObject target)
    {
        if (target == null) return null;
        EnemySynergyVisualFeedback feedback = target.GetComponent<EnemySynergyVisualFeedback>();
        if (feedback == null) feedback = target.AddComponent<EnemySynergyVisualFeedback>();
        return feedback;
    }

    public static void PulseEnemy(GameObject target, VisualTheme theme, float duration = 0.18f, float strength = 1f)
    {
        EnemySynergyVisualFeedback feedback = GetOrAdd(target);
        if (feedback == null) return;
        feedback.PlayPulse(theme, duration, strength);
    }

    public static void AttachStatusEffect(GameObject target, EnemyStatusVisuals.StatusType type, float duration)
    {
        if (target == null) return;

        RuntimeStatusVFX vfx = target.GetComponent<RuntimeStatusVFX>();
        if (vfx == null) vfx = target.AddComponent<RuntimeStatusVFX>();
        vfx.Show(type, duration);
    }

    public static void DetachStatusEffect(GameObject target, EnemyStatusVisuals.StatusType type)
    {
        if (target == null) return;
        RuntimeStatusVFX vfx = target.GetComponent<RuntimeStatusVFX>();
        if (vfx != null) vfx.Hide(type);
    }

    public static void SpawnFloatingLabel(Vector3 position, string text, VisualTheme theme, float size = 0.34f, float duration = 0.75f)
    {
        // V17: floating combat/status words are disabled for cleaner game-feel.
        // The method stays here so older scripts can still call it safely,
        // but it no longer spawns TextMesh objects like BURN, BLEED, SHOCK, ROOT, IGNITE, etc.
        return;
    }

    public static void SpawnRing(Vector3 position, float radius, VisualTheme theme, float duration = 0.45f, bool filledCore = true)
    {
        GameObject obj = new GameObject("Synergy BIG Ring - " + theme);
        obj.transform.position = position;
        SynergyRingVisual ring = obj.AddComponent<SynergyRingVisual>();
        ring.Setup(radius, duration, GetColor(theme, 0.95f), GetColor(theme, filledCore ? 0.28f : 0.06f));
    }

    public static void SpawnFlashDisc(Vector3 position, float radius, VisualTheme theme, float duration = 0.16f)
    {
        GameObject obj = new GameObject("Synergy Flash Disc - " + theme);
        obj.transform.position = position;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = GetCircleSprite();
        sr.material = GetSpriteMaterial();
        sr.sortingOrder = 1150;
        sr.color = GetColor(theme, 0.45f);
        obj.transform.localScale = Vector3.one * radius * 2f;
        FadeAndDestroy fade = obj.AddComponent<FadeAndDestroy>();
        fade.Setup(sr, duration, true);
    }

    public static void SpawnLightningStrike(Vector3 position, float duration = 0.26f)
    {
        GameObject obj = new GameObject("REAL Lightning Strike");
        obj.transform.position = position;
        SynergyLightningStrike strike = obj.AddComponent<SynergyLightningStrike>();
        strike.Setup(duration);
    }

    public static void SpawnRootVines(Vector3 position, float duration = 0.75f)
    {
        SpawnRing(position, 1.1f, VisualTheme.Nature, duration, false);
        SpawnFlashDisc(position, 0.75f, VisualTheme.Nature, 0.18f);

        for (int i = 0; i < 10; i++)
        {
            float angle = i * 36f + Random.Range(-8f, 8f);
            SpawnLineBurst(position, angle, Random.Range(0.55f, 1.1f), VisualTheme.Nature, 0.08f, duration, true);
        }
    }

    public static void SpawnFrostShatter(Vector3 position)
    {
        SpawnFloatingLabel(position, "SHATTER", VisualTheme.Frost, 0.34f, 0.65f);
        SpawnRing(position, 1.35f, VisualTheme.Frost, 0.42f, false);
        SpawnFlashDisc(position, 0.9f, VisualTheme.Frost, 0.16f);

        for (int i = 0; i < 18; i++)
        {
            float angle = Random.Range(0f, 360f);
            SpawnShard(position, angle, VisualTheme.Frost, Random.Range(0.14f, 0.25f), Random.Range(2.0f, 4.0f), 0.45f);
        }
    }

    public static void SpawnBloodHeal(Vector3 position, int amount)
    {
        SpawnFloatingLabel(position + Vector3.up * 0.25f, "+" + amount, VisualTheme.Blood, 0.34f, 0.75f);
        SpawnRing(position, 0.95f, VisualTheme.Blood, 0.42f, false);
        SpawnFlashDisc(position, 0.65f, VisualTheme.Blood, 0.18f);
    }

    public static void SpawnExecution(Vector3 position)
    {
        SpawnFloatingLabel(position, "EXECUTE", VisualTheme.Shadow, 0.36f, 0.75f);
        SpawnRing(position, 1.45f, VisualTheme.Shadow, 0.42f, false);
        SpawnFlashDisc(position, 1.1f, VisualTheme.Shadow, 0.16f);

        for (int i = 0; i < 14; i++)
        {
            float angle = i * (360f / 14f);
            SpawnLineBurst(position, angle, 1.15f, VisualTheme.Shadow, 0.09f, 0.32f, false);
        }
    }

    public static void SpawnShard(Vector3 position, float angle, VisualTheme theme, float scale, float speed, float duration)
    {
        GameObject shard = new GameObject("REAL Synergy Shard - " + theme);
        shard.transform.position = position;
        shard.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        shard.transform.localScale = new Vector3(scale, scale * 2.8f, 1f);

        SpriteRenderer sr = shard.AddComponent<SpriteRenderer>();
        sr.sprite = GetDiamondSprite();
        sr.material = GetSpriteMaterial();
        sr.color = GetColor(theme, 1f);
        sr.sortingOrder = 1180;

        float rad = angle * Mathf.Deg2Rad;
        Vector3 velocity = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * speed;
        SynergyParticleMover mover = shard.AddComponent<SynergyParticleMover>();
        mover.Setup(velocity, duration, sr.color);
    }

    public static void SpawnLineBurst(Vector3 position, float angle, float length, VisualTheme theme, float width, float duration, bool jagged)
    {
        GameObject obj = new GameObject("REAL Synergy Line Burst - " + theme);
        obj.transform.position = position;
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.material = GetSpriteMaterial();
        line.useWorldSpace = true;
        line.positionCount = jagged ? 4 : 2;
        line.startWidth = width;
        line.endWidth = width * 0.35f;
        line.sortingOrder = 1190;
        Color c = GetColor(theme, 1f);
        line.startColor = c;
        line.endColor = GetColor(theme, 0.25f);

        float rad = angle * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
        Vector3 side = new Vector3(-dir.y, dir.x, 0f);
        Vector3 start = position + dir * 0.1f;
        Vector3 end = position + dir * length;

        if (!jagged)
        {
            line.SetPosition(0, start);
            line.SetPosition(1, end);
        }
        else
        {
            line.SetPosition(0, start);
            line.SetPosition(1, Vector3.Lerp(start, end, 0.33f) + side * Random.Range(-0.12f, 0.12f));
            line.SetPosition(2, Vector3.Lerp(start, end, 0.66f) + side * Random.Range(-0.12f, 0.12f));
            line.SetPosition(3, end);
        }

        LineFadeAndDestroy fade = obj.AddComponent<LineFadeAndDestroy>();
        fade.Setup(line, duration, c);
    }

    public void PlayPulse(VisualTheme theme, float duration, float strength)
    {
        if (enemyRenderer == null) enemyRenderer = GetComponent<SpriteRenderer>();
        if (enemyRenderer == null) return;

        if (colorRoutine != null) StopCoroutine(colorRoutine);
        colorRoutine = StartCoroutine(PulseRoutine(theme, duration, strength));
    }

    IEnumerator PulseRoutine(VisualTheme theme, float duration, float strength)
    {
        Color target = GetColor(theme, 1f);
        duration = Mathf.Max(0.05f, duration);

        float half = duration * 0.5f;
        float elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            enemyRenderer.color = Color.Lerp(originalColor, target, Mathf.Clamp01(elapsed / half) * strength);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            enemyRenderer.color = Color.Lerp(target, originalColor, Mathf.Clamp01(elapsed / half));
            yield return null;
        }

        enemyRenderer.color = originalColor;
        colorRoutine = null;
    }

    public static Color GetColor(VisualTheme theme, float alpha)
    {
        switch (theme)
        {
            case VisualTheme.Fire: return new Color(1f, 0.22f, 0.02f, alpha);
            case VisualTheme.Frost: return new Color(0.20f, 0.88f, 1f, alpha);
            case VisualTheme.Lightning: return new Color(1f, 0.95f, 0.05f, alpha);
            case VisualTheme.Nature: return new Color(0.05f, 0.95f, 0.20f, alpha);
            case VisualTheme.Blood: return new Color(1f, 0.02f, 0.05f, alpha);
            case VisualTheme.Shadow: return new Color(0.50f, 0.08f, 1f, alpha);
            case VisualTheme.Gold: return new Color(1f, 0.70f, 0.05f, alpha);
            default: return new Color(1f, 1f, 1f, alpha);
        }
    }

    public static Material GetSpriteMaterial()
    {
        if (spriteMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
            if (shader == null) shader = Shader.Find("Unlit/Transparent");
            spriteMaterial = new Material(shader);
        }
        return spriteMaterial;
    }

    public static Sprite GetCircleSprite()
    {
        if (circleSprite == null) circleSprite = CreateCircleSprite(128, true, 0);
        return circleSprite;
    }

    public static Sprite GetRingSprite()
    {
        if (ringSprite == null) ringSprite = CreateCircleSprite(128, false, 8);
        return ringSprite;
    }

    public static Sprite GetDiamondSprite()
    {
        if (diamondSprite == null) diamondSprite = CreateDiamondSprite(48);
        return diamondSprite;
    }

    public static Sprite GetSquareSprite()
    {
        if (squareSprite == null) squareSprite = CreateSquareSprite(32);
        return squareSprite;
    }

    public static Sprite GetTriangleSprite()
    {
        if (triangleSprite == null) triangleSprite = CreateTriangleSprite(48);
        return triangleSprite;
    }

    public static Sprite CreateCircleSprite(int size, bool filled, int ringThickness)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Bilinear;
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float outer = size * 0.47f;
        float inner = Mathf.Max(0f, outer - Mathf.Max(1, ringThickness));

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                bool draw = filled ? d <= outer : d <= outer && d >= inner;
                texture.SetPixel(x, y, draw ? Color.white : Color.clear);
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    public static Sprite CreateDiamondSprite(int size)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Point;
        float center = (size - 1) * 0.5f;
        float radius = size * 0.44f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float manhattan = Mathf.Abs(x - center) + Mathf.Abs(y - center);
                texture.SetPixel(x, y, manhattan <= radius ? Color.white : Color.clear);
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static Sprite CreateSquareSprite(int size)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Point;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                texture.SetPixel(x, y, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static Sprite CreateTriangleSprite(int size)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Point;
        for (int y = 0; y < size; y++)
        {
            float halfWidth = Mathf.Lerp(0f, size * 0.45f, y / (float)(size - 1));
            float cx = (size - 1) * 0.5f;
            for (int x = 0; x < size; x++)
            {
                bool draw = Mathf.Abs(x - cx) <= halfWidth;
                texture.SetPixel(x, y, draw ? Color.white : Color.clear);
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

public class RuntimeStatusVFX : MonoBehaviour
{
    private readonly Dictionary<EnemyStatusVisuals.StatusType, GameObject> active = new Dictionary<EnemyStatusVisuals.StatusType, GameObject>();
    private readonly Dictionary<EnemyStatusVisuals.StatusType, float> endTimes = new Dictionary<EnemyStatusVisuals.StatusType, float>();

    public void Show(EnemyStatusVisuals.StatusType type, float duration)
    {
        endTimes[type] = Time.time + Mathf.Max(0.1f, duration);

        if (active.ContainsKey(type) && active[type] != null)
            return;

        GameObject root = new GameObject("REAL Status VFX - " + type);
        root.transform.SetParent(transform, false);
        root.transform.localPosition = Vector3.zero;
        root.transform.localScale = Vector3.one;

        switch (type)
        {
            case EnemyStatusVisuals.StatusType.Burn:
                root.AddComponent<BurnStatusLoop>();
                break;
            case EnemyStatusVisuals.StatusType.Bleed:
                root.AddComponent<BleedStatusLoop>();
                break;
            case EnemyStatusVisuals.StatusType.Shock:
                root.AddComponent<ShockStatusLoop>();
                break;
            case EnemyStatusVisuals.StatusType.Freeze:
                root.AddComponent<FreezeStatusLoop>();
                break;
            case EnemyStatusVisuals.StatusType.Root:
                root.AddComponent<RootStatusLoop>();
                break;
        }

        active[type] = root;
    }

    public void Hide(EnemyStatusVisuals.StatusType type)
    {
        if (active.TryGetValue(type, out GameObject obj) && obj != null)
            Destroy(obj);
        active.Remove(type);
        endTimes.Remove(type);
    }

    void Update()
    {
        List<EnemyStatusVisuals.StatusType> expired = null;
        foreach (KeyValuePair<EnemyStatusVisuals.StatusType, float> pair in endTimes)
        {
            if (Time.time >= pair.Value)
            {
                if (expired == null) expired = new List<EnemyStatusVisuals.StatusType>();
                expired.Add(pair.Key);
            }
        }

        if (expired == null) return;
        for (int i = 0; i < expired.Count; i++) Hide(expired[i]);
    }
}

public class BurnStatusLoop : MonoBehaviour
{
    private readonly List<SpriteRenderer> flames = new List<SpriteRenderer>();

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject f = new GameObject("Flame");
            f.transform.SetParent(transform, false);
            SpriteRenderer sr = f.AddComponent<SpriteRenderer>();
            sr.sprite = EnemySynergyVisualFeedback.GetTriangleSprite();
            sr.material = EnemySynergyVisualFeedback.GetSpriteMaterial();
            sr.sortingOrder = 1160;
            sr.color = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Fire, 0.95f);
            flames.Add(sr);
        }
    }

    void Update()
    {
        for (int i = 0; i < flames.Count; i++)
        {
            if (flames[i] == null) continue;
            float t = Time.time * 9f + i * 1.7f;
            float x = Mathf.Sin(t * 0.7f) * 0.22f + (i - 2) * 0.09f;
            float y = 0.10f + Mathf.Abs(Mathf.Sin(t)) * 0.42f;
            flames[i].transform.localPosition = new Vector3(x, y, 0f);
            flames[i].transform.localScale = Vector3.one * (0.22f + Mathf.Sin(t) * 0.04f);
            flames[i].transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t) * 18f);
        }
    }
}

public class BleedStatusLoop : MonoBehaviour
{
    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = 0.12f;

        GameObject drop = new GameObject("Blood Drop");
        drop.transform.SetParent(transform, false);
        drop.transform.localPosition = new Vector3(Random.Range(-0.28f, 0.28f), Random.Range(0.1f, 0.45f), 0f);
        drop.transform.localScale = Vector3.one * Random.Range(0.10f, 0.18f);
        SpriteRenderer sr = drop.AddComponent<SpriteRenderer>();
        sr.sprite = EnemySynergyVisualFeedback.GetCircleSprite();
        sr.material = EnemySynergyVisualFeedback.GetSpriteMaterial();
        sr.sortingOrder = 1165;
        sr.color = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Blood, 0.95f);
        SynergyParticleMover mover = drop.AddComponent<SynergyParticleMover>();
        mover.Setup(new Vector3(Random.Range(-0.15f, 0.15f), -0.75f, 0f), 0.45f, sr.color);
    }
}

public class ShockStatusLoop : MonoBehaviour
{
    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = 0.075f;

        Vector3 center = transform.position + new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(0.05f, 0.45f), 0f);
        float angle = Random.Range(0f, 360f);
        EnemySynergyVisualFeedback.SpawnLineBurst(center, angle, Random.Range(0.45f, 0.85f), EnemySynergyVisualFeedback.VisualTheme.Lightning, 0.045f, 0.10f, true);
    }
}

public class FreezeStatusLoop : MonoBehaviour
{
    private SpriteRenderer shell;
    private float timer;

    void Start()
    {
        GameObject s = new GameObject("Ice Shell");
        s.transform.SetParent(transform, false);
        s.transform.localPosition = Vector3.zero;
        s.transform.localScale = Vector3.one * 1.05f;
        shell = s.AddComponent<SpriteRenderer>();
        shell.sprite = EnemySynergyVisualFeedback.GetCircleSprite();
        shell.material = EnemySynergyVisualFeedback.GetSpriteMaterial();
        shell.sortingOrder = 1155;
        shell.color = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Frost, 0.25f);
    }

    void Update()
    {
        if (shell != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 12f) * 0.05f;
            shell.transform.localScale = Vector3.one * 1.05f * pulse;
        }

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = 0.18f;

        Vector3 pos = transform.position + new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0f, 0.55f), 0f);
        EnemySynergyVisualFeedback.SpawnShard(pos, Random.Range(0f, 360f), EnemySynergyVisualFeedback.VisualTheme.Frost, 0.10f, 0.35f, 0.35f);
    }
}

public class RootStatusLoop : MonoBehaviour
{
    private readonly List<LineRenderer> vines = new List<LineRenderer>();

    void Start()
    {
        for (int i = 0; i < 6; i++)
        {
            GameObject v = new GameObject("Root Vine");
            v.transform.SetParent(transform, false);
            LineRenderer line = v.AddComponent<LineRenderer>();
            line.material = EnemySynergyVisualFeedback.GetSpriteMaterial();
            line.useWorldSpace = false;
            line.positionCount = 3;
            line.startWidth = 0.055f;
            line.endWidth = 0.025f;
            line.sortingOrder = 1160;
            Color c = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Nature, 0.95f);
            line.startColor = c;
            line.endColor = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Nature, 0.45f);
            vines.Add(line);
        }
    }

    void Update()
    {
        for (int i = 0; i < vines.Count; i++)
        {
            if (vines[i] == null) continue;
            float angle = i * 60f + Mathf.Sin(Time.time * 4f + i) * 8f;
            float rad = angle * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            Vector3 start = dir * 0.48f + Vector3.down * 0.15f;
            Vector3 mid = dir * 0.20f + Vector3.up * (0.12f + Mathf.Sin(Time.time * 5f + i) * 0.04f);
            Vector3 end = Vector3.up * 0.45f + dir * 0.08f;
            vines[i].SetPosition(0, start);
            vines[i].SetPosition(1, mid);
            vines[i].SetPosition(2, end);
        }
    }
}

public class SynergyRingVisual : MonoBehaviour
{
    private float duration;
    private float startDuration;
    private float radius;
    private Color ringColor;
    private Color coreColor;
    private SpriteRenderer ringRenderer;
    private SpriteRenderer coreRenderer;

    public void Setup(float newRadius, float newDuration, Color newRingColor, Color newCoreColor)
    {
        radius = Mathf.Max(0.25f, newRadius);
        duration = Mathf.Max(0.05f, newDuration);
        startDuration = duration;
        ringColor = newRingColor;
        coreColor = newCoreColor;
        Build();
    }

    void Build()
    {
        GameObject core = new GameObject("Core");
        core.transform.SetParent(transform, false);
        coreRenderer = core.AddComponent<SpriteRenderer>();
        coreRenderer.sprite = EnemySynergyVisualFeedback.GetCircleSprite();
        coreRenderer.material = EnemySynergyVisualFeedback.GetSpriteMaterial();
        coreRenderer.color = coreColor;
        coreRenderer.sortingOrder = 1120;

        GameObject ring = new GameObject("Ring");
        ring.transform.SetParent(transform, false);
        ringRenderer = ring.AddComponent<SpriteRenderer>();
        ringRenderer.sprite = EnemySynergyVisualFeedback.GetRingSprite();
        ringRenderer.material = EnemySynergyVisualFeedback.GetSpriteMaterial();
        ringRenderer.color = ringColor;
        ringRenderer.sortingOrder = 1130;
    }

    void Update()
    {
        duration -= Time.deltaTime;
        float progress = 1f - Mathf.Clamp01(duration / startDuration);
        float scale = Mathf.Lerp(0.35f, radius * 2.35f, Mathf.SmoothStep(0f, 1f, progress));
        transform.localScale = Vector3.one * scale;
        float alpha = Mathf.Clamp01(duration / startDuration);

        if (ringRenderer != null)
            ringRenderer.color = new Color(ringColor.r, ringColor.g, ringColor.b, ringColor.a * alpha);
        if (coreRenderer != null)
            coreRenderer.color = new Color(coreColor.r, coreColor.g, coreColor.b, coreColor.a * alpha);
        if (duration <= 0f) Destroy(gameObject);
    }
}

public class SynergyParticleMover : MonoBehaviour
{
    private Vector3 velocity;
    private float duration;
    private float startDuration;
    private Color startColor;
    private SpriteRenderer sr;

    public void Setup(Vector3 newVelocity, float newDuration, Color color)
    {
        velocity = newVelocity;
        duration = Mathf.Max(0.05f, newDuration);
        startDuration = duration;
        startColor = color;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        duration -= Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        transform.localScale *= 0.985f;
        if (sr != null)
        {
            float a = Mathf.Clamp01(duration / startDuration) * startColor.a;
            sr.color = new Color(startColor.r, startColor.g, startColor.b, a);
        }
        if (duration <= 0f) Destroy(gameObject);
    }
}

public class SynergyFloatingLabelMover : MonoBehaviour
{
    private float duration;
    private float startDuration;
    private Color startColor;
    private TextMesh textMesh;

    public void Setup(float newDuration, Color color)
    {
        duration = Mathf.Max(0.1f, newDuration);
        startDuration = duration;
        startColor = color;
        textMesh = GetComponent<TextMesh>();
    }

    void Update()
    {
        duration -= Time.deltaTime;
        transform.position += Vector3.up * Time.deltaTime * 1.0f;
        transform.localScale = Vector3.one * Mathf.Lerp(1.25f, 0.8f, 1f - duration / startDuration);
        if (textMesh != null)
        {
            float a = Mathf.Clamp01(duration / startDuration) * startColor.a;
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, a);
        }
        if (duration <= 0f) Destroy(gameObject);
    }
}

public class SynergyLightningStrike : MonoBehaviour
{
    private float duration;
    private float startDuration;
    private LineRenderer mainLine;
    private LineRenderer glowLine;

    public void Setup(float newDuration)
    {
        duration = Mathf.Max(0.08f, newDuration);
        startDuration = duration;
        mainLine = CreateLine("Main Bolt", 0.10f, 1210);
        glowLine = CreateLine("Bolt Glow", 0.24f, 1205);
        BuildBolt(mainLine, false);
        BuildBolt(glowLine, true);
        EnemySynergyVisualFeedback.SpawnRing(transform.position, 0.95f, EnemySynergyVisualFeedback.VisualTheme.Lightning, 0.30f, false);
        EnemySynergyVisualFeedback.SpawnFlashDisc(transform.position, 0.65f, EnemySynergyVisualFeedback.VisualTheme.Lightning, 0.14f);
    }

    LineRenderer CreateLine(string name, float width, int order)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform, false);
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.material = EnemySynergyVisualFeedback.GetSpriteMaterial();
        line.useWorldSpace = true;
        line.positionCount = 8;
        line.startWidth = width;
        line.endWidth = width * 0.45f;
        line.sortingOrder = order;
        Color c = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Lightning, name.Contains("Glow") ? 0.35f : 1f);
        line.startColor = c;
        line.endColor = c;
        return line;
    }

    void BuildBolt(LineRenderer line, bool glow)
    {
        Vector3 top = transform.position + Vector3.up * 4.4f + Vector3.right * Random.Range(-0.6f, 0.6f);
        Vector3 bottom = transform.position;
        for (int i = 0; i < line.positionCount; i++)
        {
            float t = i / (float)(line.positionCount - 1);
            Vector3 p = Vector3.Lerp(top, bottom, t);
            float jitter = glow ? 0.12f : 0.28f;
            p.x += Random.Range(-jitter, jitter);
            line.SetPosition(i, p);
        }
    }

    void Update()
    {
        duration -= Time.deltaTime;
        float a = Mathf.Clamp01(duration / startDuration);
        SetAlpha(mainLine, a);
        SetAlpha(glowLine, a * 0.35f);
        if (duration <= 0f) Destroy(gameObject);
    }

    void SetAlpha(LineRenderer line, float a)
    {
        if (line == null) return;
        Color c1 = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Lightning, a);
        Color c2 = EnemySynergyVisualFeedback.GetColor(EnemySynergyVisualFeedback.VisualTheme.Lightning, a * 0.5f);
        line.startColor = c1;
        line.endColor = c2;
    }
}

public class FadeAndDestroy : MonoBehaviour
{
    private SpriteRenderer sr;
    private float duration;
    private float startDuration;
    private Color startColor;
    private bool grow;

    public void Setup(SpriteRenderer renderer, float newDuration, bool shouldGrow)
    {
        sr = renderer;
        duration = Mathf.Max(0.04f, newDuration);
        startDuration = duration;
        grow = shouldGrow;
        if (sr != null) startColor = sr.color;
    }

    void Update()
    {
        duration -= Time.deltaTime;

        // Safety guard: Unity rejects NaN/Infinity values in Transform.localScale.
        // Some runtime VFX can be created with an invalid or zero scale after prefab/package merges,
        // so we always clamp before fading/growing.
        float safeStartDuration = Mathf.Max(startDuration, 0.04f);
        float a = Mathf.Clamp01(duration / safeStartDuration);

        Vector3 currentScale = transform.localScale;
        if (!IsFinite(currentScale.x) || !IsFinite(currentScale.y) || !IsFinite(currentScale.z))
        {
            currentScale = Vector3.one;
        }

        if (grow)
        {
            currentScale *= 1.035f;
        }

        currentScale.x = Mathf.Clamp(currentScale.x, 0.01f, 20f);
        currentScale.y = Mathf.Clamp(currentScale.y, 0.01f, 20f);
        currentScale.z = Mathf.Clamp(currentScale.z, 0.01f, 20f);
        transform.localScale = currentScale;

        if (sr != null) sr.color = new Color(startColor.r, startColor.g, startColor.b, startColor.a * a);
        if (duration <= 0f) Destroy(gameObject);
    }

    private bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}

public class LineFadeAndDestroy : MonoBehaviour
{
    private LineRenderer line;
    private float duration;
    private float startDuration;
    private Color color;

    public void Setup(LineRenderer target, float newDuration, Color baseColor)
    {
        line = target;
        duration = Mathf.Max(0.04f, newDuration);
        startDuration = duration;
        color = baseColor;
    }

    void Update()
    {
        duration -= Time.deltaTime;
        float a = Mathf.Clamp01(duration / startDuration);
        if (line != null)
        {
            line.startColor = new Color(color.r, color.g, color.b, color.a * a);
            line.endColor = new Color(color.r, color.g, color.b, color.a * a * 0.25f);
        }
        if (duration <= 0f) Destroy(gameObject);
    }
}
