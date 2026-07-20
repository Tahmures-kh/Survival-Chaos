using UnityEngine;
using System.Collections.Generic;

public class PlayerBow : MonoBehaviour
{
    public WeaponData weaponData;
    public GameObject arrowPrefab;

    public float bowRange = 10f;
    public float arrowSpacing = 0.25f;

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
        if (arrowPrefab == null) return;
        if (weaponInventory == null) return;

        List<EquippedWeapon> bowWeapons =
            weaponInventory.GetEquippedWeapons(weaponData);

        for (int i = 0; i < bowWeapons.Count; i++)
        {
            EquippedWeapon equippedWeapon = bowWeapons[i];

            if (equippedWeapon == null) continue;

            float cooldown = GetModifiedCooldown(equippedWeapon);

            if (Time.time < equippedWeapon.lastAttackTime + cooldown)
                continue;

            GameObject nearestEnemy = FindNearestEnemy();

            if (nearestEnemy != null)
            {
                ShootArrow(nearestEnemy, equippedWeapon, i);
                equippedWeapon.lastAttackTime = Time.time + (i * arrowSpacing);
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

            if (distance < nearestDistance && distance <= bowRange)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    void ShootArrow(GameObject enemy, EquippedWeapon equippedWeapon, int weaponIndex)
    {
        Vector2 direction = enemy.transform.position - transform.position;
        Vector2 normalizedDirection = direction.normalized;

        Vector2 sideOffset =
            Vector2.Perpendicular(normalizedDirection) *
            ((weaponIndex + 1) * arrowSpacing);

        GameObject arrow = Instantiate(
            arrowPrefab,
            (Vector2)transform.position + sideOffset,
            Quaternion.identity
        );

        ArrowProjectile projectile = arrow.GetComponent<ArrowProjectile>();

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