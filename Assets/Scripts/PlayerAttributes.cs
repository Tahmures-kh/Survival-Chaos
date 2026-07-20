using UnityEngine;

public class PlayerAttributes : MonoBehaviour
{
    public enum HeroType
    {
        StrengthHero,
        AgilityHero,
        IntelligenceHero
    }

    [Header("Hero Type")]
    public HeroType heroType;

    [Header("Core Attributes")]
    public float strength = 5f;
    public float agility = 5f;
    public float intelligence = 5f;

    [Header("Growth Per Level - Strength Hero")]
    public float strengthHeroSTRGrowth = 1.5f;
    public float strengthHeroAGIGrowth = 0.4f;
    public float strengthHeroINTGrowth = 0.2f;

    [Header("Growth Per Level - Agility Hero")]
    public float agilityHeroSTRGrowth = 0.4f;
    public float agilityHeroAGIGrowth = 1.5f;
    public float agilityHeroINTGrowth = 0.2f;

    [Header("Growth Per Level - Intelligence Hero")]
    public float intelligenceHeroSTRGrowth = 0.4f;
    public float intelligenceHeroAGIGrowth = 0.2f;
    public float intelligenceHeroINTGrowth = 1.5f;

    [Header("Hero Damage")]
    public int baseHeroDamage = 20;
    public int bonusHeroDamageFromShop = 0;
    public int heroDamage;

    [Header("Hero Passive Bonuses")]
    public int passiveBonusArmor = 0;
    public float passiveMoveSpeedPercent = 0f;
    public float passiveAttackSpeedPercent = 0f;
    public float passiveCooldownReductionPercent = 0f;
    public float passiveSpellAmpPercent = 0f;
    public float passiveGoldGainPercent = 0f;
    public float passiveXPGainPercent = 0f;
    public float passiveProjectileSpeedPercent = 0f;

    [Header("Derived Stats")]
    public int bonusMaxHealth;
    public int bonusArmor;

    public float bonusMoveSpeed;
    public float attackSpeedMultiplier = 1f;
    public float spellCooldownMultiplier = 1f;
    public float spellAmpMultiplier = 1f;
    public float goldGainMultiplier = 1f;
    public float xpGainMultiplier = 1f;
    public float projectileSpeedMultiplier = 1f;

    void Start()
    {
        RecalculateStats();
    }

    public void LevelUpAttributes()
    {
        switch (heroType)
        {
            case HeroType.StrengthHero:
                strength += strengthHeroSTRGrowth;
                agility += strengthHeroAGIGrowth;
                intelligence += strengthHeroINTGrowth;
                break;

            case HeroType.AgilityHero:
                strength += agilityHeroSTRGrowth;
                agility += agilityHeroAGIGrowth;
                intelligence += agilityHeroINTGrowth;
                break;

            case HeroType.IntelligenceHero:
                strength += intelligenceHeroSTRGrowth;
                agility += intelligenceHeroAGIGrowth;
                intelligence += intelligenceHeroINTGrowth;
                break;
        }

        RecalculateStats();

        Debug.Log(
            "Level Growth Applied | STR: " + strength.ToString("0.0") +
            " | AGI: " + agility.ToString("0.0") +
            " | INT: " + intelligence.ToString("0.0")
        );
    }

    public void AddStrength(float amount)
    {
        strength += amount;
        RecalculateStats();
    }

    public void AddAgility(float amount)
    {
        agility += amount;
        RecalculateStats();
    }

    public void AddIntelligence(float amount)
    {
        intelligence += amount;
        RecalculateStats();
    }

    public void AddBonusHeroDamage(int amount)
    {
        bonusHeroDamageFromShop += amount;
        RecalculateStats();
    }

    public void AddAllAttributes(float amount)
    {
        strength += amount;
        agility += amount;
        intelligence += amount;
        ClampAttributes();
        RecalculateStats();
    }

    public void AddPrimaryAttributeTradeoff(float primaryAmount, float secondaryPenalty)
    {
        switch (heroType)
        {
            case HeroType.StrengthHero:
                strength += primaryAmount;
                agility -= secondaryPenalty;
                intelligence -= secondaryPenalty;
                break;

            case HeroType.AgilityHero:
                agility += primaryAmount;
                strength -= secondaryPenalty;
                intelligence -= secondaryPenalty;
                break;

            case HeroType.IntelligenceHero:
                intelligence += primaryAmount;
                strength -= secondaryPenalty;
                agility -= secondaryPenalty;
                break;
        }

        ClampAttributes();
        RecalculateStats();
    }

    void ClampAttributes()
    {
        strength = Mathf.Max(0f, strength);
        agility = Mathf.Max(0f, agility);
        intelligence = Mathf.Max(0f, intelligence);
    }

    public void RecalculateStats()
    {
        bonusMaxHealth = Mathf.RoundToInt(strength * 5f);
        bonusArmor = Mathf.FloorToInt(strength / 5f) + passiveBonusArmor;

        heroDamage = baseHeroDamage + bonusHeroDamageFromShop + Mathf.RoundToInt(GetPrimaryAttributeValue());

        bonusMoveSpeed = agility * 0.1f;

        // Soft cap here too (in addition to the hard combined cap in
        // EquippedWeapon) so the value shown in shop/stat panels never
        // reads as an absurd number even before weapon-side capping.
        attackSpeedMultiplier = Mathf.Min(1f + (agility * 0.03f) + passiveAttackSpeedPercent, 3f);

        spellCooldownMultiplier = 1f - (intelligence * 0.02f) - passiveCooldownReductionPercent;

        if (spellCooldownMultiplier < 0.25f)
            spellCooldownMultiplier = 0.25f;

        spellAmpMultiplier = 1f + passiveSpellAmpPercent;
        goldGainMultiplier = 1f + passiveGoldGainPercent;
        xpGainMultiplier = 1f + passiveXPGainPercent;
        projectileSpeedMultiplier = 1f + passiveProjectileSpeedPercent;

        PlayerHealth playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.SyncWithAttributes(this);
        }
    }

    public float GetPrimaryAttributeValue()
    {
        switch (heroType)
        {
            case HeroType.StrengthHero:
                return strength;

            case HeroType.AgilityHero:
                return agility;

            case HeroType.IntelligenceHero:
                return intelligence;
        }

        return strength;
    }

    public float GetAttributeValue(ScalingAttribute scalingAttribute)
    {
        switch (scalingAttribute)
        {
            case ScalingAttribute.Strength:
                return strength;

            case ScalingAttribute.Agility:
                return agility;

            case ScalingAttribute.Intelligence:
                return intelligence;
        }

        return 0f;
    }
}