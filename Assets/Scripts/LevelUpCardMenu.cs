using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class LevelUpCardMenu : MonoBehaviour
{
    enum CardCategory
    {
        Attribute,
        Utility,
        Combat
    }

    class LevelCard
    {
        public string name;
        public string description;
        public string valueText;
        public CardCategory category;
        public ShopUpgradeType statType;
        public float value;
        public float secondaryPenalty;
        public ShopUpgradeValueMode valueMode = ShopUpgradeValueMode.Percent;
    }

    [Header("Runtime References")]
    public PlayerAttributes playerAttributes;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerShopStats playerShopStats;
    public WeaponInventory weaponInventory;

    [Header("UI")]
    public Canvas canvas;
    public GameObject panel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI subtitleText;
    public Button[] cardButtons = new Button[3];
    public TextMeshProUGUI[] cardTexts = new TextMeshProUGUI[3];

    private LevelCard[] currentCards = new LevelCard[3];
    private bool createdUI;

    void Awake()
    {
        RefreshReferences();
        EnsureUI();
        Hide();
    }

    void RefreshReferences()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            if (playerAttributes == null) playerAttributes = player.GetComponent<PlayerAttributes>();
            if (playerHealth == null) playerHealth = player.GetComponent<PlayerHealth>();
            if (playerMovement == null) playerMovement = player.GetComponent<PlayerMovement>();
            if (playerShopStats == null) playerShopStats = player.GetComponent<PlayerShopStats>();
            if (weaponInventory == null) weaponInventory = player.GetComponent<WeaponInventory>();

            if (playerShopStats == null)
                playerShopStats = player.AddComponent<PlayerShopStats>();
        }

        if (playerAttributes == null) playerAttributes = FindObjectOfType<PlayerAttributes>();
        if (playerHealth == null) playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerMovement == null) playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerShopStats == null) playerShopStats = FindObjectOfType<PlayerShopStats>();
        if (weaponInventory == null) weaponInventory = FindObjectOfType<WeaponInventory>();
    }

    void EnsureUI()
    {
        if (createdUI || panel != null)
            return;

        createdUI = true;

        GameObject canvasGO = new GameObject("LevelUpCardsCanvas");
        canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        GameObject panelGO = CreateUIObject("LevelUpCardsPanel", canvasGO.transform);
        panel = panelGO;
        Image panelImage = panelGO.AddComponent<Image>();
        panelImage.color = new Color(0.05f, 0.05f, 0.06f, 0.92f);
        RectTransform panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.5f, 0.5f);
        panelRT.anchorMax = new Vector2(0.5f, 0.5f);
        panelRT.pivot = new Vector2(0.5f, 0.5f);
        panelRT.sizeDelta = new Vector2(1200f, 520f);
        panelRT.anchoredPosition = Vector2.zero;

        titleText = CreateText("Title", panelGO.transform, "LEVEL UP", 48, TextAlignmentOptions.Center);
        RectTransform titleRT = titleText.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 1f);
        titleRT.anchorMax = new Vector2(0.5f, 1f);
        titleRT.pivot = new Vector2(0.5f, 1f);
        titleRT.sizeDelta = new Vector2(900f, 70f);
        titleRT.anchoredPosition = new Vector2(0f, -25f);

        subtitleText = CreateText("Subtitle", panelGO.transform, "Choose one growth card", 24, TextAlignmentOptions.Center);
        RectTransform subtitleRT = subtitleText.GetComponent<RectTransform>();
        subtitleRT.anchorMin = new Vector2(0.5f, 1f);
        subtitleRT.anchorMax = new Vector2(0.5f, 1f);
        subtitleRT.pivot = new Vector2(0.5f, 1f);
        subtitleRT.sizeDelta = new Vector2(900f, 45f);
        subtitleRT.anchoredPosition = new Vector2(0f, -90f);

        float[] xPositions = new float[] { -380f, 0f, 380f };

        for (int i = 0; i < 3; i++)
        {
            GameObject cardGO = CreateUIObject("LevelCard_" + i, panelGO.transform);
            Image cardImage = cardGO.AddComponent<Image>();
            cardImage.color = GetCategoryColor((CardCategory)i);
            Button button = cardGO.AddComponent<Button>();
            cardButtons[i] = button;

            RectTransform cardRT = cardGO.GetComponent<RectTransform>();
            cardRT.anchorMin = new Vector2(0.5f, 0.5f);
            cardRT.anchorMax = new Vector2(0.5f, 0.5f);
            cardRT.pivot = new Vector2(0.5f, 0.5f);
            cardRT.sizeDelta = new Vector2(310f, 300f);
            cardRT.anchoredPosition = new Vector2(xPositions[i], -45f);

            TextMeshProUGUI text = CreateText("CardText", cardGO.transform, "", 24, TextAlignmentOptions.Center);
            text.enableAutoSizing = true;
            text.fontSizeMin = 15;
            text.fontSizeMax = 26;
            text.color = Color.white;
            RectTransform textRT = text.GetComponent<RectTransform>();
            textRT.anchorMin = new Vector2(0f, 0f);
            textRT.anchorMax = new Vector2(1f, 1f);
            textRT.offsetMin = new Vector2(18f, 18f);
            textRT.offsetMax = new Vector2(-18f, -18f);
            cardTexts[i] = text;
        }
    }

    GameObject CreateUIObject(string objectName, Transform parent)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        return go;
    }

    TextMeshProUGUI CreateText(string objectName, Transform parent, string text, int size, TextAlignmentOptions alignment)
    {
        GameObject go = CreateUIObject(objectName, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        tmp.enableWordWrapping = true;
        return tmp;
    }

    // Queue support: if the menu is already open (e.g. one XP orb granted
    // multiple level-ups), remember the extra picks instead of overwriting
    // the current cards. Each pick then re-opens the menu until the queue
    // is empty, so the player never loses a card choice.
    private int pendingShows = 0;

    public void ShowCards()
    {
        if (panel != null && panel.activeSelf)
        {
            pendingShows++;
            return;
        }

        RefreshReferences();
        EnsureUI();

        RollThreeRandomCards();

        for (int i = 0; i < 3; i++)
        {
            int index = i;
            if (cardButtons[i] != null)
            {
                cardButtons[i].onClick.RemoveAllListeners();
                cardButtons[i].onClick.AddListener(() => PickCard(index));
            }

            if (cardTexts[i] != null)
                cardTexts[i].text = BuildCardText(currentCards[i]);
        }

        if (panel != null)
            panel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void PickCard(int index)
    {
        if (index < 0 || index >= currentCards.Length)
            return;

        ApplyCard(currentCards[index]);
        Hide();

        if (pendingShows > 0)
        {
            pendingShows--;
            ShowCards(); // keeps Time.timeScale at 0 until the queue is empty
            return;
        }

        Time.timeScale = 1f;
    }


    void RollThreeRandomCards()
    {
        // Fixed layout: exactly 1 Attribute, 1 Utility, 1 Combat.
        // This prevents bad rolls like Utility / Utility / Combat and makes each level-up decision clearer.
        currentCards[0] = PickRandomCard(BuildAttributeCards());
        currentCards[1] = PickRandomCard(BuildUtilityCards());
        currentCards[2] = PickRandomCard(BuildCombatCards());
    }

    LevelCard PickRandomCard(List<LevelCard> cards)
    {
        if (cards == null || cards.Count == 0)
            return null;

        return cards[Random.Range(0, cards.Count)];
    }

    List<LevelCard> BuildAllCardPool()
    {
        List<LevelCard> cards = new List<LevelCard>();

        cards.AddRange(BuildAttributeCards());
        cards.AddRange(BuildUtilityCards());
        cards.AddRange(BuildCombatCards());

        return cards;
    }

    List<LevelCard> BuildAttributeCards()
    {
        List<LevelCard> cards = new List<LevelCard>();

        cards.Add(new LevelCard
        {
            name = "Focused Training",
            description = "Strengthen your hero identity.",
            valueText = "+10 Primary Attribute",
            category = CardCategory.Attribute,
            statType = ShopUpgradeType.PrimaryAttribute,
            value = 10f,
            secondaryPenalty = 0f,
            valueMode = ShopUpgradeValueMode.Flat
        });

        cards.Add(new LevelCard
        {
            name = "Risky Focus",
            description = "Specialize harder, but weaken your secondary attributes.",
            valueText = "+18 Primary / -6 Secondary",
            category = CardCategory.Attribute,
            statType = ShopUpgradeType.PrimaryAttribute,
            value = 18f,
            secondaryPenalty = 6f,
            valueMode = ShopUpgradeValueMode.Flat
        });

        cards.Add(new LevelCard
        {
            name = "Balanced Growth",
            description = "Improve your whole attribute foundation.",
            valueText = "+5 All Attributes",
            category = CardCategory.Attribute,
            statType = ShopUpgradeType.AllAttributes,
            value = 5f,
            valueMode = ShopUpgradeValueMode.Flat
        });

        cards.Add(new LevelCard
        {
            name = "Deep Practice",
            description = "A stronger identity gain with no tradeoff.",
            valueText = "+14 Primary Attribute",
            category = CardCategory.Attribute,
            statType = ShopUpgradeType.PrimaryAttribute,
            value = 14f,
            secondaryPenalty = 0f,
            valueMode = ShopUpgradeValueMode.Flat
        });

        return cards;
    }

    List<LevelCard> BuildUtilityCards()
    {
        List<LevelCard> cards = new List<LevelCard>();
        cards.Add(new LevelCard { name = "Fast Learner", description = "Earn more XP from future drops.", valueText = "+8% XP Gain", category = CardCategory.Utility, statType = ShopUpgradeType.XPGain, value = 0.08f });
        cards.Add(new LevelCard { name = "Greedy Hands", description = "Earn more gold from future drops.", valueText = "+8% Gold Gain", category = CardCategory.Utility, statType = ShopUpgradeType.GoldGain, value = 0.08f });
        cards.Add(new LevelCard { name = "Wind Step", description = "Move faster through danger.", valueText = "+0.20 Move Speed", category = CardCategory.Utility, statType = ShopUpgradeType.MoveSpeed, value = 0.20f, valueMode = ShopUpgradeValueMode.Flat });
        cards.Add(new LevelCard { name = "Magnet Sense", description = "Collect drops from farther away.", valueText = "+0.60 Pickup Range", category = CardCategory.Utility, statType = ShopUpgradeType.PickupRange, value = 0.60f, valueMode = ShopUpgradeValueMode.Flat });
        cards.Add(new LevelCard { name = "Lucky Pulse", description = "Improve future rarity chances slightly.", valueText = "+5% Luck", category = CardCategory.Utility, statType = ShopUpgradeType.Luck, value = 0.05f });
        cards.Add(new LevelCard { name = "Long Breath", description = "Regenerate health slowly between hits.", valueText = "+1 HP Regen", category = CardCategory.Utility, statType = ShopUpgradeType.HPRegen, value = 1f, valueMode = ShopUpgradeValueMode.Flat });
        return cards;
    }

    List<LevelCard> BuildCombatCards()
    {
        List<LevelCard> cards = new List<LevelCard>();
        cards.Add(new LevelCard { name = "Sharp Instinct", description = "Increase hero bonus damage.", valueText = "+6 Bonus Damage", category = CardCategory.Combat, statType = ShopUpgradeType.Damage, value = 6f, valueMode = ShopUpgradeValueMode.Flat });
        cards.Add(new LevelCard { name = "Battle Rhythm", description = "Weapons attack faster.", valueText = "+5% Attack Speed", category = CardCategory.Combat, statType = ShopUpgradeType.AttackSpeed, value = 0.05f });
        cards.Add(new LevelCard { name = "Predator Eye", description = "Improve critical strike chance.", valueText = "+3% Crit Chance", category = CardCategory.Combat, statType = ShopUpgradeType.CritChance, value = 0.03f });
        cards.Add(new LevelCard { name = "Execution Theory", description = "Critical strikes hit harder.", valueText = "+15% Crit Damage", category = CardCategory.Combat, statType = ShopUpgradeType.CritDamage, value = 0.15f });
        cards.Add(new LevelCard { name = "Arcane Pressure", description = "Spell damage is amplified after calculation.", valueText = "+6% Spell Amp", category = CardCategory.Combat, statType = ShopUpgradeType.SpellAmp, value = 0.06f });
        cards.Add(new LevelCard { name = "Accelerated Flow", description = "Weapons recover faster.", valueText = "+4% Cooldown Reduction", category = CardCategory.Combat, statType = ShopUpgradeType.CooldownReduction, value = 0.04f });
        cards.Add(new LevelCard { name = "Sundering Edge", description = "Reduce enemy armor effect.", valueText = "+1 Armor Reduction", category = CardCategory.Combat, statType = ShopUpgradeType.ArmorReduction, value = 1f, valueMode = ShopUpgradeValueMode.Flat });
        cards.Add(new LevelCard { name = "Wider Cleave", description = "Melee cleaves hit a wider area.", valueText = "+8% Cleave Radius", category = CardCategory.Combat, statType = ShopUpgradeType.CleaveRadius, value = 0.08f });
        return cards;
    }

    string BuildCardText(LevelCard card)
    {
        if (card == null)
            return "EMPTY";

        // Clean text-only cards for now.
        // No Unicode symbols and no fake text icons, because they make the card look crowded.
        return "<size=22><b>" + card.category.ToString().ToUpper() + "</b></size>" +
               "\n\n<size=28><b>" + card.name + "</b></size>" +
               "\n\n" + card.description +
               "\n\n<color=#FFD37A><b>" + card.valueText + "</b></color>";
    }

    void ApplyCard(LevelCard card)
    {
        if (card == null)
            return;

        RefreshReferences();

        switch (card.statType)
        {
            case ShopUpgradeType.PrimaryAttribute:
                if (playerAttributes != null) playerAttributes.AddPrimaryAttributeTradeoff(card.value, card.secondaryPenalty);
                break;

            case ShopUpgradeType.AllAttributes:
                if (playerAttributes != null) playerAttributes.AddAllAttributes(card.value);
                break;

            case ShopUpgradeType.Damage:
                if (playerAttributes != null) playerAttributes.AddBonusHeroDamage(Mathf.RoundToInt(card.value));
                break;

            case ShopUpgradeType.MoveSpeed:
                if (playerMovement != null) playerMovement.AddMoveSpeed(card.value);
                break;

            case ShopUpgradeType.AttackSpeed:
                if (playerShopStats != null) playerShopStats.ApplyUpgrade(card.statType, card.value, card.valueMode);
                if (weaponInventory != null) weaponInventory.AddAttackSpeedModifier(card.value);
                break;

            case ShopUpgradeType.CooldownReduction:
                if (playerShopStats != null) playerShopStats.ApplyUpgrade(card.statType, card.value, card.valueMode);
                if (weaponInventory != null) weaponInventory.AddCooldownReduction(card.value);
                break;

            default:
                if (playerShopStats != null)
                    playerShopStats.ApplyUpgrade(card.statType, card.value, card.valueMode);
                break;
        }

        if (playerHealth != null)
            playerHealth.RefreshDefenseStats();

        Debug.Log("LEVEL CARD PICKED | " + card.category + " | " + card.name + " | " + card.valueText);
    }

    Color GetCategoryColor(CardCategory category)
    {
        switch (category)
        {
            case CardCategory.Attribute:
                return new Color(0.20f, 0.18f, 0.10f, 0.95f);
            case CardCategory.Utility:
                return new Color(0.10f, 0.18f, 0.20f, 0.95f);
            case CardCategory.Combat:
                return new Color(0.20f, 0.10f, 0.10f, 0.95f);
        }

        return new Color(0.12f, 0.12f, 0.12f, 0.95f);
    }
}
