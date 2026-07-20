using System;
using System.Text;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SafeZoneShopAutoBuilder : MonoBehaviour
{
    public enum InfoTab
    {
        Arsenal,
        Cult,
        Order,
        Stats
    }

    [Header("References")]
    public ShopManager shopManager;
    public LevelUpMenu levelUpMenu;
    public WeaponInventory weaponInventory;
    public PlayerAttributes playerAttributes;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerXP playerXP;
    public PlayerShopStats playerShopStats;

    [Header("Build Behaviour")]
    public bool buildOnAwake = true;
    public bool hideExistingChildren = true;
    public bool rebuildEveryAwake = true;
    public bool refreshInfoWhileOpen = true;
    public bool forceFullscreenBlackShopPanel = true;
    public bool hideChallengeBossUIWhileShopOpen = true;
    public InfoTab defaultTab = InfoTab.Arsenal;

    [Header("Generated UI - Runtime")]
    public RectTransform generatedRoot;
    public TextMeshProUGUI infoTitleText;
    public TextMeshProUGUI infoContentText;

    private GameObject arsenalRoot;
    private readonly List<TextMeshProUGUI> activeSlotTexts = new List<TextMeshProUGUI>();
    private readonly List<TextMeshProUGUI> backpackSlotTexts = new List<TextMeshProUGUI>();
    private TextMeshProUGUI selectedWeaponText;
    private TextMeshProUGUI equipSendButtonText;
    private TextMeshProUGUI lockButtonText;
    private Button equipSendButton;
    private Button mergeButton;
    private Button lockButton;
    private Button dropButton;
    private Button detailsButton;
    private EquippedWeapon selectedWeapon;
    private bool selectedFromActive;

    private InfoTab currentTab;

    private const string GeneratedRootName = "GeneratedSafeZoneShopUI";
    private Canvas ownerCanvas;
    private readonly List<GameObject> hiddenExternalUIObjects = new List<GameObject>();
    private readonly List<Canvas> hiddenExternalCanvases = new List<Canvas>();

    void Awake()
    {
        RefreshReferences();

        if (buildOnAwake)
            BuildShopUI();
    }

    void OnEnable()
    {
        RefreshReferences();
        SetChallengeBossUISuppressed(true);

        if (generatedRoot == null && buildOnAwake)
            BuildShopUI();

        if (generatedRoot != null)
        {
            generatedRoot.gameObject.SetActive(true);
            generatedRoot.SetAsLastSibling();
        }

        ShowTab(defaultTab);

        if (shopManager != null)
        {
            shopManager.GenerateGoldOffers();
            shopManager.RefreshUI();
        }
    }

    void Update()
    {
        if (!refreshInfoWhileOpen) return;
        if (generatedRoot == null || !generatedRoot.gameObject.activeInHierarchy) return;

        RefreshCurrentTab();

        SetChallengeBossUISuppressed(true);
    }

    void OnDisable()
    {
        if (generatedRoot != null)
            generatedRoot.gameObject.SetActive(false);

        SetChallengeBossUISuppressed(false);
    }

    [ContextMenu("Rebuild Safe Zone Shop UI")]
    public void BuildShopUI()
    {
        RefreshReferences();
        ForceThisPanelToFullscreenBlack();

        if (rebuildEveryAwake)
            DestroyOldGeneratedRoot();

        if (hideExistingChildren)
            HideExistingChildren();

        ownerCanvas = GetComponentInParent<Canvas>();

        // IMPORTANT:
        // The challenge boss panel can live on another Canvas with a higher sorting order.
        // So the shop overlay must NOT be a child of the old shop/canvas.
        // It gets its own top-level Screen Space Overlay canvas at the maximum safe sorting order.
        GameObject rootObj = new GameObject(GeneratedRootName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasRenderer), typeof(Image));
        rootObj.transform.SetParent(null, false);
        rootObj.transform.SetAsLastSibling();
        generatedRoot = rootObj.GetComponent<RectTransform>();
        SetStretch(generatedRoot, Vector2.zero, Vector2.zero);
        generatedRoot.offsetMin = Vector2.zero;
        generatedRoot.offsetMax = Vector2.zero;
        generatedRoot.localScale = Vector3.one;

        Canvas overlayCanvas = rootObj.GetComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        overlayCanvas.overrideSorting = true;
        overlayCanvas.sortingOrder = 32767;

        CanvasScaler scaler = rootObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600f, 900f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Image rootImage = rootObj.GetComponent<Image>();
        rootImage.color = Color.black;
        rootImage.raycastTarget = true;

        // Main dark board. This keeps the shop readable even when the arena is busy behind it.
        CreateImagePanel(rootObj.transform, "MainShopBoard", new Vector2(0f, -5f), new Vector2(1220f, 680f), new Color(0.020f, 0.022f, 0.028f, 1f));
        CreateImagePanel(rootObj.transform, "TopGoldLine", new Vector2(0f, 292f), new Vector2(1120f, 3f), new Color(0.95f, 0.72f, 0.32f, 0.42f));
        CreateImagePanel(rootObj.transform, "WeaponShopBackdrop", new Vector2(-285f, 105f), new Vector2(760f, 150f), new Color(0f, 0f, 0f, 0.20f));
        CreateImagePanel(rootObj.transform, "GoldShopBackdrop", new Vector2(-285f, -105f), new Vector2(760f, 190f), new Color(0f, 0f, 0f, 0.20f));

        CreateText(rootObj.transform, "Title", "SAFE ZONE SHOP", 34, TextAlignmentOptions.Center, new Color(1f, 0.94f, 0.82f, 1f),
            new Vector2(0f, 315f), new Vector2(760f, 54f));

        CreateText(rootObj.transform, "Subtitle", "Prepare your build before the next wave", 15, TextAlignmentOptions.Center, new Color(0.78f, 0.80f, 0.85f, 1f),
            new Vector2(0f, 278f), new Vector2(760f, 28f));

        TextMeshProUGUI goldText = CreateText(rootObj.transform, "GoldText", "Gold: 0", 22, TextAlignmentOptions.Left, new Color(1f, 0.84f, 0.42f, 1f),
            new Vector2(-525f, 252f), new Vector2(240f, 34f));

        TextMeshProUGUI shardText = CreateText(rootObj.transform, "ChaosShardText", "Shards: 0", 22, TextAlignmentOptions.Left, new Color(0.68f, 0.88f, 1f, 1f),
            new Vector2(-345f, 252f), new Vector2(240f, 34f));

        CreateText(rootObj.transform, "WeaponSectionTitle", "WEAPONS - SPEND CHAOS SHARDS", 19, TextAlignmentOptions.Left, new Color(1f, 0.94f, 0.82f, 1f),
            new Vector2(-530f, 185f), new Vector2(420f, 32f));

        TextMeshProUGUI commonWeaponText = CreateWeaponCard(rootObj.transform, "CommonWeaponButton", "COMMON\nRandom Weapon\n2 Shards", WeaponTier.Common, new Vector2(-515f, 105f), () => shopManager != null && shopManager.BuyWeaponByTier(WeaponTier.Common));
        TextMeshProUGUI uncommonWeaponText = CreateWeaponCard(rootObj.transform, "UncommonWeaponButton", "UNCOMMON\nRandom Weapon\n5 Shards", WeaponTier.Uncommon, new Vector2(-335f, 105f), () => shopManager != null && shopManager.BuyWeaponByTier(WeaponTier.Uncommon));
        TextMeshProUGUI rareWeaponText = CreateWeaponCard(rootObj.transform, "RareWeaponButton", "RARE\nRandom Weapon\n10 Shards", WeaponTier.Rare, new Vector2(-155f, 105f), () => shopManager != null && shopManager.BuyWeaponByTier(WeaponTier.Rare));
        TextMeshProUGUI epicWeaponText = CreateWeaponCard(rootObj.transform, "EpicWeaponButton", "EPIC\nRandom Weapon\n18 Shards", WeaponTier.Epic, new Vector2(25f, 105f), () => shopManager != null && shopManager.BuyWeaponByTier(WeaponTier.Epic));

        CreateText(rootObj.transform, "GoldSectionTitle", "GOLD UPGRADES - HERO STATS", 19, TextAlignmentOptions.Left, new Color(1f, 0.94f, 0.82f, 1f),
            new Vector2(-530f, 5f), new Vector2(420f, 32f));

        TextMeshProUGUI offer1Label, offer1Cost;
        TextMeshProUGUI offer2Label, offer2Cost;
        TextMeshProUGUI offer3Label, offer3Cost;
        TextMeshProUGUI offer4Label, offer4Cost;

        CreateGoldOfferCard(rootObj.transform, "GoldOffer1", new Vector2(-515f, -90f), () => shopManager != null && shopManager.BuyGoldOffer(0), out offer1Label, out offer1Cost);
        CreateGoldOfferCard(rootObj.transform, "GoldOffer2", new Vector2(-335f, -90f), () => shopManager != null && shopManager.BuyGoldOffer(1), out offer2Label, out offer2Cost);
        CreateGoldOfferCard(rootObj.transform, "GoldOffer3", new Vector2(-155f, -90f), () => shopManager != null && shopManager.BuyGoldOffer(2), out offer3Label, out offer3Cost);
        CreateGoldOfferCard(rootObj.transform, "GoldOffer4", new Vector2(25f, -90f), () => shopManager != null && shopManager.BuyGoldOffer(3), out offer4Label, out offer4Cost);

        CreateButton(rootObj.transform, "GoldRerollButton", "Reroll Gold Offers", 16, new Vector2(-405f, -245f), new Vector2(260f, 48f), OnGoldRerollClicked,
            new Color(0.16f, 0.18f, 0.22f, 1f), new Color(1f, 0.90f, 0.68f, 1f));

        CreateButton(rootObj.transform, "ContinueButton", "START NEXT WAVE", 24, new Vector2(-120f, -245f), new Vector2(300f, 54f), OnContinueClicked,
            new Color(0.34f, 0.23f, 0.10f, 1f), new Color(1f, 0.94f, 0.82f, 1f));

        BuildRightInfoPanel(rootObj.transform);

        AssignShopManagerUI(
            goldText, shardText,
            commonWeaponText, uncommonWeaponText, rareWeaponText, epicWeaponText,
            offer1Label, offer2Label, offer3Label, offer4Label,
            offer1Cost, offer2Cost, offer3Cost, offer4Cost);

        ShowTab(defaultTab);

        if (shopManager != null)
        {
            shopManager.GenerateGoldOffers();
            shopManager.RefreshUI();
        }
    }

    void BuildRightInfoPanel(Transform parent)
    {
        GameObject panelObj = new GameObject("RightInfoPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObj.transform.SetParent(parent, false);
        RectTransform panelRt = panelObj.GetComponent<RectTransform>();
        SetMiddle(panelRt, new Vector2(385f, -40f), new Vector2(500f, 600f));

        Image panelImage = panelObj.GetComponent<Image>();
        panelImage.color = new Color(0.032f, 0.036f, 0.046f, 0.98f);

        CreateImagePanel(panelObj.transform, "RightPanelHeaderGlow", new Vector2(0f, 235f), new Vector2(455f, 2f), new Color(0.95f, 0.78f, 0.38f, 0.28f));

        CreateTabButton(panelObj.transform, "ArsenalTab", "Arsenal", 0, () => ShowTab(InfoTab.Arsenal));
        CreateTabButton(panelObj.transform, "CultTab", "Cult", 1, () => ShowTab(InfoTab.Cult));
        CreateTabButton(panelObj.transform, "OrderTab", "Order", 2, () => ShowTab(InfoTab.Order));
        CreateTabButton(panelObj.transform, "StatsTab", "Stats", 3, () => ShowTab(InfoTab.Stats));

        infoTitleText = CreateText(panelObj.transform, "InfoTitle", "ARSENAL", 22, TextAlignmentOptions.Center, new Color(1f, 0.94f, 0.82f, 1f),
            new Vector2(0f, 205f), new Vector2(450f, 40f));

        infoContentText = CreateText(panelObj.transform, "InfoContent", "", 13, TextAlignmentOptions.TopLeft, Color.white,
            new Vector2(0f, -45f), new Vector2(455f, 455f));
        infoContentText.enableWordWrapping = true;
        infoContentText.overflowMode = TextOverflowModes.Ellipsis;

        BuildArsenalGrid(panelObj.transform);
    }

    void CreateTabButton(Transform parent, string objectName, string label, int index, UnityEngine.Events.UnityAction action)
    {
        float width = 105f;
        float gap = 8f;
        float startX = -((width + gap) * 1.5f);
        CreateButton(parent, objectName, label, 12, new Vector2(startX + index * (width + gap), 260f), new Vector2(width, 36f), action,
            new Color(0.12f, 0.13f, 0.16f, 1f), new Color(0.92f, 0.94f, 0.98f, 1f));
    }

    TextMeshProUGUI CreateWeaponCard(Transform parent, string objectName, string text, WeaponTier tier, Vector2 pos, Func<bool> action)
    {
        Button button = CreateButton(parent, objectName, "", 18, pos, new Vector2(165f, 96f), () => action.Invoke(), GetTierCardColor(tier), new Color(0.10f, 0.10f, 0.10f, 1f));
        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = 18;
        label.fontSizeMin = 12;
        label.fontSizeMax = 20;
        label.enableAutoSizing = true;
        label.lineSpacing = 4f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(0.08f, 0.08f, 0.08f, 1f);
        return label;
    }

    void CreateGoldOfferCard(Transform parent, string objectName, Vector2 pos, Func<bool> action, out TextMeshProUGUI label, out TextMeshProUGUI cost)
    {
        Button button = CreateButton(parent, objectName, "", 16, pos, new Vector2(165f, 132f), () => action.Invoke(), Color.white, new Color(0.15f, 0.15f, 0.15f, 1f));

        GameObject labelObj = new GameObject("LabelText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObj.transform.SetParent(button.transform, false);
        RectTransform labelRt = labelObj.GetComponent<RectTransform>();
        SetStretch(labelRt, new Vector2(12f, 14f), new Vector2(12f, 10f));
        label = labelObj.GetComponent<TextMeshProUGUI>();
        label.text = "Offer";
        label.fontSize = 15;
        label.fontSizeMin = 9;
        label.fontSizeMax = 16;
        label.enableAutoSizing = true;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(0.15f, 0.15f, 0.15f, 1f);
        label.enableWordWrapping = true;
        label.overflowMode = TextOverflowModes.Ellipsis;

        GameObject costObj = new GameObject("CostText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        costObj.transform.SetParent(button.transform, false);
        RectTransform costRt = costObj.GetComponent<RectTransform>();
        costRt.anchorMin = new Vector2(0f, 0f);
        costRt.anchorMax = new Vector2(1f, 0f);
        costRt.pivot = new Vector2(0.5f, 0f);
        costRt.anchoredPosition = new Vector2(0f, 8f);
        costRt.sizeDelta = new Vector2(-20f, 25f);
        cost = costObj.GetComponent<TextMeshProUGUI>();
        cost.text = "Cost";
        cost.fontSize = 12;
        cost.alignment = TextAlignmentOptions.Center;
        cost.color = new Color(1f, 0.74f, 0.34f, 1f);
    }

    Button CreateButton(Transform parent, string objectName, string label, int fontSize, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        return CreateButton(parent, objectName, label, fontSize, pos, size, action, Color.white, new Color(0.18f, 0.18f, 0.18f, 1f));
    }

    Button CreateButton(Transform parent, string objectName, string label, int fontSize, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction action, Color backgroundColor, Color textColor)
    {
        GameObject btnObj = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        SetMiddle(rt, pos, size);

        Image img = btnObj.GetComponent<Image>();
        img.color = backgroundColor;

        Outline outline = btnObj.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.45f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        Button btn = btnObj.GetComponent<Button>();
        btn.onClick.AddListener(action);

        GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform trt = textObj.GetComponent<RectTransform>();
        SetStretch(trt, Vector2.zero, Vector2.zero);

        TextMeshProUGUI txt = textObj.GetComponent<TextMeshProUGUI>();
        txt.text = label;
        txt.fontSize = fontSize;
        txt.color = textColor;
        txt.alignment = TextAlignmentOptions.Center;
        txt.enableWordWrapping = true;
        txt.overflowMode = TextOverflowModes.Ellipsis;

        return btn;
    }


    Image CreateImagePanel(Transform parent, string objectName, Vector2 pos, Vector2 size, Color color)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        SetMiddle(rt, pos, size);

        Image image = obj.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    TextMeshProUGUI CreateText(Transform parent, string objectName, string text, int fontSize, TextAlignmentOptions alignment, Color color, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        SetMiddle(rt, pos, size);

        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.enableWordWrapping = true;
        tmp.overflowMode = TextOverflowModes.Overflow;
        return tmp;
    }

    void AssignShopManagerUI(
        TextMeshProUGUI goldText,
        TextMeshProUGUI shardText,
        TextMeshProUGUI commonWeaponText,
        TextMeshProUGUI uncommonWeaponText,
        TextMeshProUGUI rareWeaponText,
        TextMeshProUGUI epicWeaponText,
        TextMeshProUGUI offer1Label,
        TextMeshProUGUI offer2Label,
        TextMeshProUGUI offer3Label,
        TextMeshProUGUI offer4Label,
        TextMeshProUGUI offer1Cost,
        TextMeshProUGUI offer2Cost,
        TextMeshProUGUI offer3Cost,
        TextMeshProUGUI offer4Cost)
    {
        if (shopManager == null) return;

        shopManager.goldText = goldText;
        shopManager.chaosShardText = shardText;

        shopManager.commonWeaponCostText = commonWeaponText;
        shopManager.uncommonWeaponCostText = uncommonWeaponText;
        shopManager.rareWeaponCostText = rareWeaponText;
        shopManager.epicWeaponCostText = epicWeaponText;

        shopManager.offer1LabelText = offer1Label;
        shopManager.offer2LabelText = offer2Label;
        shopManager.offer3LabelText = offer3Label;
        shopManager.offer4LabelText = offer4Label;

        shopManager.offer1CostText = offer1Cost;
        shopManager.offer2CostText = offer2Cost;
        shopManager.offer3CostText = offer3Cost;
        shopManager.offer4CostText = offer4Cost;
    }

    void OnGoldRerollClicked()
    {
        if (shopManager == null)
            shopManager = FindObjectOfType<ShopManager>();

        if (shopManager != null)
            shopManager.RerollGoldShopOffers();
    }

    void OnContinueClicked()
    {
        SetChallengeBossUISuppressed(false);

        if (levelUpMenu == null)
            levelUpMenu = FindObjectOfType<LevelUpMenu>();

        if (levelUpMenu != null)
        {
            levelUpMenu.ContinueGame();
            return;
        }

        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowArsenal() => ShowTab(InfoTab.Arsenal);
    public void ShowCult() => ShowTab(InfoTab.Cult);
    public void ShowOrder() => ShowTab(InfoTab.Order);
    public void ShowStats() => ShowTab(InfoTab.Stats);

    public void ShowTab(InfoTab tab)
    {
        currentTab = tab;
        RefreshCurrentTab();
    }

    void RefreshCurrentTab()
    {
        if (infoContentText == null) return;
        RefreshReferences();

        if (infoTitleText != null)
            infoTitleText.text = currentTab.ToString().ToUpper();

        bool showingArsenal = currentTab == InfoTab.Arsenal;

        if (infoContentText != null)
            infoContentText.gameObject.SetActive(!showingArsenal);

        if (arsenalRoot != null)
            arsenalRoot.SetActive(showingArsenal);

        switch (currentTab)
        {
            case InfoTab.Arsenal:
                RefreshArsenalGrid();
                break;
            case InfoTab.Cult:
                infoContentText.text = BuildCultText();
                break;
            case InfoTab.Order:
                infoContentText.text = BuildOrderText();
                break;
            case InfoTab.Stats:
                infoContentText.text = BuildStatsText();
                break;
        }
    }


    void BuildArsenalGrid(Transform parent)
    {
        arsenalRoot = new GameObject("ArsenalGridRoot", typeof(RectTransform));
        arsenalRoot.transform.SetParent(parent, false);
        RectTransform rootRt = arsenalRoot.GetComponent<RectTransform>();
        SetMiddle(rootRt, new Vector2(0f, -35f), new Vector2(455f, 465f));

        CreateText(arsenalRoot.transform, "ActiveTitle", "ACTIVE WEAPONS", 13, TextAlignmentOptions.Left, Color.white,
            new Vector2(-135f, 175f), new Vector2(190f, 22f));
        CreateText(arsenalRoot.transform, "BackpackTitle", "BACKPACK", 13, TextAlignmentOptions.Left, Color.white,
            new Vector2(-135f, 25f), new Vector2(190f, 22f));

        activeSlotTexts.Clear();
        backpackSlotTexts.Clear();

        for (int i = 0; i < 6; i++)
        {
            int index = i;
            Vector2 pos = GetGridSlotPos(i, 125f);
            TextMeshProUGUI text = CreateMiniWeaponSlot(arsenalRoot.transform, "ActiveSlot" + i, pos, () => SelectArsenalWeapon(index, true));
            activeSlotTexts.Add(text);
        }

        for (int i = 0; i < 6; i++)
        {
            int index = i;
            Vector2 pos = GetGridSlotPos(i, -25f);
            TextMeshProUGUI text = CreateMiniWeaponSlot(arsenalRoot.transform, "BackpackSlot" + i, pos, () => SelectArsenalWeapon(index, false));
            backpackSlotTexts.Add(text);
        }

        GameObject detailsBack = new GameObject("SelectedWeaponDetailsBack", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        detailsBack.transform.SetParent(arsenalRoot.transform, false);
        RectTransform detailsBackRt = detailsBack.GetComponent<RectTransform>();
        SetMiddle(detailsBackRt, new Vector2(0f, -170f), new Vector2(430f, 82f));
        Image detailsBackImage = detailsBack.GetComponent<Image>();
        detailsBackImage.color = new Color(0.06f, 0.06f, 0.06f, 0.95f);

        selectedWeaponText = CreateText(detailsBack.transform, "SelectedWeaponDetailsText", "Tap a weapon slot to inspect it.", 10, TextAlignmentOptions.TopLeft, Color.white,
            new Vector2(0f, -2f), new Vector2(405f, 64f));
        selectedWeaponText.enableWordWrapping = true;
        selectedWeaponText.overflowMode = TextOverflowModes.Ellipsis;

        equipSendButton = CreateSmallActionButton(arsenalRoot.transform, "EquipSendButton", "Equip", new Vector2(-165f, -225f), OnEquipSendClicked, out equipSendButtonText);
        mergeButton = CreateSmallActionButton(arsenalRoot.transform, "MergeButton", "Merge", new Vector2(-55f, -225f), OnMergeClicked, out _);
        lockButton = CreateSmallActionButton(arsenalRoot.transform, "LockButton", "Lock", new Vector2(55f, -225f), OnLockClicked, out lockButtonText);
        dropButton = CreateSmallActionButton(arsenalRoot.transform, "DropButton", "Drop", new Vector2(165f, -225f), OnDropClicked, out _);

        arsenalRoot.SetActive(false);
    }

    Vector2 GetGridSlotPos(int index, float yStart)
    {
        float x = -150f + (index % 3) * 150f;
        float y = yStart - (index / 3) * 60f;
        return new Vector2(x, y);
    }

    TextMeshProUGUI CreateMiniWeaponSlot(Transform parent, string objectName, Vector2 pos, UnityEngine.Events.UnityAction action)
    {
        Button button = CreateButton(parent, objectName, "", 18, pos, new Vector2(112f, 48f), action,
            new Color(0.16f, 0.16f, 0.16f, 1f), Color.white);

        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
        label.fontSize = 18;
        label.fontSizeMin = 12;
        label.fontSizeMax = 24;
        label.enableAutoSizing = true;
        label.alignment = TextAlignmentOptions.Center;
        label.overflowMode = TextOverflowModes.Ellipsis;
        label.enableWordWrapping = true;
        return label;
    }

    Button CreateSmallActionButton(Transform parent, string objectName, string label, Vector2 pos, UnityEngine.Events.UnityAction action, out TextMeshProUGUI text)
    {
        Button button = CreateButton(parent, objectName, label, 10, pos, new Vector2(96f, 30f), action,
            new Color(0.20f, 0.20f, 0.20f, 1f), Color.white);
        text = button.GetComponentInChildren<TextMeshProUGUI>();
        return button;
    }

    void RefreshArsenalGrid()
    {
        if (weaponInventory == null)
        {
            if (selectedWeaponText != null) selectedWeaponText.text = "No WeaponInventory found.";
            return;
        }

        for (int i = 0; i < activeSlotTexts.Count; i++)
        {
            EquippedWeapon weapon = i < weaponInventory.activeWeapons.Count ? weaponInventory.activeWeapons[i] : null;
            activeSlotTexts[i].text = FormatSlotText(i + 1, weapon);
            SetSlotColor(activeSlotTexts[i], weapon);
        }

        for (int i = 0; i < backpackSlotTexts.Count; i++)
        {
            EquippedWeapon weapon = i < weaponInventory.backpackWeapons.Count ? weaponInventory.backpackWeapons[i] : null;
            backpackSlotTexts[i].text = FormatSlotText(i + 1, weapon);
            SetSlotColor(backpackSlotTexts[i], weapon);
        }

        bool selectionStillValid = selectedWeapon != null &&
            ((selectedFromActive && weaponInventory.activeWeapons.Contains(selectedWeapon)) ||
             (!selectedFromActive && weaponInventory.backpackWeapons.Contains(selectedWeapon)));

        if (!selectionStillValid)
            ClearArsenalSelection();
        else
            RefreshArsenalSelectionText();

        RefreshArsenalActionButtons();
    }

    string FormatSlotText(int slot, EquippedWeapon weapon)
    {
        if (weapon == null || weapon.weaponData == null)
            return "+";

        WeaponData data = weapon.weaponData;
        string locked = weapon.isLocked ? "\nLOCK" : "";
        return GetWeaponSlotIcon(data) + locked;
    }

    string GetWeaponSlotIcon(WeaponData data)
    {
        if (data == null) return "?";

        switch (data.attackType)
        {
            case AttackType.Melee:
                return "M";
            case AttackType.Ranged:
                return "R";
            case AttackType.Spell:
                return "S";
        }

        return "?";
    }

    string FormatWeaponIdentity(WeaponData data)
    {
        if (data == null) return "";

        string cult = data.cultType == CultType.None ? "" : FormatEnumName(data.cultType.ToString());
        string order = data.orderType == OrderType.None ? "" : FormatEnumName(data.orderType.ToString());

        if (!string.IsNullOrEmpty(cult) && !string.IsNullOrEmpty(order))
            return cult + " / " + order;

        if (!string.IsNullOrEmpty(cult))
            return cult;

        if (!string.IsNullOrEmpty(order))
            return order;

        return "";
    }

    Color GetTierCardColor(WeaponTier tier)
    {
        switch (tier)
        {
            case WeaponTier.Common:
                return new Color(0.82f, 0.82f, 0.82f, 1f);
            case WeaponTier.Uncommon:
                return new Color(0.56f, 0.90f, 0.58f, 1f);
            case WeaponTier.Rare:
                return new Color(0.52f, 0.68f, 0.95f, 1f);
            case WeaponTier.Epic:
                return new Color(0.72f, 0.46f, 0.93f, 1f);
            case WeaponTier.Legendary:
                return new Color(0.95f, 0.72f, 0.25f, 1f);
            default:
                return Color.white;
        }
    }

    void SetSlotColor(TextMeshProUGUI text, EquippedWeapon weapon)
    {
        if (text == null || text.transform.parent == null) return;
        Image image = text.transform.parent.GetComponent<Image>();
        if (image == null) return;

        if (weapon == null || weapon.weaponData == null)
        {
            image.color = new Color(0.12f, 0.12f, 0.12f, 1f);
            return;
        }

        switch (weapon.weaponData.weaponTier)
        {
            case WeaponTier.Common:
                image.color = new Color(0.30f, 0.30f, 0.30f, 1f);
                break;
            case WeaponTier.Uncommon:
                image.color = new Color(0.20f, 0.42f, 0.22f, 1f);
                break;
            case WeaponTier.Rare:
                image.color = new Color(0.18f, 0.32f, 0.55f, 1f);
                break;
            case WeaponTier.Epic:
                image.color = new Color(0.38f, 0.20f, 0.55f, 1f);
                break;
            case WeaponTier.Legendary:
                image.color = new Color(0.62f, 0.42f, 0.10f, 1f);
                break;
        }
    }

    void SelectArsenalWeapon(int index, bool fromActive)
    {
        if (weaponInventory == null) return;

        EquippedWeapon weapon = null;
        if (fromActive && index >= 0 && index < weaponInventory.activeWeapons.Count)
            weapon = weaponInventory.activeWeapons[index];
        else if (!fromActive && index >= 0 && index < weaponInventory.backpackWeapons.Count)
            weapon = weaponInventory.backpackWeapons[index];

        if (weapon == null || weapon.weaponData == null)
        {
            ClearArsenalSelection();
            return;
        }

        selectedWeapon = weapon;
        selectedFromActive = fromActive;
        RefreshArsenalSelectionText();
        RefreshArsenalActionButtons();
    }

    void ClearArsenalSelection()
    {
        selectedWeapon = null;
        selectedFromActive = false;
        RefreshArsenalSelectionText();
        RefreshArsenalActionButtons();
    }

    void RefreshArsenalSelectionText()
    {
        if (selectedWeaponText == null) return;

        if (selectedWeapon == null || selectedWeapon.weaponData == null)
        {
            selectedWeaponText.text = "Tap a weapon slot to inspect it.";
            return;
        }

        WeaponData data = selectedWeapon.weaponData;
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(data.weaponName + " [" + data.weaponTier + "]" + (selectedWeapon.isLocked ? "  LOCKED" : ""));

        string identity = FormatWeaponIdentity(data);
        if (!string.IsNullOrEmpty(identity))
            sb.AppendLine(identity);

        sb.AppendLine(data.attackType + " / " + data.damageType + " / " + data.scalingAttribute);
        sb.AppendLine("Damage: " + data.baseDamage + "   CD: " + data.baseCooldown.ToString("0.0") + "s   Range: " + data.attackRange.ToString("0.0"));
        sb.AppendLine();
        sb.AppendLine("Use the buttons below to manage this weapon.");

        selectedWeaponText.text = sb.ToString();
    }

    void RefreshArsenalActionButtons()
    {
        bool hasSelection = selectedWeapon != null && selectedWeapon.weaponData != null;

        if (equipSendButton != null) equipSendButton.gameObject.SetActive(hasSelection);
        if (mergeButton != null) mergeButton.gameObject.SetActive(hasSelection);
        if (lockButton != null) lockButton.gameObject.SetActive(hasSelection);
        if (dropButton != null) dropButton.gameObject.SetActive(hasSelection);

        if (!hasSelection) return;

        if (equipSendButtonText != null)
            equipSendButtonText.text = selectedFromActive ? "Backpack" : "Equip";

        if (lockButtonText != null)
            lockButtonText.text = selectedWeapon.isLocked ? "Unlock" : "Lock";
    }

    void OnEquipSendClicked()
    {
        if (selectedWeapon == null || weaponInventory == null) return;

        if (selectedFromActive)
        {
            if (!weaponInventory.CanAddBackpackWeapon())
            {
                Debug.Log("Backpack is full.");
                return;
            }

            weaponInventory.RemoveActiveWeapon(selectedWeapon);
            weaponInventory.backpackWeapons.Add(selectedWeapon);
        }
        else
        {
            if (!weaponInventory.CanAddActiveWeapon())
            {
                Debug.Log("Active weapon slots are full.");
                return;
            }

            weaponInventory.RemoveBackpackWeapon(selectedWeapon);
            weaponInventory.activeWeapons.Add(selectedWeapon);
        }

        ClearArsenalSelection();
        RefreshArsenalGrid();
    }

    void OnMergeClicked()
    {
        if (selectedWeapon == null || weaponInventory == null) return;

        bool merged = weaponInventory.TryMergeWeapon(selectedWeapon, selectedFromActive);
        if (merged)
        {
            ClearArsenalSelection();
            RefreshArsenalGrid();
        }
    }

    void OnLockClicked()
    {
        if (selectedWeapon == null) return;
        selectedWeapon.isLocked = !selectedWeapon.isLocked;
        RefreshArsenalGrid();
    }

    void OnDropClicked()
    {
        if (selectedWeapon == null || weaponInventory == null) return;

        if (selectedWeapon.isLocked)
        {
            Debug.Log("Cannot drop locked weapon.");
            return;
        }

        if (selectedFromActive)
            weaponInventory.RemoveActiveWeapon(selectedWeapon);
        else
            weaponInventory.RemoveBackpackWeapon(selectedWeapon);

        ClearArsenalSelection();
        RefreshArsenalGrid();
    }

    void OnDetailsClicked()
    {
        if (selectedWeapon == null || selectedWeapon.weaponData == null) return;

        WeaponData data = selectedWeapon.weaponData;
        Debug.Log("WEAPON DETAILS | " + data.weaponName + " | " + data.weaponTier + " | " + data.attackType + " / " + data.damageType + " | Damage: " + data.baseDamage + " | " + data.description);
    }

    string BuildArsenalText()
    {
        StringBuilder sb = new StringBuilder();

        if (weaponInventory == null)
            return "No WeaponInventory found.";

        sb.AppendLine("ACTIVE WEAPONS " + GetActiveWeaponCountText());
        if (weaponInventory.activeWeapons.Count == 0)
        {
            sb.AppendLine("Empty");
        }
        else
        {
            for (int i = 0; i < weaponInventory.activeWeapons.Count; i++)
            {
                EquippedWeapon equipped = weaponInventory.activeWeapons[i];
                if (equipped == null || equipped.weaponData == null) continue;
                sb.AppendLine(FormatWeaponLine(i + 1, equipped.weaponData));
            }
        }

        sb.AppendLine();
        sb.AppendLine("BACKPACK " + GetBackpackWeaponCountText());
        if (weaponInventory.backpackWeapons.Count == 0)
        {
            sb.AppendLine("Empty");
        }
        else
        {
            for (int i = 0; i < weaponInventory.backpackWeapons.Count; i++)
            {
                EquippedWeapon equipped = weaponInventory.backpackWeapons[i];
                if (equipped == null || equipped.weaponData == null) continue;
                sb.AppendLine(FormatWeaponLine(i + 1, equipped.weaponData));
            }
        }

        return sb.ToString();
    }

    string FormatWeaponLine(int slot, WeaponData weapon)
    {
        if (weapon == null) return slot + ". Empty";

        string identity = FormatWeaponIdentity(weapon);
        if (string.IsNullOrEmpty(identity))
            return slot + ". " + weapon.weaponName + " [" + weapon.weaponTier + "]";

        return slot + ". " + weapon.weaponName + " [" + weapon.weaponTier + "]\n" +
               "   " + identity;
    }

    string BuildCultText()
    {
        StringBuilder sb = new StringBuilder();
        SynergyManager synergy = SynergyManager.Instance != null ? SynergyManager.Instance : FindObjectOfType<SynergyManager>();

        List<string> activeBlocks = new List<string>();
        List<string> inactiveBlocks = new List<string>();

        foreach (CultType cult in Enum.GetValues(typeof(CultType)))
        {
            if (cult == CultType.None) continue;

            int points = synergy != null ? synergy.GetCultPoints(cult) : CountCultFromWeapons(cult);
            string block = FormatSynergyBlock(FormatEnumName(cult.ToString()), points, GetCultBonusText(cult, points), GetCultNextText(cult, points));

            if (points > 0)
                activeBlocks.Add(block);
            else
                inactiveBlocks.Add(block);
        }

        sb.AppendLine("ACTIVE CULTS");
        sb.AppendLine("Breakpoints: 1 / 2 / 4 / 6");
        sb.AppendLine();

        if (activeBlocks.Count == 0)
        {
            sb.AppendLine("None active");
            sb.AppendLine();
        }
        else
        {
            foreach (string block in activeBlocks)
                sb.Append(block);
        }

        sb.AppendLine("------------------------------");
        sb.AppendLine("INACTIVE CULTS");
        sb.AppendLine();

        foreach (string block in inactiveBlocks)
            sb.Append(block);

        return sb.ToString();
    }

    string BuildOrderText()
    {
        StringBuilder sb = new StringBuilder();
        SynergyManager synergy = SynergyManager.Instance != null ? SynergyManager.Instance : FindObjectOfType<SynergyManager>();

        List<string> activeBlocks = new List<string>();
        List<string> inactiveBlocks = new List<string>();

        foreach (OrderType order in Enum.GetValues(typeof(OrderType)))
        {
            if (order == OrderType.None) continue;

            int points = synergy != null ? synergy.GetOrderPoints(order) : CountOrderFromWeapons(order);
            string block = FormatSynergyBlock(FormatEnumName(order.ToString()), points, GetOrderBonusText(order, points), GetOrderNextText(order, points));

            if (points > 0)
                activeBlocks.Add(block);
            else
                inactiveBlocks.Add(block);
        }

        sb.AppendLine("ACTIVE ORDERS");
        sb.AppendLine("Breakpoints: 1 / 2 / 4 / 6");
        sb.AppendLine();

        if (activeBlocks.Count == 0)
        {
            sb.AppendLine("None active");
            sb.AppendLine();
        }
        else
        {
            foreach (string block in activeBlocks)
                sb.Append(block);
        }

        sb.AppendLine("------------------------------");
        sb.AppendLine("INACTIVE ORDERS");
        sb.AppendLine();

        foreach (string block in inactiveBlocks)
            sb.Append(block);

        return sb.ToString();
    }

    string FormatSynergyBlock(string name, int points, string activeText, string nextText)
    {
        StringBuilder sb = new StringBuilder();

        if (points > 0)
            sb.AppendLine("[ACTIVE] " + name + " (" + points + "/6)");
        else
            sb.AppendLine(name + " (" + points + "/6)");

        if (points > 0)
            sb.AppendLine("Active: " + activeText);
        else
            sb.AppendLine("Active: Inactive");

        sb.AppendLine("Next: " + nextText);
        sb.AppendLine();
        return sb.ToString();
    }

    string GetCultBonusText(CultType cult, int p)
    {
        if (p <= 0) return "Inactive";

        switch (cult)
        {
            case CultType.FlameCourt:
                if (p >= 6) return "+10% Burn Damage, +25% Burn Duration, Ignite Explosion, Worldfire";
                if (p >= 4) return "+10% Burn Damage, +25% Burn Duration, Ignite Explosion";
                if (p >= 2) return "+10% Burn Damage, +25% Burn Duration";
                return "+10% Burn Damage";

            case CultType.CircleOfSkadi:
                if (p >= 6) return "+10% Slow Strength, +25% Slow Duration, Freeze, Shatter";
                if (p >= 4) return "+10% Slow Strength, +25% Slow Duration, Freeze";
                if (p >= 2) return "+10% Slow Strength, +25% Slow Duration";
                return "+10% Slow Strength";

            case CultType.ThunderTribe:
                if (p >= 6) return "+10% Lightning Damage, +25% Chain Range, +1 Chain, Thunderstorm";
                if (p >= 4) return "+10% Lightning Damage, +25% Chain Range, +1 Chain";
                if (p >= 2) return "+10% Lightning Damage, +25% Chain Range";
                return "+10% Lightning Damage";

            case CultType.AncientGrove:
                if (p >= 6) return "+10% Root Duration, +10% Summon Damage, Grove Root, +1 Summon";
                if (p >= 4) return "+10% Root Duration, +10% Summon Damage, Grove Root";
                if (p >= 2) return "+10% Root Duration, +10% Summon Damage";
                return "+10% Root Duration";

            case CultType.CrimsonRite:
                if (p >= 6) return "+10% Bleed Damage, +25% Bleed Duration, Blood Heal, Blood Feast";
                if (p >= 4) return "+10% Bleed Damage, +25% Bleed Duration, Blood Heal";
                if (p >= 2) return "+10% Bleed Damage, +25% Bleed Duration";
                return "+10% Bleed Damage";

            case CultType.VeilOfEclipse:
                if (p >= 6) return "+5% Crit Chance, +15% Crit Damage, Shadow Mark, Execution";
                if (p >= 4) return "+5% Crit Chance, +15% Crit Damage, Shadow Mark";
                if (p >= 2) return "+5% Crit Chance, +15% Crit Damage";
                return "+5% Crit Chance";
        }

        return "Inactive";
    }

    string GetCultNextText(CultType cult, int p)
    {
        if (p >= 6) return "Max active";
        int next = GetNextBreakpoint(p);
        return next + "/6 - " + GetCultBreakpointText(cult, next);
    }

    string GetCultBreakpointText(CultType cult, int breakpoint)
    {
        switch (cult)
        {
            case CultType.FlameCourt:
                if (breakpoint == 1) return "+10% Burn Damage";
                if (breakpoint == 2) return "+25% Burn Duration";
                if (breakpoint == 4) return "Ignite Explosion";
                if (breakpoint == 6) return "Worldfire";
                break;
            case CultType.CircleOfSkadi:
                if (breakpoint == 1) return "+10% Slow Strength";
                if (breakpoint == 2) return "+25% Slow Duration";
                if (breakpoint == 4) return "Freeze";
                if (breakpoint == 6) return "Shatter";
                break;
            case CultType.ThunderTribe:
                if (breakpoint == 1) return "+10% Lightning Damage";
                if (breakpoint == 2) return "+25% Chain Range";
                if (breakpoint == 4) return "+1 Chain";
                if (breakpoint == 6) return "Thunderstorm";
                break;
            case CultType.AncientGrove:
                if (breakpoint == 1) return "+10% Root Duration";
                if (breakpoint == 2) return "+10% Summon Damage";
                if (breakpoint == 4) return "Grove Root";
                if (breakpoint == 6) return "+1 Summon";
                break;
            case CultType.CrimsonRite:
                if (breakpoint == 1) return "+10% Bleed Damage";
                if (breakpoint == 2) return "+25% Bleed Duration";
                if (breakpoint == 4) return "Blood Heal";
                if (breakpoint == 6) return "Blood Feast";
                break;
            case CultType.VeilOfEclipse:
                if (breakpoint == 1) return "+5% Crit Chance";
                if (breakpoint == 2) return "+15% Crit Damage";
                if (breakpoint == 4) return "Shadow Mark";
                if (breakpoint == 6) return "Execution";
                break;
        }
        return "Unknown";
    }

    string GetOrderBonusText(OrderType order, int p)
    {
        if (p <= 0) return "Inactive";

        switch (order)
        {
            case OrderType.UndyingLegion:
                if (p >= 6) return "+20% Max HP, +20% Armor, +20% Magic Resist, +5% Lifesteal, Undying";
                if (p >= 4) return "+10% Max HP, +10% Armor, +10% Magic Resist, +5% Lifesteal";
                if (p >= 2) return "+10% Max HP, +10% Armor, +10% Magic Resist";
                return "+10% Max HP";

            case OrderType.Hawkeye:
                if (p >= 6) return "+10% Projectile Speed, +10% Projectile Damage, +1 Pierce, Deadeye";
                if (p >= 4) return "+10% Projectile Speed, +10% Projectile Damage, +1 Pierce";
                if (p >= 2) return "+10% Projectile Speed, +10% Projectile Damage";
                return "+10% Projectile Speed";

            case OrderType.NinthSeal:
                if (p >= 6) return "+10% Spell Damage, +10% Spell CDR, +15% Double Cast, Arcane Echo";
                if (p >= 4) return "+10% Spell Damage, +10% Spell CDR, +15% Double Cast";
                if (p >= 2) return "+10% Spell Damage, +10% Spell CDR";
                return "+10% Spell Damage";

            case OrderType.AncientFiends:
                if (p >= 6) return "+10% Summon Damage, +15% Summon Attack Speed, Bonus Abilities, +1 Summon";
                if (p >= 4) return "+10% Summon Damage, +15% Summon Attack Speed, Bonus Abilities";
                if (p >= 2) return "+10% Summon Damage, +15% Summon Attack Speed";
                return "+10% Summon Damage";

            case OrderType.ForbiddenCurse:
                if (p >= 6) return "+10% DOT Damage, +20% DOT Duration, DOT Spread, +20% DOT Vulnerability";
                if (p >= 4) return "+10% DOT Damage, +20% DOT Duration, DOT Spread";
                if (p >= 2) return "+10% DOT Damage, +20% DOT Duration";
                return "+10% DOT Damage";

            case OrderType.ShadowVeil:
                if (p >= 6) return "+5% Crit Chance, +15% Crit Damage, Shadow Mark, Execution";
                if (p >= 4) return "+5% Crit Chance, +15% Crit Damage, Shadow Mark";
                if (p >= 2) return "+5% Crit Chance, +15% Crit Damage";
                return "+5% Crit Chance";
        }

        return "Inactive";
    }

    string GetOrderNextText(OrderType order, int p)
    {
        if (p >= 6) return "Max active";
        int next = GetNextBreakpoint(p);
        return next + "/6 - " + GetOrderBreakpointText(order, next);
    }

    string GetOrderBreakpointText(OrderType order, int breakpoint)
    {
        switch (order)
        {
            case OrderType.UndyingLegion:
                if (breakpoint == 1) return "+10% Max HP";
                if (breakpoint == 2) return "+10% Armor, +10% Magic Resist";
                if (breakpoint == 4) return "+5% Lifesteal";
                if (breakpoint == 6) return "Undying";
                break;
            case OrderType.Hawkeye:
                if (breakpoint == 1) return "+10% Projectile Speed";
                if (breakpoint == 2) return "+10% Projectile Damage";
                if (breakpoint == 4) return "+1 Pierce";
                if (breakpoint == 6) return "Deadeye";
                break;
            case OrderType.NinthSeal:
                if (breakpoint == 1) return "+10% Spell Damage";
                if (breakpoint == 2) return "+10% Spell CDR";
                if (breakpoint == 4) return "+15% Double Cast";
                if (breakpoint == 6) return "Arcane Echo";
                break;
            case OrderType.AncientFiends:
                if (breakpoint == 1) return "+10% Summon Damage";
                if (breakpoint == 2) return "+15% Summon Attack Speed";
                if (breakpoint == 4) return "Bonus Abilities";
                if (breakpoint == 6) return "+1 Summon";
                break;
            case OrderType.ForbiddenCurse:
                if (breakpoint == 1) return "+10% DOT Damage";
                if (breakpoint == 2) return "+20% DOT Duration";
                if (breakpoint == 4) return "DOT Spread";
                if (breakpoint == 6) return "+20% DOT Vulnerability";
                break;
            case OrderType.ShadowVeil:
                if (breakpoint == 1) return "+5% Crit Chance";
                if (breakpoint == 2) return "+15% Crit Damage";
                if (breakpoint == 4) return "Shadow Mark";
                if (breakpoint == 6) return "Execution";
                break;
        }
        return "Unknown";
    }

    int GetNextBreakpoint(int points)
    {
        if (points < 1) return 1;
        if (points < 2) return 2;
        if (points < 4) return 4;
        return 6;
    }

    int CountCultFromWeapons(CultType cult)
    {
        if (weaponInventory == null) return 0;
        int count = 0;
        for (int i = 0; i < weaponInventory.activeWeapons.Count; i++)
        {
            if (weaponInventory.activeWeapons[i] != null && weaponInventory.activeWeapons[i].weaponData != null && weaponInventory.activeWeapons[i].weaponData.cultType == cult)
                count++;
        }
        return count;
    }

    int CountOrderFromWeapons(OrderType order)
    {
        if (weaponInventory == null) return 0;
        int count = 0;
        for (int i = 0; i < weaponInventory.activeWeapons.Count; i++)
        {
            if (weaponInventory.activeWeapons[i] != null && weaponInventory.activeWeapons[i].weaponData != null && weaponInventory.activeWeapons[i].weaponData.orderType == order)
                count++;
        }
        return count;
    }


    void ForceThisPanelToFullscreenBlack()
    {
        if (!forceFullscreenBlackShopPanel) return;

        RectTransform ownRect = transform as RectTransform;
        if (ownRect != null)
        {
            SetStretch(ownRect, Vector2.zero, Vector2.zero);
            ownRect.offsetMin = Vector2.zero;
            ownRect.offsetMax = Vector2.zero;
            ownRect.localScale = Vector3.one;
        }

        Image ownImage = GetComponent<Image>();
        if (ownImage == null)
            ownImage = gameObject.AddComponent<Image>();

        ownImage.enabled = true;
        ownImage.raycastTarget = true;
        ownImage.color = Color.black;

        transform.SetAsLastSibling();
    }

    void HideExternalUIForShopNonDestructive()
    {
        SetChallengeBossUISuppressed(true);
    }

    void HideExternalUIForShop()
    {
        SetChallengeBossUISuppressed(true);
    }

    void SetChallengeBossUISuppressed(bool suppressed)
    {
        if (!hideChallengeBossUIWhileShopOpen) return;

        ChallengeBossSummonUI[] challengeUIs = FindObjectsOfType<ChallengeBossSummonUI>(true);
        for (int i = 0; i < challengeUIs.Length; i++)
        {
            if (challengeUIs[i] == null) continue;

            // Keep the controller object alive so it can come back during combat.
            if (!challengeUIs[i].gameObject.activeSelf)
                challengeUIs[i].gameObject.SetActive(true);

            challengeUIs[i].SetShopSuppressed(suppressed);
        }
    }

    void RestoreExternalUIAfterShop()
    {
        SetChallengeBossUISuppressed(false);
    }

    void RefreshReferences()
    {
        if (shopManager == null) shopManager = GetComponent<ShopManager>();
        if (shopManager == null) shopManager = FindObjectOfType<ShopManager>();
        if (levelUpMenu == null) levelUpMenu = FindObjectOfType<LevelUpMenu>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (weaponInventory == null) weaponInventory = player.GetComponent<WeaponInventory>();
            if (playerAttributes == null) playerAttributes = player.GetComponent<PlayerAttributes>();
            if (playerHealth == null) playerHealth = player.GetComponent<PlayerHealth>();
            if (playerMovement == null) playerMovement = player.GetComponent<PlayerMovement>();
            if (playerXP == null) playerXP = player.GetComponent<PlayerXP>();
            if (playerShopStats == null) playerShopStats = player.GetComponent<PlayerShopStats>();
        }

        if (weaponInventory == null) weaponInventory = FindObjectOfType<WeaponInventory>();
        if (playerAttributes == null) playerAttributes = FindObjectOfType<PlayerAttributes>();
        if (playerHealth == null) playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerMovement == null) playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerXP == null) playerXP = FindObjectOfType<PlayerXP>();
        if (playerShopStats == null) playerShopStats = FindObjectOfType<PlayerShopStats>();
    }

    void DestroyOldGeneratedRoot()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>(true);
        for (int i = allObjects.Length - 1; i >= 0; i--)
        {
            GameObject old = allObjects[i];
            if (old == null || old.name != GeneratedRootName) continue;

            if (Application.isPlaying)
                Destroy(old);
            else
                DestroyImmediate(old);
        }
    }

    void HideExistingChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == GeneratedRootName) continue;
            child.gameObject.SetActive(false);
        }
    }

    void SetMiddle(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    void SetStretch(RectTransform rt, Vector2 leftBottom, Vector2 rightTop)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = leftBottom;
        rt.offsetMax = -rightTop;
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


    string BuildStatsText()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("HERO STATS");
        sb.AppendLine();

        if (playerAttributes != null)
        {
            sb.AppendLine("Strength: " + GetIntField(playerAttributes, "strength"));
            sb.AppendLine("Agility: " + GetIntField(playerAttributes, "agility"));
            sb.AppendLine("Intelligence: " + GetIntField(playerAttributes, "intelligence"));
            sb.AppendLine();
        }
        else
        {
            sb.AppendLine("No PlayerAttributes found.");
            sb.AppendLine();
        }

        SynergyStats synergyStats = SynergyManager.Instance != null ? SynergyManager.Instance.GetStats() : null;

        sb.AppendLine("SURVIVAL");
        sb.AppendLine("Health: " + GetHealthText());
        sb.AppendLine("Max HP Bonus: " + FormatWholePercent(GetSynergyPercent(synergyStats, "maxHealthPercent")));
        sb.AppendLine("Armor: " + GetPlayerArmorText());
        sb.AppendLine("Armor Bonus: " + FormatWholePercent(GetSynergyPercent(synergyStats, "armorPercent")));
        sb.AppendLine("Magic Resist: " + GetPlayerMagicResistText());
        sb.AppendLine("Magic Resist Bonus: " + FormatWholePercent(GetSynergyPercent(synergyStats, "magicResistPercent")));
        sb.AppendLine("Lifesteal: " + FormatWholePercent(GetSynergyPercent(synergyStats, "universalLifestealPercent")));
        sb.AppendLine();

        sb.AppendLine("COMBAT");
        sb.AppendLine("Hero Damage: " + GetIntField(playerAttributes, "heroDamage", 0));
        sb.AppendLine("Bonus Damage: +" + GetFloatField(playerAttributes, "bonusHeroDamageFromShop", 0f).ToString("0"));
        sb.AppendLine("Attack Speed: " + FormatPercent(GetFloatField(playerShopStats, "attackSpeedPercent", 0f)));
        sb.AppendLine("Crit Chance: " + FormatCombinedPercent(GetFloatField(playerShopStats, "critChancePercent", 0f), GetSynergyPercent(synergyStats, "critChancePercent")));
        sb.AppendLine("Crit Damage: " + FormatCombinedPercent(GetFloatField(playerShopStats, "critDamagePercent", 0f), GetSynergyPercent(synergyStats, "critDamagePercent")));
        sb.AppendLine("Projectile Damage: " + FormatWholePercent(GetSynergyPercent(synergyStats, "projectileDamagePercent")));
        sb.AppendLine("Projectile Speed: " + FormatWholePercent(GetSynergyPercent(synergyStats, "projectileSpeedPercent")));
        sb.AppendLine("Projectile Pierce: +" + GetSynergyInt(synergyStats, "projectilePierceBonus"));
        sb.AppendLine();

        sb.AppendLine("MAGIC / ELEMENTS");
        sb.AppendLine("Spell Amp: " + FormatCombinedPercent(GetFloatField(playerShopStats, "spellAmpPercent", 0f), GetSynergyPercent(synergyStats, "spellDamagePercent")));
        sb.AppendLine("Cooldown Reduction: " + FormatCombinedPercent(GetFloatField(playerShopStats, "cooldownReductionPercent", 0f), GetSynergyPercent(synergyStats, "spellCooldownReductionPercent")));
        sb.AppendLine("Double Cast: " + FormatWholePercent(GetSynergyPercent(synergyStats, "doubleCastChance")));
        sb.AppendLine("Lightning Damage: " + FormatWholePercent(GetSynergyPercent(synergyStats, "lightningDamagePercent")));
        sb.AppendLine("Chain Range: " + FormatWholePercent(GetSynergyPercent(synergyStats, "chainRangePercent")));
        sb.AppendLine("Chain Bonus: +" + GetSynergyInt(synergyStats, "chainBonus"));
        sb.AppendLine("Burn Damage: " + FormatWholePercent(GetSynergyPercent(synergyStats, "burnDamagePercent")));
        sb.AppendLine("Burn Duration: " + FormatWholePercent(GetSynergyPercent(synergyStats, "burnDurationPercent")));
        sb.AppendLine();

        sb.AppendLine("STATUS / SUMMONS");
        sb.AppendLine("Bleed Damage: " + FormatWholePercent(GetSynergyPercent(synergyStats, "bleedDamagePercent")));
        sb.AppendLine("Bleed Duration: " + FormatWholePercent(GetSynergyPercent(synergyStats, "bleedDurationPercent")));
        sb.AppendLine("DOT Damage: " + FormatWholePercent(GetSynergyPercent(synergyStats, "dotDamagePercent")));
        sb.AppendLine("DOT Duration: " + FormatWholePercent(GetSynergyPercent(synergyStats, "dotDurationPercent")));
        sb.AppendLine("DOT Vulnerability: " + FormatWholePercent(GetSynergyPercent(synergyStats, "dotVulnerabilityPercent")));
        sb.AppendLine("Slow Strength: " + FormatWholePercent(GetSynergyPercent(synergyStats, "slowStrengthPercent")));
        sb.AppendLine("Slow Duration: " + FormatWholePercent(GetSynergyPercent(synergyStats, "slowDurationPercent")));
        sb.AppendLine("Root Duration: " + FormatWholePercent(GetSynergyPercent(synergyStats, "rootDurationPercent")));
        sb.AppendLine("Summon Damage: " + FormatWholePercent(GetSynergyPercent(synergyStats, "summonDamagePercent")));
        sb.AppendLine("Summon Attack Speed: " + FormatWholePercent(GetSynergyPercent(synergyStats, "summonAttackSpeedPercent")));
        sb.AppendLine("Additional Summons: +" + GetSynergyInt(synergyStats, "additionalSummons"));
        sb.AppendLine();

        sb.AppendLine("UTILITY");
        sb.AppendLine("Move Speed: " + (playerMovement != null ? playerMovement.moveSpeed.ToString("0.0") : "0.0"));
        sb.AppendLine("XP Gain: " + FormatPercent(GetFloatField(playerShopStats, "xpGainPercent", 0f)));
        sb.AppendLine("Gold Gain: " + FormatPercent(GetFloatField(playerShopStats, "goldGainPercent", 0f)));
        sb.AppendLine("Luck: " + FormatPercent(GetFloatField(playerShopStats, "luckPercent", 0f)));

        return sb.ToString();
    }


    string GetPlayerArmorText()
    {
        if (playerHealth != null)
            return playerHealth.armor.ToString();

        return GetFloatField(playerAttributes, "bonusArmor", 0f).ToString("0.0");
    }

    string GetPlayerMagicResistText()
    {
        if (playerHealth == null) return "0";
        return playerHealth.magicResist.ToString();
    }

    float GetSynergyPercent(SynergyStats stats, string fieldName)
    {
        return GetFloatField(stats, fieldName, 0f);
    }

    int GetSynergyInt(SynergyStats stats, string fieldName)
    {
        return GetIntField(stats, fieldName, 0);
    }

    string FormatWholePercent(float wholePercent)
    {
        return wholePercent.ToString("+0;-0;0") + "%";
    }

    string FormatCombinedPercent(float decimalPercent, float wholePercent)
    {
        float totalWholePercent = decimalPercent * 100f + wholePercent;
        return totalWholePercent.ToString("+0;-0;0") + "%";
    }

    int GetIntField(object target, string fieldName, int fallback = 0)
    {
        if (target == null) return fallback;

        var field = target.GetType().GetField(fieldName);
        if (field == null) return fallback;

        object value = field.GetValue(target);
        if (value is int intValue) return intValue;
        if (value is float floatValue) return Mathf.RoundToInt(floatValue);

        return fallback;
    }

    float GetFloatField(object target, string fieldName, float fallback = 0f)
    {
        if (target == null) return fallback;

        var field = target.GetType().GetField(fieldName);
        if (field == null) return fallback;

        object value = field.GetValue(target);
        if (value is float floatValue) return floatValue;
        if (value is int intValue) return intValue;

        return fallback;
    }

    string FormatEnumName(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return raw;
        StringBuilder sb = new StringBuilder();
        sb.Append(raw[0]);
        for (int i = 1; i < raw.Length; i++)
        {
            if (char.IsUpper(raw[i]) && !char.IsWhiteSpace(raw[i - 1]))
                sb.Append(' ');
            sb.Append(raw[i]);
        }
        return sb.ToString();
    }

    string FormatFloat(float value) => value.ToString("0.0");
    string FormatFlat(float value) => value.ToString("+0.0;-0.0;0.0");
    string FormatPercent(float value) => (value * 100f).ToString("+0;-0;0") + "%";

    string FormatMultiplierAsPercent(float multiplier, float extraPercent)
    {
        float total = (multiplier - 1f) + extraPercent;
        return FormatPercent(total);
    }
}
