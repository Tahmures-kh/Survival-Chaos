using System.Collections.Generic;
using UnityEngine;

public static class SynergyCombatUtility
{
    private static Dictionary<int, float> flameExplosionCooldowns = new Dictionary<int, float>();
    private static Dictionary<int, float> thunderCooldowns = new Dictionary<int, float>();

    public static void ApplyPostHitEffects(
        EnemyHealth enemyHealth,
        WeaponData weaponData,
        int damageDealt,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker
    )
    {
        if (enemyHealth == null || weaponData == null) return;
        if (SynergyManager.Instance == null) return;

        SynergyStats stats = SynergyManager.Instance.GetStats();
        if (stats == null) return;

        TryFlameExplosion(enemyHealth, weaponData, damageDealt, weaponInventory, equippedWeapon, damageTracker, stats);
        TryFrostShatter(enemyHealth, weaponData, damageDealt, weaponInventory, equippedWeapon, damageTracker, stats);
        TryThunderstorm(enemyHealth, weaponData, damageDealt, weaponInventory, equippedWeapon, damageTracker, stats);
        TryGroveRoot(enemyHealth, weaponData, stats);
        TryBloodHealing(weaponData, damageDealt, weaponInventory, stats);
        TryExecution(enemyHealth, weaponData, stats);
    }

    static void TryFlameExplosion(
        EnemyHealth enemyHealth,
        WeaponData weaponData,
        int damageDealt,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker,
        SynergyStats stats
    )
    {
        if (!stats.igniteExplosionUnlocked) return;
        if (weaponData.cultType != CultType.FlameCourt && !weaponData.appliesBurn) return;

        int id = enemyHealth.GetInstanceID();
        if (flameExplosionCooldowns.ContainsKey(id) && Time.time < flameExplosionCooldowns[id])
            return;

        flameExplosionCooldowns[id] = Time.time + 0.75f;

        float radius = stats.worldfireUnlocked ? 2.4f : 1.7f;
        int explosionDamage = Mathf.Max(1, Mathf.RoundToInt(damageDealt * (stats.worldfireUnlocked ? 0.55f : 0.35f)));

        EnemySynergyVisualFeedback.SpawnFloatingLabel(enemyHealth.transform.position, "IGNITE", EnemySynergyVisualFeedback.VisualTheme.Fire, 0.30f, 0.65f);
        EnemySynergyVisualFeedback.PulseEnemy(enemyHealth.gameObject, EnemySynergyVisualFeedback.VisualTheme.Fire, 0.22f, 1f);
        StatusWeaponRuntimeVFX.SpawnAoEBurst(enemyHealth.transform.position, radius, StatusWeaponRuntimeVFX.VfxTheme.Fire, 0.42f);
        DealAoEDamage(enemyHealth.transform.position, radius, explosionDamage, enemyHealth, weaponData, weaponInventory, equippedWeapon, damageTracker);
    }

    static void TryFrostShatter(
        EnemyHealth enemyHealth,
        WeaponData weaponData,
        int damageDealt,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker,
        SynergyStats stats
    )
    {
        if (!stats.shatterUnlocked) return;
        if (weaponData.cultType != CultType.CircleOfSkadi && !weaponData.appliesFreeze && !weaponData.appliesSlow) return;

        EnemyStatusEffects status = enemyHealth.GetComponent<EnemyStatusEffects>();
        if (status == null || !status.IsFrozen) return;

        int shatterDamage = Mathf.Max(1, Mathf.RoundToInt(damageDealt * 0.45f));
        EnemySynergyVisualFeedback.SpawnFrostShatter(enemyHealth.transform.position);
        EnemySynergyVisualFeedback.PulseEnemy(enemyHealth.gameObject, EnemySynergyVisualFeedback.VisualTheme.Frost, 0.18f, 1f);
        enemyHealth.TakeDamage(shatterDamage, Vector2.zero, 0f);

        if (equippedWeapon != null)
            equippedWeapon.totalDamageDone += shatterDamage;
        if (damageTracker != null && equippedWeapon != null)
            damageTracker.AddDamage(equippedWeapon.DamageKey, shatterDamage);
    }

    static void TryThunderstorm(
        EnemyHealth enemyHealth,
        WeaponData weaponData,
        int damageDealt,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker,
        SynergyStats stats
    )
    {
        if (!stats.thunderstormUnlocked) return;
        if (weaponData.cultType != CultType.ThunderTribe && !weaponData.appliesShock && !weaponData.canChain) return;

        int id = enemyHealth.GetInstanceID();
        if (thunderCooldowns.ContainsKey(id) && Time.time < thunderCooldowns[id])
            return;

        if (Random.value > 0.18f) return;

        thunderCooldowns[id] = Time.time + 0.5f;

        float radius = 2.0f;
        int thunderDamage = Mathf.Max(1, Mathf.RoundToInt(damageDealt * 0.40f));

        EnemySynergyVisualFeedback.SpawnFloatingLabel(enemyHealth.transform.position, "STORM", EnemySynergyVisualFeedback.VisualTheme.Lightning, 0.30f, 0.65f);
        EnemySynergyVisualFeedback.PulseEnemy(enemyHealth.gameObject, EnemySynergyVisualFeedback.VisualTheme.Lightning, 0.16f, 1f);
        StatusWeaponRuntimeVFX.SpawnAoEBurst(enemyHealth.transform.position, radius, StatusWeaponRuntimeVFX.VfxTheme.Lightning, 0.34f);
        DealAoEDamage(enemyHealth.transform.position, radius, thunderDamage, null, weaponData, weaponInventory, equippedWeapon, damageTracker);
    }

    static void TryGroveRoot(EnemyHealth enemyHealth, WeaponData weaponData, SynergyStats stats)
    {
        if (!stats.ancientGroveRootUnlocked) return;
        if (weaponData.cultType != CultType.AncientGrove && !weaponData.appliesRoot) return;
        if (Random.value > (stats.groveBloomUnlocked ? 0.30f : 0.18f)) return;

        EnemyStatusEffects status = enemyHealth.GetComponent<EnemyStatusEffects>();
        if (status == null)
            status = enemyHealth.gameObject.AddComponent<EnemyStatusEffects>();

        float duration = stats.groveBloomUnlocked ? 1.4f : 0.8f;
        duration *= 1f + stats.rootDurationPercent / 100f;
        EnemySynergyVisualFeedback.SpawnFloatingLabel(enemyHealth.transform.position, "GROVE", EnemySynergyVisualFeedback.VisualTheme.Nature, 0.26f, 0.55f);
        EnemySynergyVisualFeedback.PulseEnemy(enemyHealth.gameObject, EnemySynergyVisualFeedback.VisualTheme.Nature, 0.20f, 1f);
        status.ApplyRoot(duration);
    }

    static void TryBloodHealing(WeaponData weaponData, int damageDealt, WeaponInventory weaponInventory, SynergyStats stats)
    {
        if (!stats.bloodHealUnlocked) return;
        if (weaponInventory == null) return;
        if (weaponData.cultType != CultType.CrimsonRite && !weaponData.appliesBleed) return;

        PlayerHealth playerHealth = weaponInventory.GetComponent<PlayerHealth>();
        if (playerHealth == null) return;

        float healPercent = stats.bloodFeastUnlocked ? 0.06f : 0.025f;
        int healAmount = Mathf.Max(1, Mathf.RoundToInt(damageDealt * healPercent));
        playerHealth.Heal(healAmount);
        EnemySynergyVisualFeedback.SpawnBloodHeal(weaponInventory.transform.position, healAmount);
    }

    static void TryExecution(EnemyHealth enemyHealth, WeaponData weaponData, SynergyStats stats)
    {
        if (!stats.executionUnlocked) return;
        if (stats.executionThresholdPercent <= 0f) return;
        if (weaponData.cultType != CultType.VeilOfEclipse && weaponData.orderType != OrderType.ShadowVeil)
            return;

        if (enemyHealth.maxHealth <= 0) return;

        float healthPercent = (float)enemyHealth.currentHealth / enemyHealth.maxHealth * 100f;
        if (healthPercent <= stats.executionThresholdPercent && enemyHealth.currentHealth > 0)
        {
            EnemySynergyVisualFeedback.SpawnExecution(enemyHealth.transform.position);
            EnemySynergyVisualFeedback.PulseEnemy(enemyHealth.gameObject, EnemySynergyVisualFeedback.VisualTheme.Shadow, 0.16f, 1f);
            enemyHealth.TakeDamage(enemyHealth.currentHealth + 999, Vector2.zero, 0f, true);
        }
    }

    static void DealAoEDamage(
        Vector3 center,
        float radius,
        int damage,
        EnemyHealth excludedEnemy,
        WeaponData weaponData,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker
    )
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
        HashSet<EnemyHealth> damaged = new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null)
                enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null) continue;
            if (enemy == excludedEnemy) continue;
            if (damaged.Contains(enemy)) continue;

            damaged.Add(enemy);
            Vector2 knockback = enemy.transform.position - center;
            enemy.TakeDamage(damage, knockback, 0.8f);

            if (equippedWeapon != null)
                equippedWeapon.totalDamageDone += damage;

            if (damageTracker != null && equippedWeapon != null)
                damageTracker.AddDamage(equippedWeapon.DamageKey, damage);
        }
    }
}
