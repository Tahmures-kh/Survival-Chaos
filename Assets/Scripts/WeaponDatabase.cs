using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "WeaponDatabase", menuName = "Game/Weapon Database")]
public class WeaponDatabase : ScriptableObject
{
    [Header("All Weapons")]
    public List<WeaponData> allWeapons = new List<WeaponData>();

    [Header("By Tier - Auto Filled")]
    public List<WeaponData> commonWeapons = new List<WeaponData>();
    public List<WeaponData> uncommonWeapons = new List<WeaponData>();
    public List<WeaponData> rareWeapons = new List<WeaponData>();
    public List<WeaponData> epicWeapons = new List<WeaponData>();
    public List<WeaponData> legendaryWeapons = new List<WeaponData>();

    public void RebuildTierLists()
    {
        commonWeapons.Clear();
        uncommonWeapons.Clear();
        rareWeapons.Clear();
        epicWeapons.Clear();
        legendaryWeapons.Clear();

        for (int i = allWeapons.Count - 1; i >= 0; i--)
        {
            if (allWeapons[i] == null)
                allWeapons.RemoveAt(i);
        }

        for (int i = 0; i < allWeapons.Count; i++)
        {
            WeaponData weapon = allWeapons[i];
            if (weapon == null) continue;

            switch (weapon.weaponTier)
            {
                case WeaponTier.Common:
                    AddUnique(commonWeapons, weapon);
                    break;
                case WeaponTier.Uncommon:
                    AddUnique(uncommonWeapons, weapon);
                    break;
                case WeaponTier.Rare:
                    AddUnique(rareWeapons, weapon);
                    break;
                case WeaponTier.Epic:
                    AddUnique(epicWeapons, weapon);
                    break;
                case WeaponTier.Legendary:
                    AddUnique(legendaryWeapons, weapon);
                    break;
            }
        }
    }

    public WeaponData GetRandomWeaponByTier(WeaponTier tier)
    {
        List<WeaponData> pool = GetWeaponsByTier(tier);

        if (pool == null || pool.Count == 0)
            return null;

        return pool[Random.Range(0, pool.Count)];
    }

    public List<WeaponData> GetWeaponsByTier(WeaponTier tier)
    {
        RebuildTierLists();

        switch (tier)
        {
            case WeaponTier.Common:
                return commonWeapons;
            case WeaponTier.Uncommon:
                return uncommonWeapons;
            case WeaponTier.Rare:
                return rareWeapons;
            case WeaponTier.Epic:
                return epicWeapons;
            case WeaponTier.Legendary:
                return legendaryWeapons;
            default:
                return commonWeapons;
        }
    }

    public List<WeaponData> GetAllWeapons()
    {
        RebuildTierLists();
        return allWeapons;
    }

    public bool ContainsWeapon(WeaponData weapon)
    {
        if (weapon == null) return false;
        return allWeapons.Contains(weapon);
    }

    public void AddWeapon(WeaponData weapon)
    {
        if (weapon == null) return;
        AddUnique(allWeapons, weapon);
        RebuildTierLists();
    }

    static void AddUnique(List<WeaponData> list, WeaponData weapon)
    {
        if (list == null || weapon == null) return;
        if (!list.Contains(weapon))
            list.Add(weapon);
    }
}
