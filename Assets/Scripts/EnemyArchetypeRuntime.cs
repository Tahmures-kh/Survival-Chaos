using UnityEngine;

public class EnemyArchetypeRuntime : MonoBehaviour
{
    [Header("Runtime Archetype")]
    public EnemyArchetypeType archetype = EnemyArchetypeType.Slime;
    public bool configured;

    [Header("Optional Runtime Spawn Source")]
    public GameObject ratSpawnPrefab;

    private EnemyHealth health;
    private EnemyFollow follow;
    private EnemyDamage damage;
    private SpriteRenderer sprite;
    private Transform player;

    private float nextSpecialTime;
    private bool berserkerEnraged;
    private bool assassinDashing;
    private float baseMoveSpeed;

    void Awake()
    {
        Cache();
    }

    void Start()
    {
        Cache();
        if (!configured)
            ApplyArchetype(archetype, ratSpawnPrefab);
    }

    void Cache()
    {
        if (health == null) health = GetComponent<EnemyHealth>();
        if (follow == null) follow = GetComponent<EnemyFollow>();
        if (damage == null) damage = GetComponent<EnemyDamage>();
        if (sprite == null) sprite = GetComponent<SpriteRenderer>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    public void ApplyArchetype(EnemyArchetypeType type, GameObject ratPrefab = null)
    {
        Cache();

        archetype = type;
        configured = true;
        ratSpawnPrefab = ratPrefab;
        gameObject.name = "Enemy - " + type;

        int hp = 30;
        int xp = 8;
        int hit = 10;
        float speed = 1.4f;
        float scale = 1f;
        Color color = Color.white;
        int coinAmount = 1;
        float coinDropChance = 0.55f;

        switch (type)
        {
            case EnemyArchetypeType.Slime:
                hp = 28; xp = 8; hit = 8; speed = 1.05f; scale = 0.9f; color = new Color(0.45f, 1f, 0.45f, 1f); coinAmount = 2; coinDropChance = 0.55f;
                break;

            case EnemyArchetypeType.Goblin:
                hp = 42; xp = 10; hit = 10; speed = 1.65f; scale = 1f; color = new Color(0.6f, 1f, 0.35f, 1f); coinAmount = 3; coinDropChance = 0.65f;
                break;

            case EnemyArchetypeType.RatSwarm:
                hp = 14; xp = 4; hit = 5; speed = 2.05f; scale = 0.62f; color = new Color(0.65f, 0.65f, 0.65f, 1f); coinAmount = 1; coinDropChance = 0.35f;
                break;

            case EnemyArchetypeType.OrcBruiser:
                hp = 105; xp = 18; hit = 16; speed = 1.05f; scale = 1.25f; color = new Color(0.45f, 0.85f, 0.35f, 1f); coinAmount = 7; coinDropChance = 0.80f;
                break;

            case EnemyArchetypeType.Archer:
                hp = 55; xp = 16; hit = 9; speed = 1.25f; scale = 0.95f; color = new Color(0.95f, 0.75f, 0.35f, 1f); coinAmount = 5; coinDropChance = 0.75f;
                break;

            case EnemyArchetypeType.Shaman:
                hp = 75; xp = 22; hit = 10; speed = 1.05f; scale = 1.05f; color = new Color(0.75f, 0.35f, 1f, 1f); coinAmount = 8; coinDropChance = 0.85f;
                break;

            case EnemyArchetypeType.Berserker:
                hp = 95; xp = 24; hit = 18; speed = 1.55f; scale = 1.1f; color = new Color(1f, 0.32f, 0.22f, 1f); coinAmount = 9; coinDropChance = 0.85f;
                break;

            case EnemyArchetypeType.Assassin:
                hp = 70; xp = 26; hit = 20; speed = 1.85f; scale = 0.95f; color = new Color(0.35f, 0.25f, 0.45f, 1f); coinAmount = 10; coinDropChance = 0.90f;
                break;

            case EnemyArchetypeType.StoneGolem:
                hp = 260; xp = 42; hit = 28; speed = 0.72f; scale = 1.65f; color = new Color(0.55f, 0.55f, 0.6f, 1f); coinAmount = 22; coinDropChance = 1.00f;
                break;

            case EnemyArchetypeType.Necromancer:
                hp = 125; xp = 34; hit = 12; speed = 0.95f; scale = 1.1f; color = new Color(0.25f, 0.85f, 0.85f, 1f); coinAmount = 16; coinDropChance = 0.95f;
                break;
        }

        if (health != null)
        {
            health.maxHealth = hp;
            health.currentHealth = hp;
            health.xpAmount = xp;
            health.coinAmount = coinAmount;
            health.coinDropChance = coinDropChance;
        }

        if (damage != null)
            damage.damage = hit;

        if (follow != null)
        {
            follow.SetBaseMoveSpeed(speed);
            baseMoveSpeed = speed;
        }

        transform.localScale = new Vector3(scale, scale, 1f);

        if (sprite != null)
            sprite.color = color;

        nextSpecialTime = Time.time + Random.Range(1.2f, 2.5f);
    }

    void Update()
    {
        if (!configured)
            return;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        switch (archetype)
        {
            case EnemyArchetypeType.Archer:
                UpdateArcher();
                break;
            case EnemyArchetypeType.Shaman:
                UpdateShaman();
                break;
            case EnemyArchetypeType.Berserker:
                UpdateBerserker();
                break;
            case EnemyArchetypeType.Assassin:
                UpdateAssassin();
                break;
            case EnemyArchetypeType.Necromancer:
                UpdateNecromancer();
                break;
        }
    }

    void UpdateArcher()
    {
        if (player == null || follow == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        follow.moveSpeed = distance < 4.2f ? 0.15f : follow.BaseMoveSpeed;

        if (Time.time < nextSpecialTime) return;
        nextSpecialTime = Time.time + 2.6f;

        CreateTinyShot(Color.yellow, 8, 5.5f, 0.13f, "Archer Shot");
    }

    void UpdateShaman()
    {
        if (Time.time < nextSpecialTime) return;
        nextSpecialTime = Time.time + 3.5f;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 3.2f);
        foreach (Collider2D hit in hits)
        {
            if (hit == null || hit.gameObject == gameObject) continue;

            EnemyFollow otherFollow = hit.GetComponent<EnemyFollow>();
            SpriteRenderer otherSprite = hit.GetComponent<SpriteRenderer>();

            if (otherFollow != null)
            {
                // Capped: repeated shaman pulses previously compounded forever.
                otherFollow.moveSpeed = Mathf.Min(
                    otherFollow.moveSpeed * 1.08f,
                    otherFollow.BaseMoveSpeed * 1.5f
                );
            }

            if (otherSprite != null)
                StartCoroutine(FlashSprite(otherSprite, new Color(0.95f, 0.2f, 1f, 1f), 0.18f));
        }

        CreatePulse(transform.position, 3.2f, new Color(0.9f, 0.15f, 1f, 0.45f), "Shaman Buff Pulse");
    }

    void UpdateBerserker()
    {
        if (berserkerEnraged || health == null || follow == null) return;

        if (health.currentHealth <= health.maxHealth * 0.5f)
        {
            berserkerEnraged = true;
            follow.moveSpeed = follow.BaseMoveSpeed * 1.75f;
            if (sprite != null) sprite.color = new Color(1f, 0.08f, 0.04f, 1f);
            CreatePulse(transform.position, 1.5f, new Color(1f, 0.1f, 0.05f, 0.5f), "Berserker Rage Pulse");
        }
    }

    void UpdateAssassin()
    {
        if (player == null || Time.time < nextSpecialTime || assassinDashing) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > 2.5f && distance < 6.5f)
        {
            nextSpecialTime = Time.time + 4.0f;
            StartCoroutine(AssassinDash());
        }
    }

    System.Collections.IEnumerator AssassinDash()
    {
        assassinDashing = true;

        if (sprite != null)
            StartCoroutine(FlashSprite(sprite, Color.white, 0.15f));

        Vector3 start = transform.position;
        Vector3 target = player != null ? player.position : start;
        float t = 0f;

        while (t < 0.22f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target, t / 0.22f);
            yield return null;
        }

        CreatePulse(transform.position, 1.0f, new Color(0.3f, 0f, 0.5f, 0.45f), "Assassin Dash Pulse");
        assassinDashing = false;
    }

    void UpdateNecromancer()
    {
        if (Time.time < nextSpecialTime) return;
        nextSpecialTime = Time.time + 5.0f;

        GameObject prefab = ratSpawnPrefab != null ? ratSpawnPrefab : gameObject;

        for (int i = 0; i < 2; i++)
        {
            Vector2 pos = (Vector2)transform.position + Random.insideUnitCircle.normalized * Random.Range(0.6f, 1.3f);
            GameObject minion = Instantiate(prefab, pos, Quaternion.identity);

            EnemyArchetypeRuntime runtime = minion.GetComponent<EnemyArchetypeRuntime>();
            if (runtime == null) runtime = minion.AddComponent<EnemyArchetypeRuntime>();
            runtime.ApplyArchetype(EnemyArchetypeType.RatSwarm, prefab);
        }

        CreatePulse(transform.position, 2.0f, new Color(0.1f, 0.9f, 0.9f, 0.45f), "Necromancer Summon Pulse");
    }

    void CreateTinyShot(Color color, int damageAmount, float speed, float size, string objectName)
    {
        if (player == null) return;

        GameObject shot = new GameObject(objectName);
        shot.transform.position = transform.position;
        shot.transform.localScale = Vector3.one * size;

        SpriteRenderer sr = shot.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = color;
        sr.sortingOrder = 50;

        CircleCollider2D col = shot.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        EnemySimpleProjectile projectile = shot.AddComponent<EnemySimpleProjectile>();
        projectile.damage = damageAmount;
        projectile.speed = speed;
        projectile.lifeTime = 2.0f;
        projectile.direction = ((Vector2)(player.position - transform.position)).normalized;
    }

    void CreatePulse(Vector3 position, float scale, Color color, string objectName)
    {
        GameObject pulse = new GameObject(objectName);
        pulse.transform.position = position;
        pulse.transform.localScale = Vector3.one * Mathf.Max(0.1f, scale);

        SpriteRenderer sr = pulse.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = color;
        sr.sortingOrder = 45;

        PulseFade fade = pulse.AddComponent<PulseFade>();
        fade.lifeTime = 0.35f;
    }

    System.Collections.IEnumerator FlashSprite(SpriteRenderer target, Color flashColor, float duration)
    {
        if (target == null) yield break;

        Color original = target.color;
        target.color = flashColor;
        yield return new WaitForSeconds(duration);
        if (target != null) target.color = original;
    }

    static Sprite cachedCircleSprite;

    static Sprite CreateCircleSprite()
    {
        if (cachedCircleSprite != null)
            return cachedCircleSprite;

        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f - 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01(1f - (d - radius * 0.55f) / (radius * 0.45f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        cachedCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
        return cachedCircleSprite;
    }
}

public class EnemySimpleProjectile : MonoBehaviour
{
    public Vector2 direction;
    public float speed = 5f;
    public float lifeTime = 2f;
    public int damage = 8;

    private float spawnTime;

    void Start()
    {
        spawnTime = Time.time;
    }

    void Update()
    {
        transform.position += (Vector3)(direction.normalized * speed * Time.deltaTime);

        if (Time.time >= spawnTime + lifeTime)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth hp = other.GetComponent<PlayerHealth>();
        if (hp != null) hp.TakeDamage(damage);

        Destroy(gameObject);
    }
}

public class PulseFade : MonoBehaviour
{
    public float lifeTime = 0.35f;
    private float startTime;
    private SpriteRenderer sprite;
    private Color originalColor;
    private Vector3 originalScale;

    void Start()
    {
        startTime = Time.time;
        sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) originalColor = sprite.color;
        originalScale = transform.localScale;
    }

    void Update()
    {
        float t = (Time.time - startTime) / Mathf.Max(0.01f, lifeTime);
        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        transform.localScale = originalScale * Mathf.Lerp(0.65f, 1.25f, t);

        if (sprite != null)
        {
            Color c = originalColor;
            c.a = Mathf.Lerp(originalColor.a, 0f, t);
            sprite.color = c;
        }
    }
}
