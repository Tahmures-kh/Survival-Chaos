using UnityEngine;
using System.Collections.Generic;

public class GenericAreaWeapon : MonoBehaviour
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

            if (!ShouldHandleAsAreaWeapon(data))
                continue;

            float cooldown = equippedWeapon.GetCurrentCooldown(attributes, weaponInventory);
            float nextAttackTime = equippedWeapon.lastAttackTime + cooldown + equippedWeapon.attackDelayOffset;

            if (Time.time < nextAttackTime)
                continue;

            Vector3 center = GetAttackCenter(data);

            // Was `center == Vector3.positiveInfinity`, which never fires:
            // Unity's Vector3 equality is (a-b).sqrMagnitude < epsilon, and
            // Infinity - Infinity = NaN, so the comparison is always false.
            // That let Vine Prison cast at (Infinity, Infinity, Infinity)
            // whenever no enemy was in range - the "Area Vine" console error.
            if (float.IsInfinity(center.x) || float.IsInfinity(center.y))
                continue;

            CastArea(center, equippedWeapon);
            equippedWeapon.lastAttackTime = Time.time - equippedWeapon.attackDelayOffset;
        }
    }

    bool ShouldHandleAsAreaWeapon(WeaponData data)
    {
        if (data == null) return false;

        if (data.behaviorType == WeaponBehaviorType.Aura)
            return true;

        // V14 fallback: handle these correctly even if the asset was not fixed yet.
        string n = GetNormalizedName(data);
        return n.Contains("glacialnova") || n.Contains("vineprison");
    }

    string GetNormalizedName(WeaponData data)
    {
        if (data == null || string.IsNullOrEmpty(data.weaponName)) return "";
        return data.weaponName.ToLowerInvariant().Replace(" ", "").Replace("_", "").Replace("-", "");
    }

    Vector3 GetAttackCenter(WeaponData data)
    {
        string n = GetNormalizedName(data);

        // Glacial Nova is a burst around the player.
        if (n.Contains("glacialnova") || n.Contains("glacial") || n.Contains("nova"))
            return transform.position;

        // Vine Prison erupts under the nearest enemy.
        GameObject enemy = FindNearestEnemy(GetCastRange(data));
        if (enemy == null)
            return Vector3.positiveInfinity;

        return enemy.transform.position;
    }

    float GetCastRange(WeaponData data)
    {
        float range = data != null ? data.attackRange : 0f;
        PlayerShopStats shopStats = weaponInventory != null ? weaponInventory.GetComponent<PlayerShopStats>() : null;
        if (shopStats != null)
            range *= 1f + shopStats.castRangePercent;
        return range;
    }

    float GetAOERadius(WeaponData data)
    {
        float radius = data != null && data.explosionRadius > 0f ? data.explosionRadius : Mathf.Max(1.5f, data != null ? data.cleaveRadius : 1.5f);
        PlayerShopStats shopStats = weaponInventory != null ? weaponInventory.GetComponent<PlayerShopStats>() : null;
        if (shopStats != null)
            radius *= 1f + shopStats.aoeRadiusPercent;
        return radius;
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

    void CastArea(Vector3 center, EquippedWeapon equippedWeapon)
    {
        WeaponData data = equippedWeapon.weaponData;

        float radius = GetAOERadius(data);
        int damage = DamageCalculator.CalculateWeaponDamage(data, attributes, 0, weaponInventory);

        StatusWeaponRuntimeVFX.VfxTheme theme = GetTheme(data);
        StatusWeaponRuntimeVFX.SpawnAoEBurst(center, radius, theme, 0.48f);
        WeaponRuntimeVFX.SpawnAreaCast(center, radius, data);

        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
        HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();

            if (enemyHealth == null)
                enemyHealth = hit.GetComponentInParent<EnemyHealth>();

            if (enemyHealth == null) continue;
            if (damagedEnemies.Contains(enemyHealth)) continue;

            damagedEnemies.Add(enemyHealth);

            Vector2 knockbackDirection = enemyHealth.transform.position - center;
            enemyHealth.TakeDamage(damage, knockbackDirection, 1.5f, DamageCalculator.LastHitWasCritical);
            ShopCombatUtility.ApplyLifesteal(gameObject, data.attackType, damage);

            equippedWeapon.totalDamageDone += damage;

            if (damageTracker != null)
                damageTracker.AddDamage(equippedWeapon.DamageKey, damage);

            ApplyWeaponStatuses(enemyHealth, data, damage, equippedWeapon);
        }
    }

    void ApplyWeaponStatuses(EnemyHealth enemyHealth, WeaponData data, int hitDamage, EquippedWeapon equippedWeapon)
    {
        if (enemyHealth == null || data == null) return;

        EnemyStatusEffects statusEffects = enemyHealth.GetComponent<EnemyStatusEffects>();

        if (statusEffects == null)
            statusEffects = enemyHealth.gameObject.AddComponent<EnemyStatusEffects>();

        statusEffects.ApplyStatusesFromWeapon(data, hitDamage, weaponInventory, equippedWeapon, damageTracker);
    }

    StatusWeaponRuntimeVFX.VfxTheme GetTheme(WeaponData data)
    {
        string n = GetNormalizedName(data);

        if (data != null && data.cultType == CultType.AncientGrove)
            return StatusWeaponRuntimeVFX.VfxTheme.Vine;

        if (n.Contains("vine") || n.Contains("thorn"))
            return StatusWeaponRuntimeVFX.VfxTheme.Vine;

        return StatusWeaponRuntimeVFX.VfxTheme.Frost;
    }
}
