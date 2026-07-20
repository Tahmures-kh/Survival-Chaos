using UnityEngine;

[CreateAssetMenu(fileName = "NewHeroData", menuName = "Game/Hero Data")]
public class HeroData : ScriptableObject
{
    [Header("Identity")]
    public string heroName;

    [Header("Cult Theme")]
    public CultThemeData cultTheme;

    [TextArea(2, 4)]
    public string description;

    [Header("Attribute Class")]
    // Which primary attribute this hero levels: Strength / Agility / Intelligence.
    // Applied to PlayerAttributes.heroType when the run starts.
    public PlayerAttributes.HeroType attributeType = PlayerAttributes.HeroType.StrengthHero;

    [Header("Starting Weapon")]
    public WeaponData startingWeapon;

    [Header("Passive")]
    public HeroPassiveType passiveType;
    public float passiveValue;

    [Header("Unlock")]
    public int coinCost = 3000;
    public bool unlockedByDefault = false;

    [Header("Visual")]
    public Sprite portrait;

    [Header("Lore")]
    [TextArea(3, 6)]
    public string lore;
}