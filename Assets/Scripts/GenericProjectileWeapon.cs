using UnityEngine;
using System.Collections.Generic;

public class GenericProjectileWeapon : MonoBehaviour
{
    private WeaponInventory weaponInventory;
    private PlayerAttributes attributes;

    void Start()
    {
        weaponInventory = GetComponent<WeaponInventory>();
        attributes = GetComponent<PlayerAttributes>();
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

            // V14 safeguard:
            // Glacial Nova and Vine Prison are area weapons. Even if their old assets
            // accidentally still say Projectile, do not let this projectile script fire them.
            if (IsAreaStatusWeapon(data))
                continue;

            if (data.behaviorType != WeaponBehaviorType.Projectile)
                continue;

            if (data.projectilePrefab == null)
                continue;

            float cooldown = equippedWeapon.GetCurrentCooldown(attributes, weaponInventory);
            float nextAttackTime = equippedWeapon.lastAttackTime + cooldown + equippedWeapon.attackDelayOffset;

            if (Time.time < nextAttackTime)
                continue;

            GameObject enemy = FindNearestEnemy(GetRangedAttackRange(data));

            if (enemy != null)
            {
                Shoot(enemy, equippedWeapon);
                equippedWeapon.lastAttackTime = Time.time - equippedWeapon.attackDelayOffset;
            }
        }
    }

    bool IsAreaStatusWeapon(WeaponData data)
    {
        if (data == null || string.IsNullOrEmpty(data.weaponName)) return false;

        string n = data.weaponName.ToLowerInvariant().Replace(" ", "");
        return n.Contains("glacialnova") || n.Contains("vineprison");
    }

    float GetRangedAttackRange(WeaponData data)
    {
        float range = data != null ? data.attackRange : 0f;
        PlayerShopStats shopStats = weaponInventory != null ? weaponInventory.GetComponent<PlayerShopStats>() : null;
        if (shopStats != null)
            range *= 1f + shopStats.attackRangePercent;
        return range;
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

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance && distance <= attackRange)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void Shoot(GameObject target, EquippedWeapon equippedWeapon)
    {
        WeaponData data = equippedWeapon.weaponData;

        GameObject projectileObject = Instantiate(
            data.projectilePrefab,
            transform.position,
            Quaternion.identity
        );

        GenericProjectile projectile = projectileObject.GetComponent<GenericProjectile>();

        if (projectile != null)
        {
            projectile.Setup(
                target.transform.position,
                data,
                equippedWeapon,
                attributes,
                weaponInventory
            );
        }
    }
}
