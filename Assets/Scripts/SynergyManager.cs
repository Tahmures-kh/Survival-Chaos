using System.Collections.Generic;
using UnityEngine;

public class SynergyManager : MonoBehaviour
{
    public static SynergyManager Instance;

    public SynergyStats stats = new SynergyStats();

    private Dictionary<CultType, int> cultPoints = new Dictionary<CultType, int>();
    private Dictionary<OrderType, int> orderPoints = new Dictionary<OrderType, int>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RecalculateSynergies(List<EquippedWeapon> weapons)
    {
        stats.Reset();
        cultPoints.Clear();
        orderPoints.Clear();

        if (weapons != null)
        {
            foreach (EquippedWeapon weapon in weapons)
            {
                if (weapon == null || weapon.weaponData == null)
                    continue;

                AddCultPoint(weapon.weaponData.cultType);
                AddOrderPoint(weapon.weaponData.orderType);
            }
        }

        ApplyOrderBonuses();
        ApplyCultBonuses();
        SyncPlayerAfterRecalculate();
    }

    void SyncPlayerAfterRecalculate()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        PlayerAttributes attributes = player.GetComponent<PlayerAttributes>();
        if (attributes != null)
            attributes.RecalculateStats();

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null && attributes != null)
            health.SyncWithAttributes(attributes);
    }

    void AddCultPoint(CultType cult)
    {
        if (cult == CultType.None) return;
        if (!cultPoints.ContainsKey(cult)) cultPoints[cult] = 0;
        cultPoints[cult]++;
    }

    void AddOrderPoint(OrderType order)
    {
        if (order == OrderType.None) return;
        if (!orderPoints.ContainsKey(order)) orderPoints[order] = 0;
        orderPoints[order]++;
    }

    public int GetCultPoints(CultType cult)
    {
        return cultPoints.ContainsKey(cult) ? cultPoints[cult] : 0;
    }

    public int GetOrderPoints(OrderType order)
    {
        return orderPoints.ContainsKey(order) ? orderPoints[order] : 0;
    }

    public SynergyStats GetStats()
    {
        return stats;
    }

    void ApplyOrderBonuses()
    {
        ApplyUndyingLegion();
        ApplyHawkeye();
        ApplyNinthSeal();
        ApplyAncientFiends();
        ApplyForbiddenCurse();
        ApplyShadowVeil();
    }

    void ApplyCultBonuses()
    {
        ApplyFlameCourt();
        ApplyCircleOfSkadi();
        ApplyThunderTribe();
        ApplyAncientGrove();
        ApplyCrimsonRite();
        ApplyVeilOfEclipse();
    }

    void ApplyUndyingLegion()
    {
        int p = GetOrderPoints(OrderType.UndyingLegion);
        if (p >= 1) stats.maxHealthPercent += 10f;
        if (p >= 2) { stats.armorPercent += 12f; stats.magicResistPercent += 12f; }
        if (p >= 4) { stats.universalLifestealPercent += 4f; stats.meleeDamagePercent += 8f; }
        if (p >= 6) { stats.maxHealthPercent += 15f; stats.armorPercent += 15f; stats.magicResistPercent += 15f; stats.undyingUnlocked = true; }
    }

    void ApplyHawkeye()
    {
        int p = GetOrderPoints(OrderType.Hawkeye);
        if (p >= 1) stats.projectileSpeedPercent += 12f;
        if (p >= 2) stats.projectileDamagePercent += 12f;
        if (p >= 4) stats.projectilePierceBonus += 1;
        if (p >= 6) { stats.projectileSpeedPercent += 15f; stats.projectileDamagePercent += 18f; stats.deadeyeUnlocked = true; }
    }

    void ApplyNinthSeal()
    {
        int p = GetOrderPoints(OrderType.NinthSeal);
        if (p >= 1) stats.spellDamagePercent += 12f;
        if (p >= 2) stats.spellCooldownReductionPercent += 10f;
        if (p >= 4) stats.doubleCastChance += 12f;
        if (p >= 6) { stats.spellDamagePercent += 18f; stats.spellCooldownReductionPercent += 10f; stats.arcaneEchoUnlocked = true; }
    }

    void ApplyAncientFiends()
    {
        int p = GetOrderPoints(OrderType.AncientFiends);
        if (p >= 1) stats.summonDamagePercent += 15f;
        if (p >= 2) stats.summonAttackSpeedPercent += 15f;
        if (p >= 4) stats.summonBonusAbilitiesUnlocked = true;
        if (p >= 6) { stats.additionalSummons += 1; stats.summonDamagePercent += 20f; }
    }

    void ApplyForbiddenCurse()
    {
        int p = GetOrderPoints(OrderType.ForbiddenCurse);
        if (p >= 1) stats.dotDamagePercent += 12f;
        if (p >= 2) stats.dotDurationPercent += 20f;
        if (p >= 4) stats.dotSpreadUnlocked = true;
        if (p >= 6) stats.dotVulnerabilityPercent += 20f;
    }

    void ApplyShadowVeil()
    {
        int p = GetOrderPoints(OrderType.ShadowVeil);
        if (p >= 1) stats.critChancePercent += 5f;
        if (p >= 2) stats.critDamagePercent += 20f;
        if (p >= 4) { stats.shadowMarkUnlocked = true; stats.critChancePercent += 5f; }
        if (p >= 6) { stats.executionUnlocked = true; stats.executionThresholdPercent = Mathf.Max(stats.executionThresholdPercent, 10f); }
    }

    void ApplyFlameCourt()
    {
        int p = GetCultPoints(CultType.FlameCourt);
        if (p >= 1) stats.burnDamagePercent += 15f;
        if (p >= 2) stats.burnDurationPercent += 25f;
        if (p >= 4) stats.igniteExplosionUnlocked = true;
        if (p >= 6) { stats.worldfireUnlocked = true; stats.burnDamagePercent += 20f; }
    }

    void ApplyCircleOfSkadi()
    {
        int p = GetCultPoints(CultType.CircleOfSkadi);
        if (p >= 1) stats.slowStrengthPercent += 15f;
        if (p >= 2) stats.slowDurationPercent += 25f;
        if (p >= 4) stats.freezeUnlocked = true;
        if (p >= 6) stats.shatterUnlocked = true;
    }

    void ApplyThunderTribe()
    {
        int p = GetCultPoints(CultType.ThunderTribe);
        if (p >= 1) stats.lightningDamagePercent += 15f;
        if (p >= 2) stats.chainRangePercent += 25f;
        if (p >= 4) stats.chainBonus += 1;
        if (p >= 6) { stats.thunderstormUnlocked = true; stats.lightningDamagePercent += 20f; }
    }

    void ApplyAncientGrove()
    {
        int p = GetCultPoints(CultType.AncientGrove);
        if (p >= 1) stats.rootDurationPercent += 20f;
        if (p >= 2) stats.natureDamagePercent += 12f;
        if (p >= 4) stats.ancientGroveRootUnlocked = true;
        if (p >= 6) { stats.groveBloomUnlocked = true; stats.additionalSummons += 1; }
    }

    void ApplyCrimsonRite()
    {
        int p = GetCultPoints(CultType.CrimsonRite);
        if (p >= 1) stats.bleedDamagePercent += 15f;
        if (p >= 2) stats.bleedDurationPercent += 25f;
        if (p >= 4) stats.bloodHealUnlocked = true;
        if (p >= 6) { stats.bloodFeastUnlocked = true; stats.executionThresholdPercent = Mathf.Max(stats.executionThresholdPercent, 8f); }
    }

    void ApplyVeilOfEclipse()
    {
        int p = GetCultPoints(CultType.VeilOfEclipse);
        if (p >= 1) stats.critChancePercent += 5f;
        if (p >= 2) stats.critDamagePercent += 20f;
        if (p >= 4) stats.shadowMarkUnlocked = true;
        if (p >= 6) { stats.executionUnlocked = true; stats.executionThresholdPercent = Mathf.Max(stats.executionThresholdPercent, 12f); }
    }
}
