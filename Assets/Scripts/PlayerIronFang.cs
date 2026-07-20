using UnityEngine;
using System.Collections.Generic;

public class PlayerIronFang : MonoBehaviour
{
    public WeaponData weaponData;
    public GameObject slashPrefab;

    public float attackRange = 2.4f;
    public float cleaveRadius = 1.3f;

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
        if (weaponData == null || weaponInventory == null) return;

        List<EquippedWeapon> weapons = weaponInventory.GetEquippedWeapons(weaponData);

        foreach (EquippedWeapon equippedWeapon in weapons)
        {
            if (Time.time < equippedWeapon.lastAttackTime + equippedWeapon.GetCurrentCooldown(attributes, weaponInventory))
                continue;

            GameObject enemy = FindNearestEnemy();

            if (enemy != null)
            {
                Attack(enemy, equippedWeapon);
                equippedWeapon.lastAttackTime = Time.time;
            }
        }
    }

    GameObject FindNearestEnemy()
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

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance && distance <= attackRange)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void Attack(GameObject target, EquippedWeapon equippedWeapon)
    {
        int damage = DamageCalculator.CalculateWeaponDamage(equippedWeapon.weaponData, attributes, 0, weaponInventory);

        Collider2D[] hits = Physics2D.OverlapCircleAll(target.transform.position, cleaveRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();
            if (enemyHealth == null) continue;

            Vector2 knockbackDirection = hit.transform.position - transform.position;
            enemyHealth.TakeDamage(damage, knockbackDirection, 3.5f, DamageCalculator.LastHitWasCritical);
            ShopCombatUtility.ApplyLifesteal(gameObject, equippedWeapon.weaponData.attackType, damage);

            equippedWeapon.totalDamageDone += damage;

            if (damageTracker != null)
                damageTracker.AddDamage(equippedWeapon.DamageKey, damage);
        }

        ShowSlash(target.transform.position);
    }

    void ShowSlash(Vector3 targetPosition)
    {
        if (slashPrefab == null) return;

        Vector3 direction = targetPosition - transform.position;
        direction.z = 0;

        GameObject slash = Instantiate(
            slashPrefab,
            transform.position + direction.normalized * 0.9f,
            Quaternion.identity
        );

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        slash.transform.rotation = Quaternion.Euler(0, 0, angle);

        Destroy(slash, 0.18f);
    }
}