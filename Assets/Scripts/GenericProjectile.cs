using UnityEngine;
using System.Collections.Generic;

public class GenericProjectile : MonoBehaviour
{
    private Vector3 direction;
    private WeaponData weaponData;
    private EquippedWeapon equippedWeapon;
    private PlayerAttributes attributes;
    private WeaponInventory weaponInventory;
    private DamageTracker damageTracker;

    private bool initialized = false;
    private int enemiesHit = 0;

    private HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    public void Setup(
        Vector3 targetPosition,
        WeaponData data,
        EquippedWeapon weapon,
        PlayerAttributes playerAttributes,
        WeaponInventory inventory
    )
    {
        weaponData = data;
        equippedWeapon = weapon;
        attributes = playerAttributes;
        weaponInventory = inventory;

        direction = (targetPosition - transform.position).normalized;

        if (weaponInventory != null)
            damageTracker = weaponInventory.GetComponent<DamageTracker>();

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        BuildProjectileVisual();

        initialized = true;

        Destroy(gameObject, weaponData.projectileLifetime);
    }

    void BuildProjectileVisual()
    {
        if (weaponData == null) return;

        if (weaponData.projectileVisualPrefab != null)
        {
            GameObject visual = Instantiate(
                weaponData.projectileVisualPrefab,
                transform
            );

            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale =
                Vector3.one * weaponData.projectileVisualScale;
            visual.transform.localRotation =
                Quaternion.Euler(0, 0, weaponData.projectileVisualRotationOffset);
        }

        // V18 fallback/additive visual: arrows, fireballs, frost shards,
        // lightning bolts, shadow/magic orbs, with trails.
        WeaponRuntimeVFX.BuildProjectileVisual(gameObject, weaponData);
    }

    void Update()
    {
        if (!initialized || weaponData == null) return;

        float speed = weaponData.projectileSpeed;

        if (attributes != null)
            speed *= attributes.projectileSpeedMultiplier;

        PlayerShopStats shopStats = null;
        if (weaponInventory != null)
            shopStats = weaponInventory.GetComponent<PlayerShopStats>();

        if (shopStats != null)
            speed *= 1f + shopStats.projectileSpeedPercent;

        SynergyStats synergyStats = GetSynergyStats();
        if (synergyStats != null && weaponData.behaviorType == WeaponBehaviorType.Projectile)
            speed *= 1f + synergyStats.projectileSpeedPercent / 100f;

        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        TryHit(collision);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryHit(collision.collider);
    }

    EnemyHealth GetEnemyHealth(Collider2D collision)
    {
        EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();

        if (enemyHealth == null)
            enemyHealth = collision.GetComponentInParent<EnemyHealth>();

        return enemyHealth;
    }

    void TryHit(Collider2D collision)
    {
        if (!initialized) return;

        EnemyHealth enemyHealth = GetEnemyHealth(collision);
        if (enemyHealth == null) return;

        if (hitEnemies.Contains(enemyHealth))
            return;

        HitEnemy(enemyHealth);

        if (weaponData.explodesOnHit)
        {
            WeaponRuntimeVFX.SpawnExplosion(transform.position, weaponData.explosionRadius, weaponData);
            Explode(enemyHealth, CalculateDamage());
            Destroy(gameObject);
            return;
        }

        if (weaponData.canChain)
        {
            ChainLightning(enemyHealth, CalculateDamage());
            Destroy(gameObject);
            return;
        }

        if (!weaponData.canPierce)
        {
            Destroy(gameObject);
            return;
        }

        int maxHits = 1 + weaponData.pierceCount;
        SynergyStats synergyStats = GetSynergyStats();
        if (synergyStats != null && weaponData.behaviorType == WeaponBehaviorType.Projectile)
            maxHits += synergyStats.projectilePierceBonus;

        if (enemiesHit >= maxHits)
        {
            Destroy(gameObject);
        }
    }

    void HitEnemy(EnemyHealth enemyHealth)
    {
        if (enemyHealth == null) return;
        if (hitEnemies.Contains(enemyHealth)) return;

        hitEnemies.Add(enemyHealth);

        int damage = CalculateDamage();
        DamageEnemy(enemyHealth, damage);
        WeaponRuntimeVFX.SpawnProjectileImpact(enemyHealth.transform.position, weaponData);

        enemiesHit++;
    }

    int CalculateDamage()
    {
        int damage = DamageCalculator.CalculateWeaponDamage(
            weaponData,
            attributes,
            0,
            weaponInventory
        );

        return damage;
    }

    void DamageEnemy(EnemyHealth enemyHealth, int damage)
    {
        Vector2 knockbackDirection =
            enemyHealth.transform.position - transform.position;

        enemyHealth.TakeDamage(damage, knockbackDirection, 2.5f, DamageCalculator.LastHitWasCritical);
        if (weaponInventory != null)
            ShopCombatUtility.ApplyLifesteal(weaponInventory.gameObject, weaponData.attackType, damage);

        if (equippedWeapon != null)
            equippedWeapon.totalDamageDone += damage;

        if (damageTracker != null && equippedWeapon != null)
            damageTracker.AddDamage(equippedWeapon.DamageKey, damage);

        ApplyWeaponStatuses(enemyHealth, damage);
    }

    void Explode(EnemyHealth directHitEnemy, int originalDamage)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            weaponData.explosionRadius
        );

        int explosionDamage = Mathf.RoundToInt(
            originalDamage * weaponData.explosionDamageMultiplier
        );

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemyHealth = GetEnemyHealth(hit);
            if (enemyHealth == null) continue;
            if (enemyHealth == directHitEnemy) continue;
            if (hitEnemies.Contains(enemyHealth)) continue;

            hitEnemies.Add(enemyHealth);
            DamageEnemy(enemyHealth, explosionDamage);
        }
    }

    void ChainLightning(EnemyHealth firstEnemy, int originalDamage)
    {
        EnemyHealth currentEnemy = firstEnemy;

        int chainDamage = Mathf.RoundToInt(
            originalDamage * weaponData.chainDamageMultiplier
        );

        SynergyStats synergyStats = GetSynergyStats();
        int finalChainCount = weaponData.chainCount;
        float finalChainRadius = weaponData.chainRadius;

        if (synergyStats != null && weaponData.cultType == CultType.ThunderTribe)
        {
            finalChainCount += synergyStats.chainBonus;
            finalChainRadius *= 1f + synergyStats.chainRangePercent / 100f;
        }

        for (int i = 0; i < finalChainCount; i++)
        {
            EnemyHealth nextEnemy = FindNearestUnhitEnemy(
                currentEnemy.transform.position,
                finalChainRadius
            );

            if (nextEnemy == null)
                break;

            hitEnemies.Add(nextEnemy);
            DamageEnemy(nextEnemy, chainDamage);

            SpawnChainEffect(
                currentEnemy.transform.position,
                nextEnemy.transform.position
            );

            currentEnemy = nextEnemy;
        }
    }

    void ApplyWeaponStatuses(EnemyHealth enemyHealth, int hitDamage)
    {
        if (enemyHealth == null || weaponData == null) return;

        EnemyStatusEffects statusEffects =
            enemyHealth.GetComponent<EnemyStatusEffects>();

        if (statusEffects == null)
            statusEffects = enemyHealth.gameObject.AddComponent<EnemyStatusEffects>();

        statusEffects.ApplyStatusesFromWeapon(
            weaponData,
            hitDamage,
            weaponInventory,
            equippedWeapon,
            damageTracker
        );
    }

    void SpawnChainEffect(Vector3 startPosition, Vector3 endPosition)
    {
        bool usedPrefab = false;

        if (weaponData.chainEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                weaponData.chainEffectPrefab,
                Vector3.zero,
                Quaternion.identity
            );

            LightningEffect lightningEffect =
                effect.GetComponent<LightningEffect>();

            if (lightningEffect != null)
            {
                lightningEffect.Setup(
                    startPosition,
                    endPosition
                );
                usedPrefab = true;
            }
        }

        if (!usedPrefab)
            WeaponRuntimeVFX.SpawnLightningBolt(startPosition, endPosition, weaponData);
    }

    SynergyStats GetSynergyStats()
    {
        if (SynergyManager.Instance == null)
            return null;

        return SynergyManager.Instance.GetStats();
    }

    EnemyHealth FindNearestUnhitEnemy(Vector3 fromPosition, float radius)
    {
        // Uses the global living-enemy registry instead of a full scene scan.
        var enemies = EnemyHealth.Living;

        EnemyHealth nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null) continue;
            if (hitEnemies.Contains(enemy)) continue;

            float distance = Vector2.Distance(
                fromPosition,
                enemy.transform.position
            );

            if (distance <= radius && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }
}