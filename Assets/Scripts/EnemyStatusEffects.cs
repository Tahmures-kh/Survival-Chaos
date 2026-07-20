using UnityEngine;
using System.Collections;

public class EnemyStatusEffects : MonoBehaviour
{
    private EnemyHealth enemyHealth;
    private EnemyFollow enemyFollow;
    private EnemyStatusVisuals statusVisuals;

    private Coroutine bleedCoroutine;
    private Coroutine burnCoroutine;
    private Coroutine shockCoroutine;
    private Coroutine slowCoroutine;
    private Coroutine freezeCoroutine;
    private Coroutine rootCoroutine;

    private float shockVulnerabilityPercent = 20f;

    public bool IsBleeding => bleedCoroutine != null;
    public bool IsBurning => burnCoroutine != null;
    public bool IsShocked => shockCoroutine != null;
    public bool IsSlowed => slowCoroutine != null;
    public bool IsFrozen => freezeCoroutine != null;
    public bool IsRooted => rootCoroutine != null;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyFollow = GetComponent<EnemyFollow>();
        statusVisuals = GetComponent<EnemyStatusVisuals>();

        if (statusVisuals == null)
            statusVisuals = gameObject.AddComponent<EnemyStatusVisuals>();
    }

    public float GetIncomingDamageMultiplier()
    {
        float multiplier = 1f;

        if (IsShocked)
            multiplier += shockVulnerabilityPercent / 100f;

        SynergyStats synergyStats = GetSynergyStats();
        if (synergyStats != null && (IsBleeding || IsBurning))
            multiplier += synergyStats.dotVulnerabilityPercent / 100f;

        return Mathf.Max(0.1f, multiplier);
    }

    // =========================
    // CENTRAL WEAPON STATUS HOOK
    // =========================

    public void ApplyStatusesFromWeapon(
        WeaponData weaponData,
        int hitDamage,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker
    )
    {
        if (weaponData == null) return;

        SynergyStats synergyStats = GetSynergyStats();

        TryApplyBleed(weaponData, hitDamage, weaponInventory, equippedWeapon, damageTracker, synergyStats);
        TryApplyBurn(weaponData, hitDamage, weaponInventory, equippedWeapon, damageTracker, synergyStats);
        TryApplyShock(weaponData, synergyStats);
        TryApplySlowOrFreeze(weaponData, synergyStats);
        TryApplyRoot(weaponData, synergyStats);
    }

    void TryApplyBleed(
        WeaponData weaponData,
        int hitDamage,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker,
        SynergyStats synergyStats
    )
    {
        bool shouldApply = weaponData.appliesBleed || weaponData.cultType == CultType.CrimsonRite;
        if (!shouldApply) return;

        float chance = weaponData.bleedChance > 0f ? weaponData.bleedChance : 1f;
        if (Random.value > chance) return;

        int damagePerTick = weaponData.bleedDamagePerTick > 0
            ? weaponData.bleedDamagePerTick
            : Mathf.Max(1, Mathf.RoundToInt(hitDamage * 0.15f));

        float duration = weaponData.bleedDuration > 0f ? weaponData.bleedDuration : 3f;
        float tickInterval = weaponData.bleedTickInterval > 0f ? weaponData.bleedTickInterval : 1f;

        if (synergyStats != null)
        {
            damagePerTick = Mathf.Max(1, Mathf.RoundToInt(damagePerTick * (1f + (synergyStats.bleedDamagePercent + synergyStats.dotDamagePercent) / 100f)));
            duration *= 1f + (synergyStats.bleedDurationPercent + synergyStats.dotDurationPercent) / 100f;
        }

        ApplyBleed(damagePerTick, duration, tickInterval, weaponInventory, equippedWeapon, damageTracker);
    }

    void TryApplyBurn(
        WeaponData weaponData,
        int hitDamage,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker,
        SynergyStats synergyStats
    )
    {
        bool shouldApply = weaponData.appliesBurn || weaponData.cultType == CultType.FlameCourt;
        if (!shouldApply) return;

        float chance = weaponData.burnChance > 0f ? weaponData.burnChance : 1f;
        if (Random.value > chance) return;

        int damagePerTick = weaponData.burnDamage > 0
            ? weaponData.burnDamage
            : Mathf.Max(1, Mathf.RoundToInt(hitDamage * 0.12f));

        float duration = weaponData.burnDuration > 0f ? weaponData.burnDuration : 3f;
        float tickInterval = weaponData.burnTickInterval > 0f ? weaponData.burnTickInterval : 1f;

        if (synergyStats != null)
        {
            damagePerTick = Mathf.Max(1, Mathf.RoundToInt(damagePerTick * (1f + (synergyStats.burnDamagePercent + synergyStats.dotDamagePercent) / 100f)));
            duration *= 1f + (synergyStats.burnDurationPercent + synergyStats.dotDurationPercent) / 100f;
        }

        ApplyBurn(damagePerTick, duration, tickInterval, weaponInventory, equippedWeapon, damageTracker);
    }

    void TryApplyShock(WeaponData weaponData, SynergyStats synergyStats)
    {
        bool shouldApply = weaponData.appliesShock || weaponData.cultType == CultType.ThunderTribe;
        if (!shouldApply) return;

        float chance = weaponData.shockChance > 0f ? weaponData.shockChance : 1f;
        if (Random.value > chance) return;

        float duration = weaponData.shockDuration > 0f ? weaponData.shockDuration : 1.25f;

        shockVulnerabilityPercent = 20f;
        if (synergyStats != null)
            shockVulnerabilityPercent += synergyStats.lightningDamagePercent * 0.5f;

        ApplyShock(duration);
    }

    void TryApplySlowOrFreeze(WeaponData weaponData, SynergyStats synergyStats)
    {
        bool shouldApply = weaponData.appliesSlow || weaponData.appliesFreeze || weaponData.cultType == CultType.CircleOfSkadi;
        if (!shouldApply) return;

        float chance = Mathf.Max(weaponData.slowChance, weaponData.freezeChance);
        if (chance <= 0f) chance = 1f;
        if (Random.value > chance) return;

        bool freezeUnlocked = synergyStats != null && synergyStats.freezeUnlocked;

        if (weaponData.appliesFreeze || freezeUnlocked)
        {
            float freezeDuration = weaponData.freezeDuration > 0f ? weaponData.freezeDuration : 0.65f;
            ApplyFreeze(freezeDuration);
            return;
        }

        float slowPercent = weaponData.slowPercent > 0f ? weaponData.slowPercent : 0.35f;
        float slowDuration = weaponData.slowDuration > 0f ? weaponData.slowDuration : 1.75f;

        if (synergyStats != null)
        {
            slowPercent *= 1f + synergyStats.slowStrengthPercent / 100f;
            slowDuration *= 1f + synergyStats.slowDurationPercent / 100f;
        }

        ApplySlow(slowPercent, slowDuration);
    }

    void TryApplyRoot(WeaponData weaponData, SynergyStats synergyStats)
    {
        bool shouldApply = weaponData.appliesRoot || weaponData.cultType == CultType.AncientGrove;
        if (!shouldApply) return;

        float chance = weaponData.rootChance > 0f ? weaponData.rootChance : 0.35f;
        if (Random.value > chance) return;

        float duration = weaponData.rootDuration > 0f ? weaponData.rootDuration : 0.8f;

        if (synergyStats != null)
            duration *= 1f + synergyStats.rootDurationPercent / 100f;

        ApplyRoot(duration);
    }

    // =========================
    // BLEED / BURN DOT
    // =========================

    public void ApplyBleed(
        int damagePerTick,
        float duration,
        float tickInterval,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker
    )
    {
        if (bleedCoroutine != null)
            StopCoroutine(bleedCoroutine);

        bleedCoroutine = StartCoroutine(
            DotRoutine(
                EnemyStatusVisuals.StatusType.Bleed,
                damagePerTick,
                duration,
                tickInterval,
                weaponInventory,
                equippedWeapon,
                damageTracker,
                () => bleedCoroutine = null
            )
        );
    }

    public void ApplyBurn(
        int damagePerTick,
        float duration,
        float tickInterval,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker
    )
    {
        if (burnCoroutine != null)
            StopCoroutine(burnCoroutine);

        burnCoroutine = StartCoroutine(
            DotRoutine(
                EnemyStatusVisuals.StatusType.Burn,
                damagePerTick,
                duration,
                tickInterval,
                weaponInventory,
                equippedWeapon,
                damageTracker,
                () => burnCoroutine = null
            )
        );
    }

    IEnumerator DotRoutine(
        EnemyStatusVisuals.StatusType visualType,
        int damagePerTick,
        float duration,
        float tickInterval,
        WeaponInventory weaponInventory,
        EquippedWeapon equippedWeapon,
        DamageTracker damageTracker,
        System.Action onComplete
    )
    {
        duration = Mathf.Max(0.1f, duration);
        tickInterval = Mathf.Max(0.1f, tickInterval);
        damagePerTick = Mathf.Max(1, damagePerTick);

        ShowVisual(visualType, duration);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float waitTime = Mathf.Min(tickInterval, duration - elapsed);
            yield return new WaitForSeconds(waitTime);
            elapsed += waitTime;

            if (enemyHealth == null)
                break;

            enemyHealth.TakeDamage(damagePerTick, Vector2.zero, 0f);

            if (equippedWeapon != null)
                equippedWeapon.totalDamageDone += damagePerTick;

            if (damageTracker != null && equippedWeapon != null)
                damageTracker.AddDamage(equippedWeapon.DamageKey, damagePerTick);
        }

        HideVisual(visualType);
        onComplete?.Invoke();
    }

    // =========================
    // SHOCK / SLOW / FREEZE / ROOT
    // =========================

    public void ApplyShock(float duration)
    {
        if (shockCoroutine != null)
            StopCoroutine(shockCoroutine);

        shockCoroutine = StartCoroutine(SimpleVisualRoutine(EnemyStatusVisuals.StatusType.Shock, duration, () => shockCoroutine = null));
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        if (slowCoroutine != null)
            StopCoroutine(slowCoroutine);

        slowCoroutine = StartCoroutine(SlowRoutine(slowPercent, duration));
    }

    public void ApplyFreeze(float duration)
    {
        if (freezeCoroutine != null)
            StopCoroutine(freezeCoroutine);

        freezeCoroutine = StartCoroutine(FreezeRoutine(duration));
    }

    public void ApplyRoot(float duration)
    {
        if (rootCoroutine != null)
            StopCoroutine(rootCoroutine);

        rootCoroutine = StartCoroutine(RootRoutine(duration));
    }

    IEnumerator SlowRoutine(float slowPercent, float duration)
    {
        ShowVisual(EnemyStatusVisuals.StatusType.Freeze, duration);

        slowPercent = Mathf.Clamp01(slowPercent);

        if (enemyFollow != null)
            enemyFollow.SetStatusSpeedMultiplier(1f - slowPercent);

        yield return new WaitForSeconds(duration);

        if (enemyFollow != null && !IsFrozen)
            enemyFollow.ClearStatusSpeedMultiplier();

        HideVisual(EnemyStatusVisuals.StatusType.Freeze);
        slowCoroutine = null;
    }

    IEnumerator FreezeRoutine(float duration)
    {
        ShowVisual(EnemyStatusVisuals.StatusType.Freeze, duration);

        if (enemyFollow != null)
            enemyFollow.Immobilize(duration);

        yield return new WaitForSeconds(duration);

        HideVisual(EnemyStatusVisuals.StatusType.Freeze);
        freezeCoroutine = null;
    }

    IEnumerator RootRoutine(float duration)
    {
        ShowVisual(EnemyStatusVisuals.StatusType.Root, duration);

        if (enemyFollow != null)
            enemyFollow.Immobilize(duration);

        yield return new WaitForSeconds(duration);

        HideVisual(EnemyStatusVisuals.StatusType.Root);
        rootCoroutine = null;
    }

    IEnumerator SimpleVisualRoutine(EnemyStatusVisuals.StatusType visualType, float duration, System.Action onComplete)
    {
        ShowVisual(visualType, duration);
        yield return new WaitForSeconds(Mathf.Max(0.1f, duration));
        HideVisual(visualType);
        onComplete?.Invoke();
    }

    void ShowVisual(EnemyStatusVisuals.StatusType type, float duration)
    {
        if (statusVisuals == null)
            statusVisuals = GetComponent<EnemyStatusVisuals>();

        if (statusVisuals == null)
            statusVisuals = gameObject.AddComponent<EnemyStatusVisuals>();

        statusVisuals.ShowStatus(type, duration);
        EnemySynergyVisualFeedback.AttachStatusEffect(gameObject, type, duration);
        SpawnReadableStatusFeedback(type, duration);
    }

    void SpawnReadableStatusFeedback(EnemyStatusVisuals.StatusType type, float duration)
    {
        EnemySynergyVisualFeedback.VisualTheme theme = EnemySynergyVisualFeedback.VisualTheme.White;
        string label = "";

        switch (type)
        {
            case EnemyStatusVisuals.StatusType.Burn:
                theme = EnemySynergyVisualFeedback.VisualTheme.Fire;
                label = "BURN";
                StatusWeaponRuntimeVFX.SpawnHitBurst(transform.position, StatusWeaponRuntimeVFX.VfxTheme.Fire, 0.22f);
                break;

            case EnemyStatusVisuals.StatusType.Bleed:
                theme = EnemySynergyVisualFeedback.VisualTheme.Blood;
                label = "BLEED";
                break;

            case EnemyStatusVisuals.StatusType.Shock:
                theme = EnemySynergyVisualFeedback.VisualTheme.Lightning;
                label = "SHOCK";
                StatusWeaponRuntimeVFX.SpawnHitBurst(transform.position, StatusWeaponRuntimeVFX.VfxTheme.Lightning, 0.20f);
                break;

            case EnemyStatusVisuals.StatusType.Freeze:
                theme = EnemySynergyVisualFeedback.VisualTheme.Frost;
                label = IsFrozen ? "FREEZE" : "SLOW";
                StatusWeaponRuntimeVFX.SpawnHitBurst(transform.position, StatusWeaponRuntimeVFX.VfxTheme.Frost, 0.22f);
                break;

            case EnemyStatusVisuals.StatusType.Root:
                theme = EnemySynergyVisualFeedback.VisualTheme.Nature;
                label = "ROOT";
                EnemySynergyVisualFeedback.SpawnRootVines(transform.position, 0.45f);
                break;
        }

        EnemySynergyVisualFeedback.PulseEnemy(gameObject, theme, 0.22f, 0.9f);

        if (duration >= 0.45f)
            EnemySynergyVisualFeedback.SpawnFloatingLabel(transform.position, label, theme, 0.22f, 0.45f);
    }

    void HideVisual(EnemyStatusVisuals.StatusType type)
    {
        if (statusVisuals != null)
            statusVisuals.HideStatus(type);

        EnemySynergyVisualFeedback.DetachStatusEffect(gameObject, type);
    }

    SynergyStats GetSynergyStats()
    {
        if (SynergyManager.Instance == null)
            return null;

        return SynergyManager.Instance.GetStats();
    }
}
