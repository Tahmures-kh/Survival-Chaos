using UnityEngine;
using System.Collections.Generic;

public class GenericMeleeWeapon : MonoBehaviour
{
    private WeaponInventory weaponInventory;
    private PlayerAttributes attributes;
    private DamageTracker damageTracker;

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

            if (data.behaviorType != WeaponBehaviorType.Melee)
                continue;

            float cooldown = equippedWeapon.GetCurrentCooldown(attributes, weaponInventory);
            float nextAttackTime =
                equippedWeapon.lastAttackTime +
                cooldown +
                equippedWeapon.attackDelayOffset;

            if (Time.time < nextAttackTime)
                continue;

            GameObject enemy = FindNearestEnemy(data.attackRange);

            if (enemy != null)
            {
                Attack(enemy, equippedWeapon);
                equippedWeapon.lastAttackTime =
                    Time.time - equippedWeapon.attackDelayOffset;
            }
        }
    }

    GameObject FindNearestEnemy(float attackRange)
    {
        // Uses the global living-enemy registry instead of a full scene scan.
        var living = EnemyHealth.Living;
        int livingCount = living.Count;
        GameObject[] enemies = new GameObject[livingCount];
        for (int li = 0; li < livingCount; li++)
            enemies[li] = living[li] != null ? living[li].gameObject : null;

        GameObject nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance && distance <= attackRange)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    float GetCleaveRadius(WeaponData data)
    {
        float radius = data != null ? data.cleaveRadius : 1.5f;
        PlayerShopStats shopStats = weaponInventory != null ? weaponInventory.GetComponent<PlayerShopStats>() : null;
        if (shopStats != null)
            radius *= 1f + shopStats.cleaveRadiusPercent;
        return radius;
    }

    void Attack(GameObject target, EquippedWeapon equippedWeapon)
    {
        WeaponData data = equippedWeapon.weaponData;

        int damage = DamageCalculator.CalculateWeaponDamage(data, attributes, 0, weaponInventory);

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            target.transform.position,
            GetCleaveRadius(data)
        );

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();

            if (enemyHealth == null)
                enemyHealth = hit.GetComponentInParent<EnemyHealth>();

            if (enemyHealth == null) continue;

            Vector2 knockbackDirection =
                enemyHealth.transform.position - transform.position;

            enemyHealth.TakeDamage(damage, knockbackDirection, 3.5f, DamageCalculator.LastHitWasCritical);
            ShopCombatUtility.ApplyLifesteal(gameObject, data.attackType, damage);

            equippedWeapon.totalDamageDone += damage;

            if (damageTracker != null)
                damageTracker.AddDamage(equippedWeapon.DamageKey, damage);

            ApplyWeaponStatuses(enemyHealth, data, damage, equippedWeapon);
        }

        ShowSlash(target.transform.position, data);
    }

    void ApplyWeaponStatuses(
        EnemyHealth enemyHealth,
        WeaponData data,
        int hitDamage,
        EquippedWeapon equippedWeapon
    )
    {
        if (enemyHealth == null || data == null) return;

        EnemyStatusEffects statusEffects =
            enemyHealth.GetComponent<EnemyStatusEffects>();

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

    void ShowSlash(Vector3 targetPosition, WeaponData data)
    {
        if (data != null && data.attackVisualPrefab != null)
        {
            Vector3 direction = targetPosition - transform.position;
            direction.z = 0;

            GameObject slash = Instantiate(
                data.attackVisualPrefab,
                transform.position + direction.normalized * 0.9f,
                Quaternion.identity
            );

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            slash.transform.rotation = Quaternion.Euler(0, 0, angle);

            Destroy(slash, 0.18f);
        }

        // V18 fallback: even if no prefab is assigned, melee weapons now get
        // a real visible sword/slash arc. This keeps weapon feel independent
        // from manual prefab setup.
        WeaponRuntimeVFX.SpawnMeleeSlash(transform.position, targetPosition, data);
    }
}