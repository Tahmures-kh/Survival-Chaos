using UnityEngine;

public class EnemyScalingManager : MonoBehaviour
{
    public static EnemyScalingManager Instance;

    // Tuned against a full-run simulation (20-min run, 8 waves):
    // - Health keeps scaling until ~18 min so wave 8 isn't easier than wave 7.
    // - Damage cap 3.5x keeps baseline touches-to-die around 6-7 late game
    //   (9-10 with shop HP), instead of dropping to ~5.
    // - Speed cap 2x keeps the fastest swarm enemies (~2.05 base) just below
    //   base player speed (5.0) so kiting stays possible without upgrades.
    [Header("Scaling Per Minute")]
    public float healthIncreasePerMinute = 0.28f;
    public float damageIncreasePerMinute = 0.16f;
    public float speedIncreasePerMinute = 0.10f;

    [Header("Limits")]
    public float maxHealthMultiplier = 6f;
    public float maxDamageMultiplier = 3.5f;
    public float maxSpeedMultiplier = 2f;

    void Awake()
    {
        Instance = this;
    }

    public float GetHealthMultiplier()
    {
        float minutes = Time.timeSinceLevelLoad / 60f;
        return Mathf.Min(1f + minutes * healthIncreasePerMinute, maxHealthMultiplier);
    }

    public float GetDamageMultiplier()
    {
        float minutes = Time.timeSinceLevelLoad / 60f;

        return Mathf.Min(
            1f + (minutes * damageIncreasePerMinute),
            maxDamageMultiplier
        );
    }

    public float GetSpeedMultiplier()
    {
        float minutes = Time.timeSinceLevelLoad / 60f;
        return Mathf.Min(1f + minutes * speedIncreasePerMinute, maxSpeedMultiplier);
    }
}