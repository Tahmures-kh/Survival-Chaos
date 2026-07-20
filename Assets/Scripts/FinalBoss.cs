using UnityEngine;

public class FinalBoss : MonoBehaviour
{
    [Header("Boss Visual")]
    public float bossRingScale = 3.05f;

    // The prefab's EnemyHealth/EnemyDamage were left at generic enemy
    // defaults (30 HP, 10 damage - literally weaker than a Slime), and
    // nothing ever overrode them. That's why the "final boss" died in one
    // hit. These are the real final-boss baseline stats, scaled the same
    // way BossAI scales (base x EnemyScalingManager multiplier, applied
    // one frame after EnemyHealth.Start() so it isn't overwritten by it).
    [Header("Final Boss Base Stats")]
    public int baseFinalBossHealth = 6000;
    public int baseFinalBossDamage = 35;

    void Start()
    {
        gameObject.name = "Gruk the Fallen Chief";
        StartCoroutine(ApplyFinalBossStats());

        GameObject ring = VisualIndicatorFactory.CreateRing(
            transform,
            "Boss Indicator Ring",
            new Color(1f, 0.05f, 0.02f, 0.70f),
            bossRingScale,
            -4
        );

        if (ring != null)
        {
            VisualIndicatorMotion motion = ring.AddComponent<VisualIndicatorMotion>();
            motion.pulse = true;
            motion.pulseAmount = 0.10f;
            motion.pulseSpeed = 2.2f;
            motion.rotate = true;
            motion.rotationSpeed = 14f;
        }
    }

    System.Collections.IEnumerator ApplyFinalBossStats()
    {
        yield return null; // let EnemyHealth.Start() run first

        EnemyHealth health = GetComponent<EnemyHealth>();
        if (health != null)
        {
            float healthMultiplier = EnemyScalingManager.Instance != null
                ? EnemyScalingManager.Instance.GetHealthMultiplier()
                : 1f;

            health.maxHealth = Mathf.RoundToInt(baseFinalBossHealth * healthMultiplier);
            health.currentHealth = health.maxHealth;
            health.xpAmount = 0;
        }

        EnemyDamage damage = GetComponent<EnemyDamage>();
        if (damage != null)
        {
            float damageMultiplier = EnemyScalingManager.Instance != null
                ? EnemyScalingManager.Instance.GetDamageMultiplier()
                : 1f;

            damage.damage = Mathf.RoundToInt(baseFinalBossDamage * damageMultiplier);
        }

        transform.localScale = new Vector3(2.6f, 2.6f, 1f);
    }
}
