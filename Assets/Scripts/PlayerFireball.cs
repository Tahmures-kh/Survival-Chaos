using UnityEngine;
using System.Collections.Generic;

public class PlayerFireball : MonoBehaviour
{
    public WeaponData weaponData;
    public GameObject fireballPrefab;

    public float fireballRange = 8f;

    private WeaponInventory weaponInventory;
    private PlayerAttributes attributes;

    void Start()
    {
        weaponInventory = GetComponent<WeaponInventory>();
        attributes = GetComponent<PlayerAttributes>();
    }

    void Update()
    {
        if (weaponData == null) return;
        if (fireballPrefab == null) return;
        if (weaponInventory == null) return;

        List<EquippedWeapon> fireballWeapons =
            weaponInventory.GetEquippedWeapons(weaponData);

        foreach (EquippedWeapon equippedWeapon in fireballWeapons)
        {
            if (equippedWeapon == null) continue;

            float cooldown = GetModifiedCooldown(equippedWeapon);

            if (Time.time < equippedWeapon.lastAttackTime + cooldown)
                continue;

            GameObject nearestEnemy = FindNearestEnemy();

            if (nearestEnemy != null)
            {
                ShootFireball(nearestEnemy, equippedWeapon);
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

            if (distance < nearestDistance && distance <= fireballRange)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    void ShootFireball(GameObject enemy, EquippedWeapon equippedWeapon)
    {
        Vector2 direction = enemy.transform.position - transform.position;

        GameObject fireball = Instantiate(
            fireballPrefab,
            transform.position,
            Quaternion.identity
        );

        FireballProjectile projectile = fireball.GetComponent<FireballProjectile>();

        if (projectile != null)
        {
            int finalDamage = DamageCalculator.CalculateWeaponDamage(
                equippedWeapon.weaponData,
                attributes,
                0,
                weaponInventory
            );


            projectile.Setup(direction, finalDamage, equippedWeapon.DamageKey);
        }
    }
}