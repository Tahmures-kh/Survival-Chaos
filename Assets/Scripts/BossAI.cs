using UnityEngine;

public class BossAI : MonoBehaviour
{
    [Header("Movement")]
    public float normalMoveSpeed = 1.6f;
    public float enragedMoveSpeed = 2.2f;

    [Header("Slam Attack")]
    public float slamCooldown = 5f;
    public float slamRadius = 2.5f;
    public int slamDamage = 25;

    [Header("Visual")]
    public Color normalColor = Color.white;
    public Color enragedColor = Color.red;

    private EnemyHealth enemyHealth;
    private EnemyFollow enemyFollow;
    private SpriteRenderer spriteRenderer;

    private bool isEnraged = false;
    private float lastSlamTime;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyFollow = GetComponent<EnemyFollow>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    [Header("Health")]
    public int baseBossHealth = 2000;

    // Coroutine Start: waiting one frame guarantees EnemyHealth.Start() has
    // already run, so setting boss HP here is deterministic (previously the
    // two Start() methods raced and the boss sometimes ignored time scaling).
    System.Collections.IEnumerator Start()
    {
        transform.localScale = new Vector3(2f, 2f, 1f);

        if (enemyFollow != null)
        {
            enemyFollow.moveSpeed = normalMoveSpeed;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }

        yield return null;

        if (enemyHealth != null)
        {
            float healthMultiplier = EnemyScalingManager.Instance != null
                ? EnemyScalingManager.Instance.GetHealthMultiplier()
                : 1f;

            enemyHealth.maxHealth = Mathf.RoundToInt(baseBossHealth * healthMultiplier);
            enemyHealth.currentHealth = enemyHealth.maxHealth;
            enemyHealth.xpAmount = 0;
        }
    }

    void Update()
    {
        if (enemyHealth == null) return;

        CheckEnrage();

        if (isEnraged)
        {
            TrySlam();
        }
    }

    void CheckEnrage()
    {
        if (isEnraged) return;

        if (enemyHealth.currentHealth <= enemyHealth.maxHealth / 2)
        {
            isEnraged = true;

            if (enemyFollow != null)
            {
                enemyFollow.moveSpeed = enragedMoveSpeed;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.color = enragedColor;
            }

            Debug.Log("Gruk is enraged!");
        }
    }

    void TrySlam()
    {
        if (Time.time < lastSlamTime + slamCooldown)
            return;

        lastSlamTime = Time.time;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, slamRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Player"))
                continue;

            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(slamDamage);
                Debug.Log("Gruk used Ground Slam!");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, slamRadius);
    }
}