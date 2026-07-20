using UnityEngine;
using System.Collections.Generic;

public class GenericLightningStrikeWeapon : MonoBehaviour
{
    private WeaponInventory weaponInventory;
    private PlayerAttributes attributes;
    private DamageTracker damageTracker;

    [Header("Sky Strike Visual")]
    public float skyHeight = 5f;

    void Start()
    {
        weaponInventory = GetComponent<WeaponInventory>();
        attributes = GetComponent<PlayerAttributes>();
        damageTracker = GetComponent<DamageTracker>();
    }

    void Update()
    {
        if (weaponInventory == null) return;

        List<EquippedWeapon> weapons = weaponInventory.GetAllEquippedWeapons();

        foreach (EquippedWeapon equippedWeapon in weapons)
        {
            if (equippedWeapon == null || equippedWeapon.weaponData == null)
                continue;

            WeaponData data = equippedWeapon.weaponData;

            if (data.behaviorType != WeaponBehaviorType.LightningStrike)
                continue;

            float cooldown = equippedWeapon.GetCurrentCooldown(attributes, weaponInventory);

            float nextAttackTime =
                equippedWeapon.lastAttackTime + cooldown + equippedWeapon.attackDelayOffset;

            if (Time.time < nextAttackTime)
                continue;

            EnemyHealth target = FindNearestEnemy(GetCastRange(data));

            if (target != null)
            {
                Strike(target, equippedWeapon);
                equippedWeapon.lastAttackTime = Time.time - equippedWeapon.attackDelayOffset;
            }
        }
    }

    float GetCastRange(WeaponData data)
    {
        float range = data != null ? data.attackRange : 0f;
        PlayerShopStats shopStats = weaponInventory != null ? weaponInventory.GetComponent<PlayerShopStats>() : null;
        if (shopStats != null)
            range *= 1f + shopStats.castRangePercent;
        return range;
    }

    EnemyHealth FindNearestEnemy(float attackRange)
    {
        // Uses the global living-enemy registry instead of a full scene scan.
        var enemies = EnemyHealth.Living;

        EnemyHealth nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= attackRange && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void Strike(EnemyHealth firstEnemy, EquippedWeapon equippedWeapon)
    {
        if (firstEnemy == null || equippedWeapon == null || equippedWeapon.weaponData == null) return;

        WeaponData data = equippedWeapon.weaponData;

        HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

        int damage = CalculateDamage(data);

        DamageEnemy(firstEnemy, damage, equippedWeapon);
        hitEnemies.Add(firstEnemy);

        SpawnSkyLightning(firstEnemy.transform.position, data);

        if (data.canChain)
            ChainLightning(firstEnemy, damage, equippedWeapon, hitEnemies);
    }

    int CalculateDamage(WeaponData data)
    {
        return DamageCalculator.CalculateWeaponDamage(data, attributes, 0, weaponInventory);
    }

    void DamageEnemy(EnemyHealth enemyHealth, int damage, EquippedWeapon equippedWeapon)
    {
        if (enemyHealth == null || equippedWeapon == null || equippedWeapon.weaponData == null) return;

        Vector2 knockbackDirection = enemyHealth.transform.position - transform.position;

        enemyHealth.TakeDamage(damage, knockbackDirection, 2.5f, DamageCalculator.LastHitWasCritical);
        ShopCombatUtility.ApplyLifesteal(gameObject, equippedWeapon.weaponData.attackType, damage);

        equippedWeapon.totalDamageDone += damage;

        if (damageTracker != null)
            damageTracker.AddDamage(equippedWeapon.DamageKey, damage);

        ApplyWeaponStatuses(enemyHealth, equippedWeapon.weaponData, damage, equippedWeapon);
    }

    void ApplyWeaponStatuses(EnemyHealth enemyHealth, WeaponData data, int hitDamage, EquippedWeapon equippedWeapon)
    {
        if (enemyHealth == null || data == null) return;

        EnemyStatusEffects statusEffects = enemyHealth.GetComponent<EnemyStatusEffects>();

        if (statusEffects == null)
            statusEffects = enemyHealth.gameObject.AddComponent<EnemyStatusEffects>();

        statusEffects.ApplyStatusesFromWeapon(
            data,
            hitDamage,
            weaponInventory,
            equippedWeapon,
            damageTracker
        );
    }

    void SpawnSkyLightning(Vector3 targetPosition, WeaponData data)
    {
        Vector3 startPosition = targetPosition + Vector3.up * skyHeight;
        Vector3 endPosition = targetPosition;

        bool usedPrefab = false;

        if (data.chainEffectPrefab != null)
        {
            GameObject effect = Instantiate(data.chainEffectPrefab, Vector3.zero, Quaternion.identity);

            LightningEffect lightningEffect = effect.GetComponent<LightningEffect>();

            if (lightningEffect != null)
            {
                lightningEffect.Setup(startPosition, endPosition);
                usedPrefab = true;
            }
        }

        if (!usedPrefab)
            WeaponRuntimeVFX.SpawnLightningBolt(startPosition, endPosition, data);

        WeaponRuntimeVFX.SpawnProjectileImpact(targetPosition, data, 0.9f);
    }

    void ChainLightning(
        EnemyHealth firstEnemy,
        int originalDamage,
        EquippedWeapon equippedWeapon,
        HashSet<EnemyHealth> hitEnemies
    )
    {
        WeaponData data = equippedWeapon.weaponData;
        EnemyHealth currentEnemy = firstEnemy;

        int chainDamage = Mathf.RoundToInt(originalDamage * data.chainDamageMultiplier);

        SynergyStats synergyStats = GetSynergyStats();
        int finalChainCount = data.chainCount;
        float finalChainRadius = data.chainRadius;

        if (synergyStats != null && data.cultType == CultType.ThunderTribe)
        {
            finalChainCount += synergyStats.chainBonus;
            finalChainRadius *= 1f + synergyStats.chainRangePercent / 100f;
        }

        for (int i = 0; i < finalChainCount; i++)
        {
            EnemyHealth nextEnemy = FindNearestUnhitEnemy(
                currentEnemy.transform.position,
                finalChainRadius,
                hitEnemies
            );

            if (nextEnemy == null)
                break;

            SpawnChainEffect(currentEnemy.transform.position, nextEnemy.transform.position, data);

            DamageEnemy(nextEnemy, chainDamage, equippedWeapon);
            hitEnemies.Add(nextEnemy);

            currentEnemy = nextEnemy;
        }
    }

    EnemyHealth FindNearestUnhitEnemy(
        Vector3 fromPosition,
        float radius,
        HashSet<EnemyHealth> hitEnemies
    )
    {
        // Uses the global living-enemy registry instead of a full scene scan.
        var enemies = EnemyHealth.Living;

        EnemyHealth nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null) continue;
            if (hitEnemies.Contains(enemy)) continue;

            float distance = Vector2.Distance(fromPosition, enemy.transform.position);

            if (distance <= radius && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void SpawnChainEffect(Vector3 startPosition, Vector3 endPosition, WeaponData data)
    {
        bool usedPrefab = false;

        if (data.chainEffectPrefab != null)
        {
            GameObject effect = Instantiate(data.chainEffectPrefab, Vector3.zero, Quaternion.identity);

            LightningEffect lightningEffect = effect.GetComponent<LightningEffect>();

            if (lightningEffect != null)
            {
                lightningEffect.Setup(startPosition, endPosition);
                usedPrefab = true;
            }
        }

        if (!usedPrefab)
            WeaponRuntimeVFX.SpawnLightningBolt(startPosition, endPosition, data);
    }

    SynergyStats GetSynergyStats()
    {
        if (SynergyManager.Instance == null)
            return null;

        return SynergyManager.Instance.GetStats();
    }
}
