using UnityEngine;
using System.Collections.Generic;

public class PlayerAutoAttack : MonoBehaviour
{
    public WeaponData weaponData;

    public float attackRange = 2f;

    public GameObject slashPrefab;

    private DamageTracker damageTracker;
    private PlayerAttributes attributes;
    private WeaponInventory weaponInventory;

    void Start()
    {
        damageTracker = GetComponent<DamageTracker>();
        attributes = GetComponent<PlayerAttributes>();
        weaponInventory = GetComponent<WeaponInventory>();
    }

    void Update()
    {
        if (weaponData == null) return;
        if (weaponInventory == null) return;

        List<EquippedWeapon> swordWeapons =
            weaponInventory.GetEquippedWeapons(weaponData);

        foreach (EquippedWeapon equippedWeapon in swordWeapons)
        {
            if (equippedWeapon == null) continue;

            float cooldown = GetModifiedCooldown(equippedWeapon);

            if (Time.time < equippedWeapon.lastAttackTime + cooldown)
                continue;

            GameObject nearestEnemy = FindNearestEnemy();

            if (nearestEnemy != null)
            {
                AttackEnemy(nearestEnemy, equippedWeapon);
                equippedWeapon.lastAttackTime = Time.time;
            }
        }
    }

    float GetModifiedCooldown(EquippedWeapon equippedWeapon)
    {
        return equippedWeapon.GetCurrentCooldown(attributes, weaponInventory);
    }

    GameObject FindNearestEnemy()
    {
        // Uses the global living-enemy registry instead of a full scene scan.
        var living = EnemyHealth.Living;
        int livingCount = living.Count;
        GameObject[] enemies = new GameObject[livingCount];
        for (int li = 0; li < livingCount; li++)
            enemies[li] = living[li] != null ? living[li].gameObject : null;

        GameObject nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance && distance <= attackRange)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    void AttackEnemy(GameObject enemy, EquippedWeapon equippedWeapon)
    {
        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

        if (enemyHealth == null) return;

        int finalDamage = DamageCalculator.CalculateWeaponDamage(
            equippedWeapon.weaponData,
            attributes,
            0,
            weaponInventory
        );


        Vector2 knockbackDirection =
            enemy.transform.position - transform.position;

        enemyHealth.TakeDamage(finalDamage, knockbackDirection, 3f, DamageCalculator.LastHitWasCritical);
        ShopCombatUtility.ApplyLifesteal(gameObject, weaponData.attackType, finalDamage);

        equippedWeapon.totalDamageDone += finalDamage;

        if (damageTracker != null)
        {
            damageTracker.AddDamage(equippedWeapon.DamageKey, finalDamage);
        }

        ShowSlash(enemy.transform.position);
    }

    void ShowSlash(Vector3 enemyPosition)
    {
        if (slashPrefab == null) return;

        Vector3 direction = enemyPosition - transform.position;
        direction.z = 0;

        Vector3 spawnPosition =
            transform.position +
            direction.normalized * 0.8f;

        GameObject slash =
            Instantiate(slashPrefab, spawnPosition, Quaternion.identity);

        float angle =
            Mathf.Atan2(direction.y, direction.x) *
            Mathf.Rad2Deg;

        slash.transform.rotation =
            Quaternion.Euler(0, 0, angle);

        Destroy(slash, 0.15f);
    }
}