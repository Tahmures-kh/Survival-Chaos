using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChallengeBossSummonUI : MonoBehaviour
{
    [Header("References")]
    public ChallengeBossDirector director;
    public RectTransform panel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI statusText;

    [Tooltip("Old visible summon count. Hidden if it exists.")]
    public TextMeshProUGUI counterText;

    public TextMeshProUGUI dangerText;
    public Button goldButton;
    public Button xpButton;
    public Button weaponButton;

    [Header("Button Labels")]
    public TextMeshProUGUI goldButtonLabel;
    public TextMeshProUGUI xpButtonLabel;
    public TextMeshProUGUI weaponButtonLabel;

    [Header("Style")]
    public Vector2 anchoredPosition = new Vector2(-20f, -130f);
    public Vector2 panelSize = new Vector2(320f, 168f);

    private bool externallySuppressed;
    private const string RuntimePanelName = "ChallengeBossRuntimePanel";

    public void SetShopSuppressed(bool suppressed)
    {
        // Compatibility for SafeZoneShopAutoBuilder.
        // We do NOT disable this GameObject anymore. We only hide/show the generated panel.
        externallySuppressed = suppressed;
        EnsureRuntimeUI();
        ApplyVisibility();
    }

    public void ForceShowDuringRun(ChallengeBossDirector owner)
    {
        if (owner != null)
            director = owner;

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        if (!enabled)
            enabled = true;

        externallySuppressed = false;
        EnsureRuntimeUI();
        ApplyVisibility();
    }

    void Awake()
    {
        if (director == null)
            director = FindObjectOfType<ChallengeBossDirector>();

        EnsureRuntimeUI();
        HookButtons();
        ApplyVisibility();
    }

    void OnEnable()
    {
        if (director == null)
            director = FindObjectOfType<ChallengeBossDirector>();

        EnsureRuntimeUI();
        HookButtons();
        ApplyVisibility();
    }

    void LateUpdate()
    {
        if (director == null)
            director = FindObjectOfType<ChallengeBossDirector>();

        EnsureRuntimeUI();
        RefreshTexts();
        ApplyVisibility();
    }

    void EnsureRuntimeUI()
    {
        // Make the controller object a proper UI RectTransform under the main Canvas.
        RectTransform selfRect = GetComponent<RectTransform>();
        if (selfRect == null)
            selfRect = gameObject.AddComponent<RectTransform>();

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
                transform.SetParent(canvas.transform, false);
        }

        selfRect.anchorMin = new Vector2(1f, 1f);
        selfRect.anchorMax = new Vector2(1f, 1f);
        selfRect.pivot = new Vector2(1f, 1f);
        selfRect.anchoredPosition = Vector2.zero;
        selfRect.sizeDelta = Vector2.zero;

        // Previous patches may have made a panel elsewhere or left refs empty.
        // We always keep one real visual panel as a CHILD of this object.
        if (panel == null || panel.transform.parent != transform || panel.name != RuntimePanelName)
        {
            Transform existing = transform.Find(RuntimePanelName);
            if (existing != null)
            {
                panel = existing as RectTransform;
            }
            else
            {
                GameObject panelObject = new GameObject(RuntimePanelName, typeof(RectTransform), typeof(Image));
                panelObject.transform.SetParent(transform, false);
                panel = panelObject.GetComponent<RectTransform>();

                Image img = panelObject.GetComponent<Image>();
                img.color = new Color(0.04f, 0.04f, 0.06f, 0.82f);
            }

            BuildPanelChildren();
        }

        panel.anchorMin = new Vector2(1f, 1f);
        panel.anchorMax = new Vector2(1f, 1f);
        panel.pivot = new Vector2(1f, 1f);
        panel.anchoredPosition = anchoredPosition;
        panel.sizeDelta = panelSize;

        transform.SetAsLastSibling();
        panel.SetAsLastSibling();
    }

    void BuildPanelChildren()
    {
        for (int i = panel.childCount - 1; i >= 0; i--)
            Destroy(panel.GetChild(i).gameObject);

        titleText = CreateText("Title", panel, "Challenge Bosses", 18, new Vector2(0f, -10f), new Vector2(300f, 26f));
        statusText = CreateText("Status", panel, "Cooldowns running", 14, new Vector2(0f, -38f), new Vector2(300f, 24f));
        dangerText = CreateText("Danger", panel, "Danger: Low", 13, new Vector2(0f, -64f), new Vector2(300f, 22f));

        goldButton = CreateButton("Gold Button", panel, "Gold\n00:30", new Vector2(-105f, -116f));
        xpButton = CreateButton("XP Button", panel, "XP\n00:30", new Vector2(0f, -116f));
        weaponButton = CreateButton("Weapon Button", panel, "Weapon\n00:30", new Vector2(105f, -116f));

        CacheButtonLabels();
        HookButtons();
    }

    void RefreshTexts()
    {
        if (director == null || panel == null)
            return;

        if (titleText != null)
            titleText.text = "Challenge Bosses";

        if (statusText != null)
            statusText.text = director.GetChallengeStatusText();

        if (counterText != null)
        {
            counterText.text = "";
            counterText.gameObject.SetActive(false);
        }

        if (dangerText != null)
            dangerText.text = director.GetDangerText();

        RefreshButton(ChallengeBossType.Gold, goldButton, goldButtonLabel, "Gold");
        RefreshButton(ChallengeBossType.XP, xpButton, xpButtonLabel, "XP");
        RefreshButton(ChallengeBossType.Weapon, weaponButton, weaponButtonLabel, "Weapon");
    }

    void ApplyVisibility()
    {
        if (panel == null)
            return;

        bool shopOpen = IsGeneratedShopOpen();

        // If the shop is closed, release any stale suppression left behind by old patches.
        if (!shopOpen)
            externallySuppressed = false;

        bool hasDirector = director != null && director.enableChallengeBosses;
        bool hasAnyLeft = true;

        if (director != null)
        {
            hasAnyLeft =
                director.goldBossesSpawned < director.maxChallengesPerType ||
                director.xpBossesSpawned < director.maxChallengesPerType ||
                director.weaponBossesSpawned < director.maxChallengesPerType ||
                director.challengeBossAlive;
        }

        bool shouldShow = hasDirector && hasAnyLeft && !shopOpen && !externallySuppressed;
        panel.gameObject.SetActive(shouldShow);

        if (shouldShow)
        {
            transform.SetAsLastSibling();
            panel.SetAsLastSibling();
        }
    }

    bool IsGeneratedShopOpen()
    {
        GameObject generatedShop = GameObject.Find("GeneratedSafeZoneShopUI");
        if (generatedShop != null && generatedShop.activeInHierarchy)
            return true;

        SafeZoneShopAutoBuilder builder = FindObjectOfType<SafeZoneShopAutoBuilder>();
        if (builder != null && builder.isActiveAndEnabled)
            return true;

        return false;
    }

    void HookButtons()
    {
        if (goldButton != null)
        {
            goldButton.onClick.RemoveAllListeners();
            goldButton.onClick.AddListener(() => Summon(ChallengeBossType.Gold));
        }

        if (xpButton != null)
        {
            xpButton.onClick.RemoveAllListeners();
            xpButton.onClick.AddListener(() => Summon(ChallengeBossType.XP));
        }

        if (weaponButton != null)
        {
            weaponButton.onClick.RemoveAllListeners();
            weaponButton.onClick.AddListener(() => Summon(ChallengeBossType.Weapon));
        }
    }

    void Summon(ChallengeBossType type)
    {
        if (director == null)
            director = FindObjectOfType<ChallengeBossDirector>();

        if (director == null)
            return;

        director.SummonChallengeBoss(type);
    }

    void RefreshButton(ChallengeBossType type, Button button, TextMeshProUGUI label, string title)
    {
        if (button == null || director == null)
            return;

        bool ready = director.CanSummonChallenge(type);
        button.interactable = ready;

        if (label == null)
            return;

        label.text = title + "\n" + director.GetChallengeStatusText(type);
    }

    void CacheButtonLabels()
    {
        if (goldButtonLabel == null && goldButton != null)
            goldButtonLabel = goldButton.GetComponentInChildren<TextMeshProUGUI>(true);

        if (xpButtonLabel == null && xpButton != null)
            xpButtonLabel = xpButton.GetComponentInChildren<TextMeshProUGUI>(true);

        if (weaponButtonLabel == null && weaponButton != null)
            weaponButtonLabel = weaponButton.GetComponentInChildren<TextMeshProUGUI>(true);
    }

    TextMeshProUGUI CreateText(string name, Transform parent, string text, int fontSize, Vector2 anchoredPos, Vector2 size)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        TextMeshProUGUI label = obj.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;

        return label;
    }

    Button CreateButton(string name, Transform parent, string text, Vector2 anchoredPos)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(92f, 52f);

        Image image = obj.GetComponent<Image>();
        image.color = new Color(0.18f, 0.18f, 0.22f, 0.95f);

        Button button = obj.GetComponent<Button>();
        button.targetGraphic = image;

        TextMeshProUGUI label = CreateText("Label", obj.transform, text, 13, new Vector2(0f, -8f), new Vector2(88f, 40f));
        label.raycastTarget = false;

        return button;
    }
}
