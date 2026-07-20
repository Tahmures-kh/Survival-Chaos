using UnityEngine;

[CreateAssetMenu(fileName = "NewUpgradeData", menuName = "Game/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    [Header("Identity")]
    public string upgradeName;

    [TextArea(2, 4)]
    public string description;

    [Header("Upgrade Info")]
    public UpgradeType upgradeType;
    public UpgradeStatType statType;
    public WeaponRarity rarity;

    [Header("Value")]
    public float value;

    public float GetFinalValue()
    {
        switch (rarity)
        {
            case WeaponRarity.Common:
                return value;

            case WeaponRarity.Rare:
                return value * 2f;

            case WeaponRarity.Epic:
                return value * 3.5f;

            default:
                return value;
        }
    }


}