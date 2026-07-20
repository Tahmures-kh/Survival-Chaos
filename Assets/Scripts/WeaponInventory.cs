using UnityEngine;
using System.Collections.Generic;

public class WeaponInventory : MonoBehaviour
{
    public int maxActiveWeaponSlots = 6;
    public int maxBackpackSlots = 6;

    [Header("Weapon Database")]
    public WeaponDatabase weaponDatabase;

    [Header("Starting Weapons - Deprecated / Do Not Use")]
    [HideInInspector] public List<WeaponData> startingWeapons = new List<WeaponData>();

    [HideInInspector]
    public List<WeaponData> allWeapons = new List<WeaponData>();

    [Header("Runtime Weapons")]
    public List<EquippedWeapon> activeWeapons = new List<EquippedWeapon>();
    public List<EquippedWeapon> backpackWeapons = new List<EquippedWeapon>();

    [Header("Direct Card / Shop Modifiers")]
    public float damageModifier = 0f;
    public float attackSpeedModifier = 0f;
    public float cooldownReduction = 0f;
    public float aoeDamageModifier = 0f;

    void Awake()
    {
        // Prevent old serialized runtime inventory data from leaking into new runs.
        activeWeapons.Clear();
        backpackWeapons.Clear();
    }

    void Start()
    {
        EnsureWeaponDatabase();

        // Starting weapons are now controlled by HeroManager through HeroData.startingWeapon.
        // The old startingWeapons list is kept only so old scene data does not break.
        if (startingWeapons.Count > 0)
        {
            Debug.LogWarning("WeaponInventory.startingWeapons is deprecated. Run V20 cleanup and use HeroData.startingWeapon instead.");
        }

        RecalculateSynergies();
    }

    public bool AddWeapon(WeaponData weaponData)
    {
        if (weaponData == null) return false;

        if (CanAddActiveWeapon())
        {
            AddActiveWeapon(weaponData);
            return true;
        }

        if (CanAddBackpackWeapon())
        {
            AddBackpackWeapon(weaponData);
            return true;
        }

        Debug.Log("INVENTORY FULL - Open Arsenal Management.");
        return false;
    }

    public bool IsInventoryFull()
    {
        return activeWeapons.Count >= maxActiveWeaponSlots &&
               backpackWeapons.Count >= maxBackpackSlots;
    }

    public bool CanAddActiveWeapon()
    {
        return activeWeapons.Count < maxActiveWeaponSlots;
    }

    public bool CanAddBackpackWeapon()
    {
        return backpackWeapons.Count < maxBackpackSlots;
    }

    public void AddActiveWeapon(WeaponData weaponData)
    {
        if (weaponData == null) return;

        if (!CanAddActiveWeapon())
        {
            Debug.Log("Active weapon slots are full.");
            return;
        }

        EquippedWeapon newWeapon = new EquippedWeapon();
        newWeapon.weaponData = weaponData;
        newWeapon.attackDelayOffset = Random.Range(0f, 0.35f);

        activeWeapons.Add(newWeapon);
        Debug.Log("Active weapon added: " + weaponData.weaponName);
        RecalculateSynergies();
    }

    public void AddBackpackWeapon(WeaponData weaponData)
    {
        if (weaponData == null) return;

        if (!CanAddBackpackWeapon())
        {
            Debug.Log("Backpack is full.");
            return;
        }

        EquippedWeapon newWeapon = new EquippedWeapon();
        newWeapon.weaponData = weaponData;
        newWeapon.attackDelayOffset = Random.Range(0f, 0.35f);

        backpackWeapons.Add(newWeapon);
        Debug.Log("Backpack weapon added: " + weaponData.weaponName);
        RecalculateSynergies();
    }

    public void RemoveActiveWeapon(EquippedWeapon weapon)
    {
        if (weapon == null) return;
        activeWeapons.Remove(weapon);
        RecalculateSynergies();
    }

    public void RemoveBackpackWeapon(EquippedWeapon weapon)
    {
        if (weapon == null) return;
        backpackWeapons.Remove(weapon);
        RecalculateSynergies();
    }

    public bool TryMergeWeapon(EquippedWeapon selectedWeapon, bool selectedFromActive)
    {
        if (selectedWeapon == null || selectedWeapon.weaponData == null)
        {
            Debug.Log("No selected weapon to merge.");
            return false;
        }

        if (selectedWeapon.isLocked)
        {
            Debug.Log("Selected weapon is locked.");
            return false;
        }

        WeaponTier currentTier = selectedWeapon.weaponData.weaponTier;

        if (!CanUpgradeTier(currentTier))
        {
            Debug.Log("This weapon is already max tier.");
            return false;
        }

        EquippedWeapon mergePartner = FindMergePartner(selectedWeapon, currentTier);

        if (mergePartner == null)
        {
            Debug.Log("No matching unlocked weapon with same tier found.");
            return false;
        }

        if (mergePartner.isLocked)
        {
            Debug.Log("Merge partner is locked.");
            return false;
        }

        WeaponTier nextTier = GetNextTier(currentTier);
        WeaponData resultWeapon = GetRandomWeaponByTier(nextTier);

        if (resultWeapon == null)
        {
            Debug.Log("No weapon found in WeaponDatabase for tier: " + nextTier);
            return false;
        }

        RemoveWeaponFromAnyList(selectedWeapon);
        RemoveWeaponFromAnyList(mergePartner);

        if (selectedFromActive && CanAddActiveWeapon())
            AddActiveWeapon(resultWeapon);
        else if (CanAddBackpackWeapon())
            AddBackpackWeapon(resultWeapon);
        else if (CanAddActiveWeapon())
            AddActiveWeapon(resultWeapon);
        else
        {
            Debug.Log("No space for merged weapon. This should not happen after removing 2 weapons.");
            return false;
        }

        Debug.Log("Merged " + currentTier + " + " + currentTier + " => " + resultWeapon.weaponName + " (" + nextTier + ")");
        RecalculateSynergies();
        return true;
    }

    // Chaos Shard sink. Merging needs a duplicate weapon of the same tier,
    // which got rarer as more weapon variety was added - and once both the
    // 6 active slots and 6 backpack slots are full, shards from level-ups,
    // wave clears and elites had nowhere to go at all. This upgrades a
    // selected weapon in place (no duplicate, no free slot required) using
    // shards directly, so shards always have somewhere useful to go.
    [Header("Shard Upgrade Costs (by current tier)")]
    public int shardUpgradeCostCommon = 40;
    public int shardUpgradeCostUncommon = 90;
    public int shardUpgradeCostRare = 180;
    public int shardUpgradeCostEpic = 350;

    public int GetShardUpgradeCost(WeaponTier currentTier)
    {
        switch (currentTier)
        {
            case WeaponTier.Common: return shardUpgradeCostCommon;
            case WeaponTier.Uncommon: return shardUpgradeCostUncommon;
            case WeaponTier.Rare: return shardUpgradeCostRare;
            case WeaponTier.Epic: return shardUpgradeCostEpic;
            default: return -1; // Legendary: no further upgrade
        }
    }

    public bool TryShardUpgradeWeapon(EquippedWeapon selectedWeapon)
    {
        if (selectedWeapon == null || selectedWeapon.weaponData == null)
        {
            Debug.Log("No selected weapon to upgrade.");
            return false;
        }

        if (selectedWeapon.isLocked)
        {
            Debug.Log("Selected weapon is locked.");
            return false;
        }

        WeaponTier currentTier = selectedWeapon.weaponData.weaponTier;

        if (!CanUpgradeTier(currentTier))
        {
            Debug.Log("This weapon is already max tier.");
            return false;
        }

        int cost = GetShardUpgradeCost(currentTier);

        if (RunManager.Instance == null || !RunManager.Instance.SpendChaosShards(cost))
        {
            Debug.Log("Not enough Chaos Shards to upgrade. Need: " + cost);
            return false;
        }

        WeaponTier nextTier = GetNextTier(currentTier);
        WeaponData resultWeapon = GetRandomWeaponByTier(nextTier);

        if (resultWeapon == null)
        {
            RunManager.Instance.AddChaosShards(cost);
            Debug.Log("No weapon found in WeaponDatabase for tier: " + nextTier);
            return false;
        }

        selectedWeapon.weaponData = resultWeapon;
        selectedWeapon.lastAttackTime = 0f;

        Debug.Log("Shard-upgraded to " + resultWeapon.weaponName + " (" + nextTier + ") for " + cost + " shards.");
        RecalculateSynergies();
        return true;
    }

    EquippedWeapon FindMergePartner(EquippedWeapon selectedWeapon, WeaponTier tier)
    {
        foreach (EquippedWeapon weapon in activeWeapons)
        {
            if (weapon == selectedWeapon) continue;
            if (weapon == null || weapon.weaponData == null) continue;
            if (weapon.isLocked) continue;

            if (weapon.weaponData.weaponTier == tier)
                return weapon;
        }

        foreach (EquippedWeapon weapon in backpackWeapons)
        {
            if (weapon == selectedWeapon) continue;
            if (weapon == null || weapon.weaponData == null) continue;
            if (weapon.isLocked) continue;

            if (weapon.weaponData.weaponTier == tier)
                return weapon;
        }

        return null;
    }

    void RemoveWeaponFromAnyList(EquippedWeapon weapon)
    {
        if (weapon == null) return;

        if (activeWeapons.Contains(weapon))
            activeWeapons.Remove(weapon);

        if (backpackWeapons.Contains(weapon))
            backpackWeapons.Remove(weapon);
    }

    public WeaponData GetRandomWeaponByTier(WeaponTier tier)
    {
        EnsureWeaponDatabase();

        if (weaponDatabase != null)
        {
            WeaponData databaseWeapon = weaponDatabase.GetRandomWeaponByTier(tier);
            if (databaseWeapon != null)
                return databaseWeapon;
        }

        // Legacy fallback. This keeps old scenes working until every system uses WeaponDatabase.
        List<WeaponData> matches = new List<WeaponData>();

        foreach (WeaponData weaponData in allWeapons)
        {
            if (weaponData == null) continue;

            if (weaponData.weaponTier == tier)
                matches.Add(weaponData);
        }

        if (matches.Count == 0)
            return null;

        int randomIndex = Random.Range(0, matches.Count);
        return matches[randomIndex];
    }

    void EnsureWeaponDatabase()
    {
        if (weaponDatabase != null) return;

        // Runtime fallback if the database asset is placed in Assets/Resources/WeaponDatabase.asset.
        weaponDatabase = Resources.Load<WeaponDatabase>("WeaponDatabase");
    }

    bool CanUpgradeTier(WeaponTier tier)
    {
        return tier != WeaponTier.Legendary;
    }

    WeaponTier GetNextTier(WeaponTier tier)
    {
        switch (tier)
        {
            case WeaponTier.Common:
                return WeaponTier.Uncommon;

            case WeaponTier.Uncommon:
                return WeaponTier.Rare;

            case WeaponTier.Rare:
                return WeaponTier.Epic;

            case WeaponTier.Epic:
                return WeaponTier.Legendary;

            default:
                return WeaponTier.Legendary;
        }
    }

    public void RecalculateSynergies()
    {
        if (SynergyManager.Instance != null)
            SynergyManager.Instance.RecalculateSynergies(activeWeapons);
    }

    public List<EquippedWeapon> GetActiveWeapons(WeaponData weaponData)
    {
        List<EquippedWeapon> matches = new List<EquippedWeapon>();

        foreach (EquippedWeapon weapon in activeWeapons)
        {
            if (weapon != null && weapon.weaponData == weaponData)
                matches.Add(weapon);
        }

        return matches;
    }

    public List<EquippedWeapon> GetEquippedWeapons(WeaponData weaponData)
    {
        return GetActiveWeapons(weaponData);
    }

    public List<EquippedWeapon> GetAllEquippedWeapons()
    {
        return activeWeapons;
    }

    public bool HasActiveWeapon(WeaponData weaponData)
    {
        return GetActiveWeapons(weaponData).Count > 0;
    }

    public void AddDamageModifier(float amount)
    {
        damageModifier += amount;
        Debug.Log("DAMAGE MODIFIER APPLIED | Added: +" + amount + " | Total Damage Modifier: " + damageModifier);
    }

    public void AddAttackSpeedModifier(float amount)
    {
        attackSpeedModifier += amount;

        // Was unclamped (unlike cooldownReduction below), so stacking a few
        // Battle Rhythm cards plus shop attack speed could spiral. Capped at
        // +250% here; EquippedWeapon also applies a combined 4x hard cap.
        attackSpeedModifier = Mathf.Clamp(attackSpeedModifier, 0f, 2.5f);

        Debug.Log("ATTACK SPEED MODIFIER APPLIED | Added: +" + amount + " | Total Attack Speed Modifier: " + attackSpeedModifier);
    }

    public void AddCooldownReduction(float amount)
    {
        cooldownReduction += amount;
        cooldownReduction = Mathf.Clamp(cooldownReduction, 0f, 0.75f);
        Debug.Log("COOLDOWN REDUCTION APPLIED | Added: +" + amount + " | Total Cooldown Reduction: " + cooldownReduction);
    }

    public void AddAOEDamageModifier(float amount)
    {
        aoeDamageModifier += amount;
        Debug.Log("AOE DAMAGE MODIFIER APPLIED | Added: +" + amount + " | Total AOE Modifier: " + aoeDamageModifier);
    }
}
