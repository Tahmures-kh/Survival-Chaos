using UnityEngine;
using TMPro;

public class ShopStatsPanelUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panelRoot;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI statsText;

    [Header("Optional References")]
    public PlayerAttributes playerAttributes;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerXP playerXP;
    public WeaponInventory weaponInventory;
    public PlayerShopStats playerShopStats;

    [Header("Behaviour")]
    public bool refreshWhileOpen = true;

    void Awake()
    {
        RefreshReferences();

        if (titleText != null)
            titleText.text = "STATS";

        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    void OnEnable()
    {
        RefreshReferences();
        RefreshStats();
    }

    void Update()
    {
        if (!refreshWhileOpen) return;
        if (panelRoot != null && !panelRoot.activeSelf) return;

        RefreshStats();
    }

    public void TogglePanel()
    {
        if (panelRoot == null)
        {
            Debug.LogWarning("ShopStatsPanelUI: panelRoot is not assigned.");
            return;
        }

        panelRoot.SetActive(!panelRoot.activeSelf);

        if (panelRoot.activeSelf)
            RefreshStats();
    }

    public void ShowPanel()
    {
        if (panelRoot == null) return;
        panelRoot.SetActive(true);
        RefreshStats();
    }

    public void HidePanel()
    {
        if (panelRoot == null) return;
        panelRoot.SetActive(false);
    }

    public void RefreshStats()
    {
        RefreshReferences();

        if (statsText == null) return;

        string text = "";

        text += "CORE\n";
        text += "STR: " + FormatFloat(playerAttributes != null ? playerAttributes.strength : 0f) + "\n";
        text += "AGI: " + FormatFloat(playerAttributes != null ? playerAttributes.agility : 0f) + "\n";
        text += "INT: " + FormatFloat(playerAttributes != null ? playerAttributes.intelligence : 0f) + "\n";
        text += "Primary: " + FormatFloat(playerAttributes != null ? playerAttributes.GetPrimaryAttributeValue() : 0f) + "\n";
        text += "Level: " + (playerXP != null ? playerXP.level.ToString() : "1") + "\n\n";

        text += "OFFENSE\n";
        text += "Hero Damage: " + (playerAttributes != null ? playerAttributes.heroDamage.ToString() : "0") + "\n";
        text += "Bonus Damage: " + (playerAttributes != null ? playerAttributes.bonusHeroDamageFromShop.ToString() : "0") + "\n";
        text += "Attack Speed: " + FormatPercent(GetAttackSpeedBonus()) + "\n";
        text += "Cooldown Reduction: " + FormatPercent(weaponInventory != null ? weaponInventory.cooldownReduction : 0f) + "\n";
        text += "Crit Chance: " + FormatPercent(playerShopStats != null ? playerShopStats.critChancePercent : 0f) + "\n";
        text += "Crit Damage: " + FormatPercent(playerShopStats != null ? playerShopStats.critDamagePercent : 0f) + "\n";
        text += "Spell Amp: " + FormatPercent(playerShopStats != null ? playerShopStats.spellAmpPercent : 0f) + "\n";
        text += "Armor Reduction: " + FormatFlat(playerShopStats != null ? playerShopStats.armorReductionFlat : 0f) + "\n\n";

        text += "RANGE / AREA\n";
        text += "Attack Range: " + FormatPercent(playerShopStats != null ? playerShopStats.attackRangePercent : 0f) + "  <size=13>(Ranged only)</size>\n";
        text += "Cast Range: " + FormatPercent(playerShopStats != null ? playerShopStats.castRangePercent : 0f) + "  <size=13>(Spells only)</size>\n";
        text += "AOE Radius: " + FormatPercent(playerShopStats != null ? playerShopStats.aoeRadiusPercent : 0f) + "\n";
        text += "Cleave Radius: " + FormatPercent(playerShopStats != null ? playerShopStats.cleaveRadiusPercent : 0f) + "  <size=13>(Melee only)</size>\n\n";

        text += "DEFENSE\n";
        text += "Health: " + GetHealthText() + "\n";
        text += "Armor: " + (playerHealth != null ? playerHealth.armor.ToString() : "0") + "\n";
        text += "Magic Resist: " + FormatFlat(playerShopStats != null ? playerShopStats.magicResistFlat : 0f) + "\n";
        text += "HP Regen: " + FormatFlat(playerShopStats != null ? playerShopStats.hpRegenFlat : 0f) + "\n";
        text += "Evasion: " + FormatPercent(playerShopStats != null ? playerShopStats.evasionPercent : 0f) + "\n";
        text += "Lifesteal: " + FormatPercent(playerShopStats != null ? playerShopStats.lifestealPercent : 0f) + "\n";
        text += "Spell Lifesteal: " + FormatPercent(playerShopStats != null ? playerShopStats.spellLifestealPercent : 0f) + "\n\n";

        text += "UTILITY / ECONOMY\n";
        text += "Move Speed: " + FormatFloat(playerMovement != null ? playerMovement.moveSpeed : 0f) + "\n";
        text += "Gold Gain: " + FormatMultiplierAsPercent(playerAttributes != null ? playerAttributes.goldGainMultiplier : 1f, playerShopStats != null ? playerShopStats.goldGainPercent : 0f) + "\n";
        text += "XP Gain: " + FormatMultiplierAsPercent(playerAttributes != null ? playerAttributes.xpGainMultiplier : 1f, playerShopStats != null ? playerShopStats.xpGainPercent : 0f) + "\n";
        text += "Pickup Range: +" + FormatFloat(playerShopStats != null ? playerShopStats.pickupRangeFlat : 0f) + "\n";
        text += "Luck: " + FormatPercent(playerShopStats != null ? playerShopStats.luckPercent : 0f) + "\n\n";

        text += "WEAPONS\n";
        text += "Active: " + GetActiveWeaponCountText() + "\n";
        text += "Backpack: " + GetBackpackWeaponCountText() + "\n";

        statsText.text = text;
    }

    void RefreshReferences()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            if (playerAttributes == null) playerAttributes = player.GetComponent<PlayerAttributes>();
            if (playerHealth == null) playerHealth = player.GetComponent<PlayerHealth>();
            if (playerMovement == null) playerMovement = player.GetComponent<PlayerMovement>();
            if (playerXP == null) playerXP = player.GetComponent<PlayerXP>();
            if (weaponInventory == null) weaponInventory = player.GetComponent<WeaponInventory>();
            if (playerShopStats == null) playerShopStats = player.GetComponent<PlayerShopStats>();
        }

        if (playerAttributes == null) playerAttributes = FindObjectOfType<PlayerAttributes>();
        if (playerHealth == null) playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerMovement == null) playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerXP == null) playerXP = FindObjectOfType<PlayerXP>();
        if (weaponInventory == null) weaponInventory = FindObjectOfType<WeaponInventory>();
        if (playerShopStats == null) playerShopStats = FindObjectOfType<PlayerShopStats>();
    }

    float GetAttackSpeedBonus()
    {
        float attributeBonus = playerAttributes != null ? playerAttributes.attackSpeedMultiplier - 1f : 0f;
        float inventoryBonus = weaponInventory != null ? weaponInventory.attackSpeedModifier : 0f;
        return attributeBonus + inventoryBonus;
    }

    string GetHealthText()
    {
        if (playerHealth == null) return "0 / 0";
        return playerHealth.currentHealth + " / " + playerHealth.maxHealth;
    }

    string GetActiveWeaponCountText()
    {
        if (weaponInventory == null) return "0 / 0";
        return weaponInventory.activeWeapons.Count + " / " + weaponInventory.maxActiveWeaponSlots;
    }

    string GetBackpackWeaponCountText()
    {
        if (weaponInventory == null) return "0 / 0";
        return weaponInventory.backpackWeapons.Count + " / " + weaponInventory.maxBackpackSlots;
    }

    string FormatFloat(float value)
    {
        return value.ToString("0.0");
    }

    string FormatFlat(float value)
    {
        return value.ToString("+0.0;-0.0;0.0");
    }

    string FormatPercent(float value)
    {
        return (value * 100f).ToString("+0;-0;0") + "%";
    }

    string FormatMultiplierAsPercent(float multiplier, float extraPercent)
    {
        float total = (multiplier - 1f) + extraPercent;
        return FormatPercent(total);
    }
}
