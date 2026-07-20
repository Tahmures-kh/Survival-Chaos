using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

public class ShopInfoTabsUI : MonoBehaviour
{
    public enum TabType
    {
        Arsenal,
        Cult,
        Order,
        Stats
    }

    [Header("Optional Existing UI")]
    public RectTransform rightPanel;
    public TextMeshProUGUI contentText;
    public TextMeshProUGUI titleText;

    [Header("Optional References")]
    public PlayerAttributes playerAttributes;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerXP playerXP;
    public WeaponInventory weaponInventory;
    public PlayerShopStats playerShopStats;

    [Header("Behaviour")]
    public bool buildUIAutomatically = true;
    public bool refreshWhileOpen = true;
    public TabType defaultTab = TabType.Stats;

    [Header("Layout")]
    public Vector2 panelAnchoredPosition = new Vector2(-205f, -35f);
    public Vector2 panelSize = new Vector2(330f, 475f);

    private TabType currentTab;

    void Awake()
    {
        RefreshReferences();

        if (buildUIAutomatically && rightPanel == null)
            BuildRightInfoPanel();

        ShowTab(defaultTab);
    }

    void OnEnable()
    {
        RefreshReferences();
        ShowTab(currentTab);
    }

    void Update()
    {
        if (!refreshWhileOpen) return;
        if (rightPanel == null || !rightPanel.gameObject.activeInHierarchy) return;
        RefreshCurrentTab();
    }

    public void ShowArsenal() => ShowTab(TabType.Arsenal);
    public void ShowCult() => ShowTab(TabType.Cult);
    public void ShowOrder() => ShowTab(TabType.Order);
    public void ShowStats() => ShowTab(TabType.Stats);

    public void ShowTab(TabType tab)
    {
        currentTab = tab;
        RefreshCurrentTab();
    }

    void RefreshCurrentTab()
    {
        if (contentText == null) return;

        RefreshReferences();

        if (titleText != null)
            titleText.text = currentTab.ToString().ToUpper();

        switch (currentTab)
        {
            case TabType.Arsenal:
                contentText.text = BuildArsenalText();
                break;
            case TabType.Cult:
                contentText.text = BuildCultText();
                break;
            case TabType.Order:
                contentText.text = BuildOrderText();
                break;
            case TabType.Stats:
                contentText.text = BuildStatsText();
                break;
        }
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

    void BuildRightInfoPanel()
    {
        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject panelObj = new GameObject("RightInfoPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObj.transform.SetParent(transform, false);
        panelObj.transform.SetAsLastSibling();

        rightPanel = panelObj.GetComponent<RectTransform>();
        rightPanel.anchorMin = new Vector2(1f, 0.5f);
        rightPanel.anchorMax = new Vector2(1f, 0.5f);
        rightPanel.pivot = new Vector2(0.5f, 0.5f);
        rightPanel.anchoredPosition = panelAnchoredPosition;
        rightPanel.sizeDelta = panelSize;

        Image bg = panelObj.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.78f);

        GameObject tabRow = new GameObject("TabRow", typeof(RectTransform));
        tabRow.transform.SetParent(panelObj.transform, false);
        RectTransform tabRect = tabRow.GetComponent<RectTransform>();
        tabRect.anchorMin = new Vector2(0f, 1f);
        tabRect.anchorMax = new Vector2(1f, 1f);
        tabRect.pivot = new Vector2(0.5f, 1f);
        tabRect.anchoredPosition = new Vector2(0f, -8f);
        tabRect.sizeDelta = new Vector2(-16f, 42f);

        CreateTabButton(tabRow.transform, "Arsenal", 0, () => ShowArsenal());
        CreateTabButton(tabRow.transform, "Cult", 1, () => ShowCult());
        CreateTabButton(tabRow.transform, "Order", 2, () => ShowOrder());
        CreateTabButton(tabRow.transform, "Stats", 3, () => ShowStats());

        GameObject titleObj = new GameObject("InfoTitle", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        titleObj.transform.SetParent(panelObj.transform, false);
        titleText = titleObj.GetComponent<TextMeshProUGUI>();
        titleText.text = "STATS";
        titleText.fontSize = 20;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = Color.white;
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -55f);
        titleRect.sizeDelta = new Vector2(-20f, 32f);

        GameObject contentObj = new GameObject("InfoContentText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        contentObj.transform.SetParent(panelObj.transform, false);
        contentText = contentObj.GetComponent<TextMeshProUGUI>();
        contentText.fontSize = 10;
        contentText.alignment = TextAlignmentOptions.TopLeft;
        contentText.color = Color.white;
        contentText.enableWordWrapping = true;
        contentText.overflowMode = TextOverflowModes.Overflow;
        RectTransform contentRect = contentObj.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 0f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.offsetMin = new Vector2(18f, 18f);
        contentRect.offsetMax = new Vector2(-18f, -92f);
    }

    void CreateTabButton(Transform parent, string label, int index, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = new GameObject(label + "Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(parent, false);

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        float width = 72f;
        float gap = 4f;
        float startX = -((width + gap) * 1.5f);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, 32f);
        rt.anchoredPosition = new Vector2(startX + index * (width + gap), 0f);

        Image img = btnObj.GetComponent<Image>();
        img.color = new Color(0.12f, 0.12f, 0.12f, 0.95f);

        Button btn = btnObj.GetComponent<Button>();
        btn.onClick.AddListener(action);

        GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform trt = textObj.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        TextMeshProUGUI txt = textObj.GetComponent<TextMeshProUGUI>();
        txt.text = label;
        txt.fontSize = 12;
        txt.color = Color.white;
        txt.alignment = TextAlignmentOptions.Center;
    }

    string BuildStatsText()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("CORE");
        sb.AppendLine("STR: " + FormatFloat(playerAttributes != null ? playerAttributes.strength : 0f));
        sb.AppendLine("AGI: " + FormatFloat(playerAttributes != null ? playerAttributes.agility : 0f));
        sb.AppendLine("INT: " + FormatFloat(playerAttributes != null ? playerAttributes.intelligence : 0f));
        sb.AppendLine("Level: " + (playerXP != null ? playerXP.level.ToString() : "1"));
        sb.AppendLine();

        sb.AppendLine("OFFENSE / COMBAT");
        sb.AppendLine("Hero Damage: " + (playerAttributes != null ? playerAttributes.heroDamage.ToString() : "0"));
        sb.AppendLine("Shop Bonus Damage: +" + (playerAttributes != null ? playerAttributes.bonusHeroDamageFromShop.ToString() : "0"));
        sb.AppendLine("Attack Speed: " + FormatMultiplierAsPercent(playerAttributes != null ? playerAttributes.attackSpeedMultiplier : 1f, weaponInventory != null ? weaponInventory.attackSpeedModifier : 0f));
        sb.AppendLine("Cooldown Reduction: " + FormatPercent(weaponInventory != null ? weaponInventory.cooldownReduction : 0f));
        sb.AppendLine("Crit Chance: " + FormatPercent(playerShopStats != null ? playerShopStats.critChancePercent : 0f));
        sb.AppendLine("Crit Damage: " + FormatPercent(playerShopStats != null ? playerShopStats.critDamagePercent : 0f));
        sb.AppendLine("Spell Amp: " + FormatPercent(playerShopStats != null ? playerShopStats.spellAmpPercent : 0f));
        sb.AppendLine("Armor Reduction: +" + FormatFloat(playerShopStats != null ? playerShopStats.armorReductionFlat : 0f));
        sb.AppendLine("Attack Range: " + FormatPercent(playerShopStats != null ? playerShopStats.attackRangePercent : 0f));
        sb.AppendLine("Cast Range: " + FormatPercent(playerShopStats != null ? playerShopStats.castRangePercent : 0f));
        sb.AppendLine("AOE Radius: " + FormatPercent(playerShopStats != null ? playerShopStats.aoeRadiusPercent : 0f));
        sb.AppendLine("Cleave Radius: " + FormatPercent(playerShopStats != null ? playerShopStats.cleaveRadiusPercent : 0f));
        sb.AppendLine();

        sb.AppendLine("DEFENSE");
        sb.AppendLine("Health: " + GetHealthText());
        sb.AppendLine("Armor: " + (playerHealth != null ? playerHealth.armor.ToString() : "0"));
        sb.AppendLine("Magic Resist: " + (playerHealth != null ? playerHealth.magicResist.ToString() : "0"));
        sb.AppendLine("HP Regen: " + FormatFlat(playerShopStats != null ? playerShopStats.hpRegenFlat : 0f));
        sb.AppendLine("Evasion: " + FormatPercent(playerShopStats != null ? playerShopStats.evasionPercent : 0f));
        sb.AppendLine("Lifesteal: " + FormatPercent(playerShopStats != null ? playerShopStats.lifestealPercent : 0f));
        sb.AppendLine("Spell Lifesteal: " + FormatPercent(playerShopStats != null ? playerShopStats.spellLifestealPercent : 0f));
        sb.AppendLine();

        sb.AppendLine("UTILITY / ECONOMY");
        sb.AppendLine("Move Speed: " + FormatFloat(playerMovement != null ? playerMovement.moveSpeed : 0f));
        sb.AppendLine("Gold Gain: " + FormatMultiplierAsPercent(playerAttributes != null ? playerAttributes.goldGainMultiplier : 1f, playerShopStats != null ? playerShopStats.goldGainPercent : 0f));
        sb.AppendLine("XP Gain: " + FormatMultiplierAsPercent(playerAttributes != null ? playerAttributes.xpGainMultiplier : 1f, playerShopStats != null ? playerShopStats.xpGainPercent : 0f));
        sb.AppendLine("Pickup Range: +" + FormatFloat(playerShopStats != null ? playerShopStats.pickupRangeFlat : 0f));
        sb.AppendLine("Luck: " + FormatPercent(playerShopStats != null ? playerShopStats.luckPercent : 0f));
        sb.AppendLine();

        sb.AppendLine("WEAPONS");
        sb.AppendLine("Active: " + GetActiveWeaponCountText());
        sb.AppendLine("Backpack: " + GetBackpackWeaponCountText());

        return sb.ToString();
    }

    string BuildArsenalText()
    {
        StringBuilder sb = new StringBuilder();

        if (weaponInventory == null)
        {
            sb.AppendLine("No WeaponInventory found.");
            return sb.ToString();
        }

        sb.AppendLine("ACTIVE WEAPONS " + GetActiveWeaponCountText());
        for (int i = 0; i < weaponInventory.activeWeapons.Count; i++)
        {
            WeaponData weapon = weaponInventory.activeWeapons[i].weaponData;
            if (weapon == null) continue;
            sb.AppendLine("• " + weapon.weaponName + " [" + weapon.weaponTier + "]");
        }

        sb.AppendLine();
        sb.AppendLine("BACKPACK " + GetBackpackWeaponCountText());
        for (int i = 0; i < weaponInventory.backpackWeapons.Count; i++)
        {
            WeaponData weapon = weaponInventory.backpackWeapons[i].weaponData;
            if (weapon == null) continue;
            sb.AppendLine("• " + weapon.weaponName + " [" + weapon.weaponTier + "]");
        }

        return sb.ToString();
    }

    string BuildCultText()
    {
        return "CULT\n\nCult panel is reserved for synergy counts.\n\nNext implementation:\n• Flame Court\n• Circle of Skadi\n• Thunder Tribe\n• Ancient Grove\n• Crimson Rite\n• Veil of Eclipse\n\nEach row should show current count and next breakpoint.";
    }

    string BuildOrderText()
    {
        return "ORDER\n\nOrder panel is reserved for order counts.\n\nNext implementation:\n• Nightblades\n• Iron Vanguard\n• Arcane Circle\n• Beast Callers\n• Void Order\n\nEach row should show current count and current bonus.";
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
