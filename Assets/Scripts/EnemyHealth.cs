using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyHealth : MonoBehaviour
{
    // Global registry of living enemies. Replaces expensive
    // FindObjectsOfType / FindGameObjectsWithTag scans in weapons,
    // spawner and wave director. Maintained automatically.
    public static readonly List<EnemyHealth> Living = new List<EnemyHealth>();

    void OnEnable()
    {
        Living.Add(this);
    }

    void OnDisable()
    {
        Living.Remove(this);
    }

    public int maxHealth = 30;
    public int currentHealth;

    public int xpAmount = 10;

    [Header("Drops")]
    public GameObject xpPrefab;
    public GameObject coinPrefab;
    public int coinAmount = 1;
    public float coinDropChance = 0.6f;

    public GameObject damageTextPrefab;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private bool isDead = false;

    private EnemyStatusVisuals statusVisuals;
    private EnemyStatusEffects statusEffects;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        statusVisuals = GetComponent<EnemyStatusVisuals>();
        statusEffects = GetComponent<EnemyStatusEffects>();

        if (statusVisuals == null)
            statusVisuals = gameObject.AddComponent<EnemyStatusVisuals>();

        if (statusEffects == null)
            statusEffects = gameObject.AddComponent<EnemyStatusEffects>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void Start()
    {
        if (EnemyScalingManager.Instance != null)
        {
            maxHealth = Mathf.RoundToInt(
                maxHealth * EnemyScalingManager.Instance.GetHealthMultiplier()
            );
        }

        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce, bool isCritical = false)
    {
        if (isDead) return;

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(damage * GetIncomingDamageMultiplier()));
        currentHealth -= finalDamage;

        EnemyFollow follow = GetComponent<EnemyFollow>();

        if (follow != null)
            follow.StopMoving(0.15f);

        if (rb != null && knockbackForce > 0f)
        {
            if (float.IsNaN(knockbackDirection.x) ||
                float.IsNaN(knockbackDirection.y) ||
                float.IsInfinity(knockbackDirection.x) ||
                float.IsInfinity(knockbackDirection.y))
            {
                knockbackDirection = Vector2.zero;
            }

            if (knockbackDirection.sqrMagnitude > 0.0001f)
            {
                rb.AddForce(knockbackDirection.normalized * knockbackForce, ForceMode2D.Impulse);
            }
        }

        ShowDamageText(finalDamage, isCritical);

        if (currentHealth <= 0)
            StartCoroutine(DieWithFlash());
        else
            StartCoroutine(HitFlash());
    }

    float GetIncomingDamageMultiplier()
    {
        if (statusEffects == null)
            statusEffects = GetComponent<EnemyStatusEffects>();

        if (statusEffects == null)
            return 1f;

        return statusEffects.GetIncomingDamageMultiplier();
    }

    public void ShowBurn(float duration) => ShowStatus(EnemyStatusVisuals.StatusType.Burn, duration);
    public void ShowBleed(float duration) => ShowStatus(EnemyStatusVisuals.StatusType.Bleed, duration);
    public void ShowShock(float duration) => ShowStatus(EnemyStatusVisuals.StatusType.Shock, duration);
    public void ShowFreeze(float duration) => ShowStatus(EnemyStatusVisuals.StatusType.Freeze, duration);
    public void ShowRoot(float duration) => ShowStatus(EnemyStatusVisuals.StatusType.Root, duration);

    public void ShowStatus(EnemyStatusVisuals.StatusType statusType, float duration)
    {
        if (statusVisuals == null)
            statusVisuals = GetComponent<EnemyStatusVisuals>();

        if (statusVisuals == null)
            statusVisuals = gameObject.AddComponent<EnemyStatusVisuals>();

        statusVisuals.ShowStatus(statusType, duration);
    }

    void ShowDamageText(int damage, bool isCritical)
    {
        if (damageTextPrefab == null) return;

        GameObject textObject = Instantiate(
            damageTextPrefab,
            transform.position + Vector3.up * 0.5f,
            Quaternion.identity
        );

        DamageText damageText = textObject.GetComponent<DamageText>();

        if (damageText != null)
            damageText.SetDamage(damage, isCritical);
    }

    IEnumerator HitFlash()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.12f);
        spriteRenderer.color = originalColor;
    }

    IEnumerator DieWithFlash()
    {
        isDead = true;

        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(0.12f);

        ChaosShardReward shardReward = GetComponent<ChaosShardReward>();
        if (shardReward != null)
            shardReward.GiveReward();

        BossReward bossReward = GetComponent<BossReward>();
        if (bossReward != null)
            bossReward.GiveReward();

        if (GetComponent<FinalBoss>() != null)
        {
            if (RunManager.Instance != null)
                RunManager.Instance.Victory();
        }
        else
        {
            DropXP();
            DropCoin();
        }

        Destroy(gameObject);
    }

    void DropXP()
    {
        if (xpPrefab == null) return;

        GameObject xp = Instantiate(
            xpPrefab,
            transform.position,
            Quaternion.identity
        );

        XPCollectible collectible = xp.GetComponent<XPCollectible>();

        if (collectible != null)
            collectible.xpAmount = xpAmount;
    }

    void DropCoin()
    {
        if (coinPrefab == null) return;
        if (Random.value > coinDropChance) return;

        GameObject coin = Instantiate(
            coinPrefab,
            transform.position + new Vector3(0.25f, 0f, 0f),
            Quaternion.identity
        );

        CoinCollectible collectible = coin.GetComponent<CoinCollectible>();

        if (collectible != null)
            collectible.coinAmount = coinAmount;
    }
}