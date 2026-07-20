using UnityEngine;

public class HeroManager : MonoBehaviour
{
    public HeroData selectedHero;

    private WeaponInventory weaponInventory;
    private PlayerAttributes playerAttributes;
    private bool heroApplied = false;

    void Awake()
    {
        weaponInventory = GetComponent<WeaponInventory>();
        playerAttributes = GetComponent<PlayerAttributes>();
    }

    void Start()
    {
        if (HeroSelectionStorage.SelectedHero != null)
        {
            selectedHero = HeroSelectionStorage.SelectedHero;
        }

        ApplySelectedHero();
    }

    public void ApplySelectedHero()
    {
        if (heroApplied) return;

        if (selectedHero == null)
        {
            Debug.LogWarning("No hero selected. Player will not receive a hero starting weapon.");
            return;
        }

        // Hero class defines which attribute grows fastest per level.
        // Previously never applied - every hero silently played as the
        // scene default (Strength).
        if (playerAttributes != null)
            playerAttributes.heroType = selectedHero.attributeType;

        ApplyStartingWeapon();
        ApplyHeroPassive();

        heroApplied = true;
        Debug.Log("Hero loaded: " + selectedHero.heroName);
    }

    void ApplyStartingWeapon()
    {
        if (weaponInventory == null) return;
        if (selectedHero.startingWeapon == null)
        {
            Debug.LogWarning("Selected hero has no starting weapon: " + selectedHero.heroName);
            return;
        }

        if (!weaponInventory.HasActiveWeapon(selectedHero.startingWeapon))
        {
            weaponInventory.AddActiveWeapon(selectedHero.startingWeapon);
        }
    }

    void ApplyHeroPassive()
    {
        if (playerAttributes == null) return;

        switch (selectedHero.passiveType)
        {
            case HeroPassiveType.BonusArmor:
                playerAttributes.passiveBonusArmor += Mathf.RoundToInt(selectedHero.passiveValue);
                break;

            case HeroPassiveType.BonusMoveSpeed:
                playerAttributes.passiveMoveSpeedPercent += selectedHero.passiveValue;
                break;

            case HeroPassiveType.BonusProjectileSpeed:
                playerAttributes.passiveProjectileSpeedPercent += selectedHero.passiveValue;
                break;

            case HeroPassiveType.BonusAttackSpeed:
                playerAttributes.passiveAttackSpeedPercent += selectedHero.passiveValue;
                break;

            case HeroPassiveType.BonusSpellAmplification:
                playerAttributes.passiveSpellAmpPercent += selectedHero.passiveValue;
                break;

            case HeroPassiveType.BonusGoldGain:
                playerAttributes.passiveGoldGainPercent += selectedHero.passiveValue;
                break;

            case HeroPassiveType.BonusXPGain:
                playerAttributes.passiveXPGainPercent += selectedHero.passiveValue;
                break;

            // V25 passives route through PlayerShopStats, which the damage,
            // regen and evasion systems already read every frame/hit.
            case HeroPassiveType.Lifesteal:
                AddShopStat(s => s.lifestealPercent += selectedHero.passiveValue);
                break;

            case HeroPassiveType.BonusCritChance:
                AddShopStat(s => s.critChancePercent =
                    Mathf.Clamp(s.critChancePercent + selectedHero.passiveValue, 0f, 1f));
                break;

            case HeroPassiveType.BonusHPRegen:
                AddShopStat(s => s.hpRegenFlat += selectedHero.passiveValue);
                break;

            case HeroPassiveType.BonusEvasion:
                AddShopStat(s => s.evasionPercent =
                    Mathf.Clamp(s.evasionPercent + selectedHero.passiveValue, 0f, 0.75f));
                break;
        }

        playerAttributes.RecalculateStats();
    }

    void AddShopStat(System.Action<PlayerShopStats> apply)
    {
        PlayerShopStats shopStats = GetComponent<PlayerShopStats>();

        if (shopStats == null)
            shopStats = gameObject.AddComponent<PlayerShopStats>();

        apply(shopStats);
    }
}
