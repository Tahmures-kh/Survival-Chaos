using UnityEngine;
using System.Collections.Generic;

public class PlayerLightning : MonoBehaviour
{
    public WeaponData weaponData;
    public GameObject lightningEffectPrefab;

    public float lightningRange = 9f;
    public float lightningSpacing = 0.15f;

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
        if (weaponData == null) return;
        if (weaponInventory == null) return;

        List<EquippedWeapon> lightningWeapons =
            weaponInventory.GetEquippedWeapons(weaponData);

        for (int i = 0; i < lightningWeapons.Count; i++)
        {
            EquippedWeapon equippedWeapon = lightningWeapons[i];

            if (equippedWeapon == null) continue;

            float cooldown = GetModifiedCooldown(equippedWeapon);

            if (Time.time < equippedWeapon.lastAttackTime + cooldown)
                continue;

            GameObject targetEnemy = FindRandomEnemyInRange();

            if (targetEnemy != null)
            {
                StrikeEnemy(targetEnemy, equippedWeapon);
                equippedWeapon.lastAttackTime = Time.time + (i * lightningSpacing);
            }
        }
    }

    float GetModifiedCooldown(EquippedWeapon equippedWeapon)
    {
        return equippedWeapon.GetCurrentCooldown(attributes, weaponInventory);
    }

    GameObject FindRandomEnemyInRange()
    {
        // Uses the global living-enemy registry instead of a full scene scan.
        var living = EnemyHealth.Living;
        int livingCount = living.Count;
        GameObject[] enemies = new GameObject[livingCount];
        for (int li = 0; li < livingCount; li++)
            enemies[li] = living[li] != null ? living[li].gameObject : null;

        List<GameObject> validEnemies = new List<GameObject>();

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= lightningRange)
                validEnemies.Add(enemy);
        }

        if (validEnemies.Count == 0)
            return null;

        int randomIndex = Random.Range(0, validEnemies.Count);
        return validEnemies[randomIndex];
    }

    void StrikeEnemy(GameObject enemy, EquippedWeapon equippedWeapon)
    {
        if (enemy == null) return;

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

        if (enemyHealth == null)
            return;

        int finalDamage = DamageCalculator.CalculateWeaponDamage(
            equippedWeapon.weaponData,
            attributes,
            0,
            weaponInventory
        );


        Vector2 knockbackDirection = enemy.transform.position - transform.position;

        enemyHealth.TakeDamage(finalDamage, knockbackDirection, 0.5f, DamageCalculator.LastHitWasCritical);
        ShopCombatUtility.ApplyLifesteal(gameObject, weaponData.attackType, finalDamage);

        equippedWeapon.totalDamageDone += finalDamage;

        if (damageTracker != null)
            damageTracker.AddDamage(equippedWeapon.DamageKey, finalDamage);

        SpawnLightningEffect(enemy.transform.position);
    }

    void SpawnLightningEffect(Vector3 targetPosition)
    {
        if (lightningEffectPrefab == null)
            return;

        GameObject effect = Instantiate(
            lightningEffectPrefab,
            Vector3.zero,
            Quaternion.identity
        );

        LightningEffect lightningEffect = effect.GetComponent<LightningEffect>();

        if (lightningEffect != null)
            lightningEffect.Setup(transform.position, targetPosition);
    }
}