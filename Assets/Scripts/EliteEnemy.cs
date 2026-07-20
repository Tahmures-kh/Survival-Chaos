using UnityEngine;

public class EliteEnemy : MonoBehaviour
{
    public EliteType eliteType = EliteType.None;

    [Header("Visual")]
    public float sizeMultiplier = 1.35f;
    public float ringScale = 2.25f;
    public GameObject eliteGlowPrefab;

    [Header("Bonuses")]
    public int bonusXP = 30;

    private EnemyHealth enemyHealth;
    private EnemyFollow enemyFollow;
    private EnemyDamage enemyDamage;
    private SpriteRenderer spriteRenderer;

    private Vector3 originalScale;
    private float pulseTimer;

    void Start()
    {
        originalScale = transform.localScale;

        enemyHealth = GetComponent<EnemyHealth>();
        enemyFollow = GetComponent<EnemyFollow>();
        enemyDamage = GetComponent<EnemyDamage>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        ApplyEliteStats();
        ApplyEliteVisual();
    }

    void Update()
    {
        if (eliteType == EliteType.Berserker)
        {
            BerserkerPulse();
        }
    }

    void ApplyEliteStats()
    {
        if (enemyHealth != null)
            enemyHealth.xpAmount += bonusXP;

        switch (eliteType)
        {
            case EliteType.Swift:
                if (enemyFollow != null)
                    enemyFollow.moveSpeed *= 1.5f;
                break;

            case EliteType.Tank:
                if (enemyHealth != null)
                {
                    enemyHealth.maxHealth *= 2;
                    enemyHealth.currentHealth = enemyHealth.maxHealth;
                }
                break;

            case EliteType.Berserker:
                if (enemyDamage != null)
                    enemyDamage.damage = Mathf.RoundToInt(enemyDamage.damage * 1.5f);
                break;
        }
    }

    void ApplyEliteVisual()
    {
        if (eliteType == EliteType.None)
            return;

        float finalSize = sizeMultiplier;

        if (eliteType == EliteType.Swift)
            finalSize = 1.15f;

        if (eliteType == EliteType.Tank)
            finalSize = 1.55f;

        if (eliteType == EliteType.Berserker)
            finalSize = 1.35f;

        transform.localScale = originalScale * finalSize;

        if (spriteRenderer != null)
            spriteRenderer.color = GetEliteTintColor();

        if (eliteGlowPrefab != null)
        {
            GameObject glow = Instantiate(eliteGlowPrefab, transform);
            glow.transform.localPosition = Vector3.zero;
            glow.transform.localScale = Vector3.one * 1.15f;
        }

        GameObject ring = VisualIndicatorFactory.CreateRing(
            transform,
            "Elite Indicator Ring",
            GetEliteRingColor(),
            ringScale,
            -3
        );

        if (ring != null)
        {
            VisualIndicatorMotion motion = ring.AddComponent<VisualIndicatorMotion>();
            motion.pulse = true;
            motion.pulseAmount = eliteType == EliteType.Berserker ? 0.35f : 0.22f;
            motion.pulseSpeed = eliteType == EliteType.Berserker ? 10f : 7.2f;
            motion.rotate = eliteType == EliteType.Swift;
            motion.rotationSpeed = eliteType == EliteType.Swift ? 160f : 0f;
        }

        switch (eliteType)
        {
            case EliteType.Swift:
                CreateSwiftTrail();
                break;

            case EliteType.Tank:
                CreateTankArmorPlates();
                break;

            case EliteType.Berserker:
                CreateBerserkerAura();
                break;
        }
    }

    void CreateSwiftTrail()
    {
        TrailRenderer trail = gameObject.AddComponent<TrailRenderer>();
        trail.time = 0.22f;
        trail.startWidth = 0.45f;
        trail.endWidth = 0f;
        trail.sortingOrder = -2;
        trail.material = new Material(Shader.Find("Sprites/Default"));
        trail.startColor = new Color(0.15f, 0.65f, 1f, 0.55f);
        trail.endColor = new Color(0.15f, 0.65f, 1f, 0f);
    }

    void CreateTankArmorPlates()
    {
        CreateChildBlock("Tank Armor Top", new Vector3(0f, 0.38f, 0f), new Vector3(0.75f, 0.14f, 1f), new Color(0.35f, 0.35f, 0.35f, 0.85f), 3);
        CreateChildBlock("Tank Armor Bottom", new Vector3(0f, -0.38f, 0f), new Vector3(0.75f, 0.14f, 1f), new Color(0.25f, 0.25f, 0.25f, 0.85f), 3);
        CreateChildBlock("Tank Armor Left", new Vector3(-0.38f, 0f, 0f), new Vector3(0.14f, 0.75f, 1f), new Color(0.3f, 0.3f, 0.3f, 0.85f), 3);
        CreateChildBlock("Tank Armor Right", new Vector3(0.38f, 0f, 0f), new Vector3(0.14f, 0.75f, 1f), new Color(0.3f, 0.3f, 0.3f, 0.85f), 3);
    }

    void CreateBerserkerAura()
    {
        GameObject aura = VisualIndicatorFactory.CreateRing(
            transform,
            "Berserker Rage Aura",
            new Color(1f, 0.05f, 0.02f, 0.45f),
            ringScale * 0.75f,
            -2
        );

        if (aura != null)
        {
            VisualIndicatorMotion motion = aura.AddComponent<VisualIndicatorMotion>();
            motion.pulse = true;
            motion.pulseAmount = 0.45f;
            motion.pulseSpeed = 12f;
            motion.rotate = false;
        }
    }

    void BerserkerPulse()
    {
        pulseTimer += Time.deltaTime * 10f;
        float pulse = 1f + Mathf.Sin(pulseTimer) * 0.06f;
        transform.localScale = originalScale * 1.35f * pulse;
    }

    void CreateChildBlock(string objectName, Vector3 localPosition, Vector3 localScale, Color color, int sortingOrder)
    {
        GameObject block = new GameObject(objectName);
        block.transform.SetParent(transform);
        block.transform.localPosition = localPosition;
        block.transform.localScale = localScale;

        SpriteRenderer sr = block.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.color = color;
        sr.sortingOrder = sortingOrder;
    }

    Sprite CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    Color GetEliteTintColor()
    {
        switch (eliteType)
        {
            case EliteType.Swift:
                return new Color(0.35f, 0.75f, 1f, 1f);

            case EliteType.Tank:
                return new Color(0.65f, 0.72f, 0.78f, 1f);

            case EliteType.Berserker:
                return new Color(1f, 0.25f, 0.2f, 1f);

            default:
                return Color.white;
        }
    }

    Color GetEliteRingColor()
    {
        switch (eliteType)
        {
            case EliteType.Swift:
                return new Color(0f, 0.7f, 1f, 0.62f);

            case EliteType.Tank:
                return new Color(0.45f, 0.45f, 0.45f, 0.7f);

            case EliteType.Berserker:
                return new Color(1f, 0f, 0f, 0.7f);

            default:
                return new Color(0.7f, 0.2f, 1f, 0.58f);
        }
    }
}
