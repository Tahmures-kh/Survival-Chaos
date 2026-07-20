using UnityEngine;

public static class WeaponRuntimeVFX
{
    public enum WeaponVfxTheme
    {
        Neutral,
        Fire,
        Frost,
        Lightning,
        Nature,
        Blood,
        Shadow,
        Magic
    }

    public static WeaponVfxTheme GetTheme(WeaponData data)
    {
        if (data == null) return WeaponVfxTheme.Neutral;

        switch (data.cultType)
        {
            case CultType.FlameCourt: return WeaponVfxTheme.Fire;
            case CultType.CircleOfSkadi: return WeaponVfxTheme.Frost;
            case CultType.ThunderTribe: return WeaponVfxTheme.Lightning;
            case CultType.AncientGrove: return WeaponVfxTheme.Nature;
            case CultType.CrimsonRite: return WeaponVfxTheme.Blood;
            case CultType.VeilOfEclipse: return WeaponVfxTheme.Shadow;
        }

        if (data.attackType == AttackType.Spell) return WeaponVfxTheme.Magic;
        return WeaponVfxTheme.Neutral;
    }

    static Color ThemeColor(WeaponVfxTheme theme)
    {
        switch (theme)
        {
            case WeaponVfxTheme.Fire: return new Color(1f, 0.35f, 0.05f, 0.95f);
            case WeaponVfxTheme.Frost: return new Color(0.35f, 0.8f, 1f, 0.9f);
            case WeaponVfxTheme.Lightning: return new Color(0.55f, 0.75f, 1f, 0.95f);
            case WeaponVfxTheme.Nature: return new Color(0.25f, 0.95f, 0.3f, 0.9f);
            case WeaponVfxTheme.Blood: return new Color(0.95f, 0.05f, 0.08f, 0.95f);
            case WeaponVfxTheme.Shadow: return new Color(0.55f, 0.2f, 1f, 0.88f);
            case WeaponVfxTheme.Magic: return new Color(0.8f, 0.35f, 1f, 0.9f);
            default: return new Color(1f, 1f, 1f, 0.85f);
        }
    }

    static Material GetVfxMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        Material mat = new Material(shader);
        return mat;
    }

    static Sprite MakeSquareSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    static Sprite squareSprite;
    static Sprite SquareSprite
    {
        get
        {
            if (squareSprite == null) squareSprite = MakeSquareSprite();
            return squareSprite;
        }
    }

    public static void SpawnMeleeSlash(Vector3 origin, Vector3 target, WeaponData data)
    {
        Vector3 dir = target - origin;
        dir.z = 0f;
        if (dir.sqrMagnitude < 0.01f) dir = Vector3.right;
        dir.Normalize();

        WeaponVfxTheme theme = GetTheme(data);
        Color color = ThemeColor(theme);

        Vector3 center = origin + dir * 1.05f;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        GameObject root = new GameObject("Runtime Sword Slash VFX");
        root.transform.position = center;
        root.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Main slash blade
        GameObject blade = CreateSpriteObject("Slash Blade", root.transform, color, 2.0f, 0.16f, 0f, 0f);
        blade.transform.localPosition = new Vector3(0.15f, 0f, 0f);

        // Curved-looking secondary ghost strokes
        Color ghost = color;
        ghost.a *= 0.45f;
        GameObject upper = CreateSpriteObject("Slash Ghost Upper", root.transform, ghost, 1.45f, 0.07f, 0f, 28f);
        upper.transform.localPosition = new Vector3(0.1f, 0.22f, 0f);
        GameObject lower = CreateSpriteObject("Slash Ghost Lower", root.transform, ghost, 1.45f, 0.07f, 0f, -28f);
        lower.transform.localPosition = new Vector3(0.1f, -0.22f, 0f);

        WeaponVFXAutoDestroy destroy = root.AddComponent<WeaponVFXAutoDestroy>();
        destroy.Setup(0.18f, true, 1.45f);
    }

    public static void BuildProjectileVisual(GameObject projectileObject, WeaponData data)
    {
        if (projectileObject == null || data == null) return;

        WeaponVfxTheme theme = GetTheme(data);
        Color color = ThemeColor(theme);

        string lowerName = data.weaponName == null ? "" : data.weaponName.ToLowerInvariant();
        bool isArrow = data.attackType == AttackType.Ranged && data.damageType == DamageType.Physical && theme == WeaponVfxTheme.Neutral;
        bool isFireball = theme == WeaponVfxTheme.Fire || lowerName.Contains("fire") || lowerName.Contains("ember") || lowerName.Contains("meteor");
        bool isFrost = theme == WeaponVfxTheme.Frost || lowerName.Contains("ice") || lowerName.Contains("frost") || lowerName.Contains("glacial");
        bool isLightning = theme == WeaponVfxTheme.Lightning || lowerName.Contains("storm") || lowerName.Contains("thunder") || lowerName.Contains("lightning");

        if (isArrow)
        {
            CreateSpriteObject("Arrow Shaft", projectileObject.transform, new Color(0.95f, 0.82f, 0.55f, 1f), 0.9f, 0.08f, 0f, 0f);
            GameObject head = CreateSpriteObject("Arrow Head", projectileObject.transform, new Color(1f, 1f, 1f, 1f), 0.22f, 0.16f, 0.45f, 0f);
            head.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            AddTrail(projectileObject, new Color(1f, 0.9f, 0.55f, 0.65f), 0.13f, 0.16f);
            return;
        }

        if (isFireball)
        {
            CreateSpriteObject("Fireball Core", projectileObject.transform, new Color(1f, 0.55f, 0.05f, 0.95f), 0.34f, 0.34f, 0f, 0f);
            CreateSpriteObject("Fireball Inner", projectileObject.transform, new Color(1f, 0.95f, 0.25f, 0.9f), 0.18f, 0.18f, 0.03f, 0f);
            AddTrail(projectileObject, new Color(1f, 0.25f, 0.03f, 0.75f), 0.28f, 0.25f);
            projectileObject.AddComponent<WeaponVFXSpin>().speed = 260f;
            return;
        }

        if (isLightning)
        {
            CreateSpriteObject("Lightning Bolt", projectileObject.transform, color, 1.0f, 0.08f, 0f, 0f);
            GameObject spark1 = CreateSpriteObject("Lightning Fork A", projectileObject.transform, color, 0.45f, 0.045f, 0f, 35f);
            spark1.transform.localPosition = new Vector3(-0.05f, 0.12f, 0f);
            GameObject spark2 = CreateSpriteObject("Lightning Fork B", projectileObject.transform, color, 0.45f, 0.045f, 0f, -35f);
            spark2.transform.localPosition = new Vector3(-0.05f, -0.12f, 0f);
            AddTrail(projectileObject, new Color(0.4f, 0.75f, 1f, 0.8f), 0.22f, 0.18f);
            return;
        }

        if (isFrost)
        {
            CreateSpriteObject("Ice Shard", projectileObject.transform, color, 0.8f, 0.16f, 0f, 0f);
            CreateSpriteObject("Ice Shine", projectileObject.transform, new Color(1f, 1f, 1f, 0.7f), 0.45f, 0.055f, 0.05f, 0f);
            AddTrail(projectileObject, new Color(0.5f, 0.9f, 1f, 0.55f), 0.18f, 0.18f);
            return;
        }

        // Generic magic/poison/shadow projectile
        CreateSpriteObject("Projectile Core", projectileObject.transform, color, 0.32f, 0.32f, 0f, 0f);
        CreateSpriteObject("Projectile Glow", projectileObject.transform, new Color(color.r, color.g, color.b, 0.35f), 0.55f, 0.55f, 0f, 0f);
        AddTrail(projectileObject, color, 0.18f, 0.2f);
    }

    public static void SpawnProjectileImpact(Vector3 position, WeaponData data, float size = 0.7f)
    {
        WeaponVfxTheme theme = GetTheme(data);
        SpawnBurst(position, size, ThemeColor(theme), 0.18f, "Projectile Impact VFX");
    }

    public static void SpawnExplosion(Vector3 position, float radius, WeaponData data)
    {
        WeaponVfxTheme theme = GetTheme(data);
        Color color = ThemeColor(theme);
        SpawnRing(position, Mathf.Max(0.8f, radius), color, 0.3f, "Weapon Explosion Ring");
        SpawnBurst(position, Mathf.Max(0.8f, radius * 0.45f), color, 0.28f, "Weapon Explosion Burst");
    }

    public static void SpawnAreaCast(Vector3 position, float radius, WeaponData data)
    {
        WeaponVfxTheme theme = GetTheme(data);
        Color color = ThemeColor(theme);
        SpawnRing(position, radius, color, 0.42f, "Area Weapon Ring");

        if (theme == WeaponVfxTheme.Nature)
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f;
                Vector3 offset = Quaternion.Euler(0, 0, angle) * Vector3.right * radius * 0.55f;
                GameObject vine = CreateSpriteObject("Area Vine", null, color, radius * 0.65f, 0.07f, 0f, angle + 90f);
                vine.transform.position = position + offset;
                WeaponVFXAutoDestroy d = vine.AddComponent<WeaponVFXAutoDestroy>();
                d.Setup(0.42f, true, 1.2f);
            }
        }
        else if (theme == WeaponVfxTheme.Frost)
        {
            for (int i = 0; i < 10; i++)
            {
                float angle = i * 36f;
                Vector3 offset = Quaternion.Euler(0, 0, angle) * Vector3.right * radius * 0.45f;
                GameObject shard = CreateSpriteObject("Area Ice Shard", null, color, radius * 0.35f, 0.06f, 0f, angle);
                shard.transform.position = position + offset;
                WeaponVFXAutoDestroy d = shard.AddComponent<WeaponVFXAutoDestroy>();
                d.Setup(0.38f, true, 1.35f);
            }
        }
        else
        {
            SpawnBurst(position, radius * 0.55f, color, 0.34f, "Area Weapon Burst");
        }
    }

    public static void SpawnLightningBolt(Vector3 start, Vector3 end, WeaponData data)
    {
        Color color = ThemeColor(WeaponVfxTheme.Lightning);
        GameObject obj = new GameObject("Runtime Lightning Bolt VFX");
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.material = GetVfxMaterial();
        line.startColor = color;
        line.endColor = new Color(color.r, color.g, color.b, 0.15f);
        line.startWidth = 0.11f;
        line.endWidth = 0.035f;
        line.positionCount = 6;
        line.useWorldSpace = true;

        Vector3 delta = end - start;
        Vector3 normal = Vector3.Cross(delta.normalized, Vector3.forward);
        for (int i = 0; i < line.positionCount; i++)
        {
            float t = i / (float)(line.positionCount - 1);
            Vector3 p = Vector3.Lerp(start, end, t);
            if (i != 0 && i != line.positionCount - 1)
                p += normal * Random.Range(-0.22f, 0.22f);
            line.SetPosition(i, p);
        }

        WeaponVFXAutoDestroy destroy = obj.AddComponent<WeaponVFXAutoDestroy>();
        destroy.Setup(0.16f, false, 1f);
    }

    static GameObject CreateSpriteObject(string name, Transform parent, Color color, float scaleX, float scaleY, float localX, float localRotZ)
    {
        GameObject obj = new GameObject(name);
        if (parent != null) obj.transform.SetParent(parent, false);
        obj.transform.localPosition = new Vector3(localX, 0f, 0f);
        obj.transform.localRotation = Quaternion.Euler(0f, 0f, localRotZ);
        obj.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = SquareSprite;
        sr.color = color;
        sr.sortingOrder = 50;
        return obj;
    }

    static void AddTrail(GameObject obj, Color color, float width, float time)
    {
        TrailRenderer trail = obj.AddComponent<TrailRenderer>();
        trail.material = GetVfxMaterial();
        trail.startColor = color;
        trail.endColor = new Color(color.r, color.g, color.b, 0f);
        trail.startWidth = width;
        trail.endWidth = 0f;
        trail.time = time;
        trail.sortingOrder = 45;
    }

    static void SpawnBurst(Vector3 position, float size, Color color, float duration, string name)
    {
        GameObject obj = CreateSpriteObject(name, null, color, size, size, 0f, 0f);
        obj.transform.position = position;
        WeaponVFXAutoDestroy destroy = obj.AddComponent<WeaponVFXAutoDestroy>();
        destroy.Setup(duration, true, 1.8f);
    }

    static void SpawnRing(Vector3 position, float radius, Color color, float duration, string name)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.material = GetVfxMaterial();
        line.startColor = color;
        line.endColor = color;
        line.startWidth = 0.08f;
        line.endWidth = 0.08f;
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 48;
        line.sortingOrder = 46;

        for (int i = 0; i < line.positionCount; i++)
        {
            float a = (i / (float)line.positionCount) * Mathf.PI * 2f;
            line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
        }

        WeaponVFXAutoDestroy destroy = obj.AddComponent<WeaponVFXAutoDestroy>();
        destroy.Setup(duration, true, 1.05f);
    }
}

public class WeaponVFXAutoDestroy : MonoBehaviour
{
    float lifetime = 0.25f;
    float age = 0f;
    bool scaleUp = true;
    float scaleMultiplier = 1.2f;
    Vector3 startScale;

    SpriteRenderer[] sprites;
    LineRenderer[] lines;

    public void Setup(float life, bool grow, float growMultiplier)
    {
        lifetime = Mathf.Max(0.01f, life);
        scaleUp = grow;
        scaleMultiplier = growMultiplier;
    }

    void Awake()
    {
        startScale = transform.localScale;
        sprites = GetComponentsInChildren<SpriteRenderer>();
        lines = GetComponentsInChildren<LineRenderer>();
    }

    void Update()
    {
        age += Time.deltaTime;
        float t = Mathf.Clamp01(age / lifetime);
        float alpha = 1f - t;

        if (scaleUp)
            transform.localScale = Vector3.Lerp(startScale, startScale * scaleMultiplier, t);

        foreach (SpriteRenderer sr in sprites)
        {
            if (sr == null) continue;
            Color c = sr.color;
            c.a *= alpha;
            sr.color = c;
        }

        foreach (LineRenderer line in lines)
        {
            if (line == null) continue;
            Color sc = line.startColor;
            Color ec = line.endColor;
            sc.a *= alpha;
            ec.a *= alpha;
            line.startColor = sc;
            line.endColor = ec;
        }

        if (age >= lifetime)
            Destroy(gameObject);
    }
}

public class WeaponVFXSpin : MonoBehaviour
{
    public float speed = 180f;

    void Update()
    {
        transform.Rotate(0f, 0f, speed * Time.deltaTime);
    }
}
