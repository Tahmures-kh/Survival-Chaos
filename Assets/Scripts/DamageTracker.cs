using UnityEngine;
using System.Collections.Generic;

public class DamageTracker : MonoBehaviour
{
    public Dictionary<string, int> weaponDamage = new Dictionary<string, int>();

    public void AddDamage(string weaponName, int damage)
    {
        if (!weaponDamage.ContainsKey(weaponName))
        {
            weaponDamage[weaponName] = 0;
        }

        weaponDamage[weaponName] += damage;
    }

    public int GetDamage(string weaponName)
    {
        if (weaponDamage.ContainsKey(weaponName))
        {
            return weaponDamage[weaponName];
        }

        return 0;
    }
}