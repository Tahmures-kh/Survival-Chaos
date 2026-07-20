using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponUpgrade", menuName = "Game/Weapon Upgrade")]
public class WeaponUpgradeData : ScriptableObject
{
    public string upgradeName;
    public string description;

    public WeaponData targetWeapon;
    public WeaponUpgradeType upgradeType;

    public int damageAmount = 0;
    public float cooldownAmount = 0f;
}