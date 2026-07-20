using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Dark fantasy hero selection screen. Runs automatically when the
// HeroSelection scene loads. Hides the old 3 hardcoded hero buttons and
// builds a card grid from every HeroData found in Resources/Heroes
// (falls back to the manager's serialized Knight/Ranger/Mage if the
// V25 content builder has not been run yet).
public static class HeroSelectionScreenV2
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        if (SceneManager.GetActiveScene().name == "HeroSelection")
            Build();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "HeroSelection")
            Build();
    }

    static void Build()
    {
        HeroSelectionManager manager = Object.FindObjectOfType<HeroSelectionManager>();
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (manager == null || canvas == null) return;
        if (canvas.transform.Find("DF_Background") != null) return;

        // --- collect heroes ---
        List<HeroData> heroes = new List<HeroData>(Resources.LoadAll<HeroData>("Heroes"));

        if (heroes.Count == 0)
        {
            if (manager.knight != null) heroes.Add(manager.knight);
            if (manager.ranger != null) heroes.Add(manager.ranger);
            if (manager.mage != null) heroes.Add(manager.mage);
        }

        if (heroes.Count == 0) return;

        // --- backdrop ---
        GameObject bg = Stretched("DF_Background", canvas.transform);
        bg.transform.SetAsFirstSibling();
        Image bgImg = bg.AddComponent<Image>();
        bgImg.sprite = MenuStyleUtil.MakeGradientSprite(
            new Color(0.055f, 0.045f, 0.075f),
            new Color(0.020f, 0.016f, 0.028f));
        bgImg.raycastTarget = false;

        GameObject vig = Stretched("DF_Vignette", canvas.transform);
        vig.transform.SetSiblingIndex(1);
        Image vImg = vig.AddComponent<Image>();
        vImg.sprite = MenuStyleUtil.MakeVignetteSprite();
        vImg.raycastTarget = false;

        // --- hide the legacy hero buttons ---
        HideLegacy(canvas.transform, "KnightButton");
        HideLegacy(canvas.transform, "RangerButton");
        HideLegacy(canvas.transform, "MageButton");

        // --- title ---
        Transform titleT = MainMenuStyler.FindDeep(canvas.transform, "TitleText");
        if (titleT != null)
        {
            TextMeshProUGUI title = titleT.GetComponent<TextMeshProUGUI>();
            if (title != null)
            {
                title.text = "CHOOSE  YOUR  DOOMED";
                title.fontSize = 52;
                title.fontStyle = FontStyles.Bold;
                title.characterSpacing = 6f;
                title.alignment = TextAlignmentOptions.Center;
                title.enableVertexGradient = true;
                title.colorGradient = new VertexGradient(
                    new Color(0.98f, 0.82f, 0.45f), new Color(0.98f, 0.82f, 0.45f),
                    new Color(0.72f, 0.14f, 0.12f), new Color(0.72f, 0.14f, 0.12f));
            }
        }

        // --- card grid ---
        // Original scene only budgeted room for Title -> 3 small buttons ->
        // Start/Back, all crammed into a ~510px column. A single-row card
        // grid needs a real slot in that column, so everything below the
        // title is laid out explicitly here (grid, then name, then
        // description, then the existing Start/Back buttons) instead of
        // reusing the old cramped default positions - that mismatch was
        // exactly what caused the cards/text to overlap.
        GameObject gridGO = new GameObject("DF_HeroGrid", typeof(RectTransform));
        gridGO.transform.SetParent(canvas.transform, false);
        RectTransform gridRT = gridGO.GetComponent<RectTransform>();
        gridRT.anchorMin = new Vector2(0.5f, 0.5f);
        gridRT.anchorMax = new Vector2(0.5f, 0.5f);
        gridRT.sizeDelta = new Vector2(1300f, 140f);
        gridRT.anchoredPosition = new Vector2(0f, 100f);

        GridLayoutGroup grid = gridGO.AddComponent<GridLayoutGroup>();
        int columns = Mathf.Min(heroes.Count, 6);
        float cardW = Mathf.Min(200f, (1300f - (columns - 1) * 16f) / columns);
        grid.cellSize = new Vector2(cardW, 130f);
        grid.spacing = new Vector2(16f, 16f);
        grid.childAlignment = TextAnchor.MiddleCenter;

        HeroCardHighlighter highlighter = gridGO.AddComponent<HeroCardHighlighter>();

        foreach (HeroData hero in heroes)
        {
            if (hero == null) continue;
            CreateCard(hero, gridGO.transform, manager, highlighter);
        }

        // --- reposition name/description below the grid (was overlapping it) ---
        RepositionText(canvas.transform, "HeroNameText", new Vector2(0f, -5f), new Vector2(500f, 50f));
        RepositionText(canvas.transform, "HeroDescriptionText", new Vector2(0f, -70f), new Vector2(760f, 55f));

        // --- restyle bottom buttons + description panel ---
        RestyleButton(canvas.transform, "StartButton", "BEGIN  THE  RUN");
        RestyleButton(canvas.transform, "BackButton", "RETREAT");
        StyleText(canvas.transform, "HeroNameText", 30, new Color(0.98f, 0.82f, 0.45f), FontStyles.Bold);
        StyleText(canvas.transform, "HeroDescriptionText", 17, new Color(0.85f, 0.82f, 0.88f), FontStyles.Normal);
    }

    static void RepositionText(Transform root, string name, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        Transform t = MainMenuStyler.FindDeep(root, name);
        if (t == null) return;
        RectTransform rt = t.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = sizeDelta;
    }

    static void CreateCard(HeroData hero, Transform parent, HeroSelectionManager manager, HeroCardHighlighter highlighter)
    {
        GameObject card = new GameObject("HeroCard_" + hero.name, typeof(RectTransform));
        card.transform.SetParent(parent, false);

        Image img = card.AddComponent<Image>();
        img.color = new Color(0.10f, 0.085f, 0.13f, 0.95f);

        Button button = card.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.10f, 0.085f, 0.13f, 0.95f);
        colors.highlightedColor = new Color(0.20f, 0.13f, 0.18f, 1f);
        colors.pressedColor = new Color(0.30f, 0.11f, 0.11f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.1f;
        button.colors = colors;

        MenuStyleUtil.AddBorder(card.transform, new Color(0.55f, 0.42f, 0.24f, 0.45f));

        // Class color accent strip
        Color classColor = ClassColor(hero.attributeType);
        GameObject strip = new GameObject("ClassStrip", typeof(RectTransform));
        strip.transform.SetParent(card.transform, false);
        RectTransform stripRT = strip.GetComponent<RectTransform>();
        stripRT.anchorMin = new Vector2(0f, 1f);
        stripRT.anchorMax = new Vector2(1f, 1f);
        stripRT.pivot = new Vector2(0.5f, 1f);
        stripRT.sizeDelta = new Vector2(0f, 6f);
        stripRT.anchoredPosition = Vector2.zero;
        Image stripImg = strip.AddComponent<Image>();
        stripImg.color = classColor;
        stripImg.raycastTarget = false;

        // Three non-overlapping vertical bands, top to bottom: name, class,
        // passive. (Previous version's anchor math didn't actually produce
        // non-overlapping bands - this is just explicit min/max fractions.)
        AddCardText(card.transform, hero.heroName, 20, new Color(0.95f, 0.90f, 0.78f),
            FontStyles.Bold, 0.64f, 0.94f);

        AddCardText(card.transform, ClassLabel(hero.attributeType), 15, classColor,
            FontStyles.Normal, 0.38f, 0.60f);

        AddCardText(card.transform, PassiveLabel(hero), 14, new Color(0.72f, 0.66f, 0.78f),
            FontStyles.Italic, 0.06f, 0.34f);

        button.onClick.AddListener(() =>
        {
            manager.SelectHero(hero);
            highlighter.Highlight(img);
        });
    }

    // bandMin/bandMax are fractions of the card's height (0 = bottom, 1 = top).
    static void AddCardText(Transform parent, string text, float size, Color color,
        FontStyles style, float bandMin, float bandMax)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.04f, bandMin);
        rt.anchorMax = new Vector2(0.96f, bandMax);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableWordWrapping = true;
        tmp.raycastTarget = false;
    }

    static Color ClassColor(PlayerAttributes.HeroType type)
    {
        switch (type)
        {
            case PlayerAttributes.HeroType.StrengthHero: return new Color(0.85f, 0.30f, 0.22f);
            case PlayerAttributes.HeroType.AgilityHero: return new Color(0.35f, 0.80f, 0.45f);
            default: return new Color(0.45f, 0.55f, 0.95f);
        }
    }

    static string ClassLabel(PlayerAttributes.HeroType type)
    {
        switch (type)
        {
            case PlayerAttributes.HeroType.StrengthHero: return "STRENGTH";
            case PlayerAttributes.HeroType.AgilityHero: return "AGILITY";
            default: return "INTELLIGENCE";
        }
    }

    static string PassiveLabel(HeroData hero)
    {
        switch (hero.passiveType)
        {
            case HeroPassiveType.BonusArmor: return "+" + Mathf.RoundToInt(hero.passiveValue) + " Armor";
            case HeroPassiveType.BonusMoveSpeed: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% Move Speed";
            case HeroPassiveType.BonusProjectileSpeed: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% Projectile Speed";
            case HeroPassiveType.BonusSpellAmplification: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% Spell Amp";
            case HeroPassiveType.BonusAttackSpeed: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% Attack Speed";
            case HeroPassiveType.BonusGoldGain: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% Gold Gain";
            case HeroPassiveType.BonusXPGain: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% XP Gain";
            case HeroPassiveType.Lifesteal: return Mathf.RoundToInt(hero.passiveValue * 100f) + "% Lifesteal";
            case HeroPassiveType.BonusCritChance: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% Crit Chance";
            case HeroPassiveType.BonusHPRegen: return "+" + hero.passiveValue.ToString("0.#") + " HP/s Regen";
            case HeroPassiveType.BonusEvasion: return "+" + Mathf.RoundToInt(hero.passiveValue * 100f) + "% Evasion";
            default: return "No passive";
        }
    }

    static void HideLegacy(Transform root, string name)
    {
        Transform t = MainMenuStyler.FindDeep(root, name);
        if (t != null) t.gameObject.SetActive(false);
    }

    static void RestyleButton(Transform root, string name, string label)
    {
        Transform t = MainMenuStyler.FindDeep(root, name);
        if (t == null) return;

        Image img = t.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.color = new Color(0.10f, 0.085f, 0.13f, 0.95f);
        }

        Button b = t.GetComponent<Button>();
        if (b != null)
        {
            ColorBlock colors = b.colors;
            colors.normalColor = new Color(0.10f, 0.085f, 0.13f, 0.95f);
            colors.highlightedColor = new Color(0.24f, 0.12f, 0.14f, 1f);
            colors.pressedColor = new Color(0.32f, 0.10f, 0.10f, 1f);
            colors.selectedColor = colors.highlightedColor;
            b.colors = colors;
        }

        MenuStyleUtil.AddBorder(t, new Color(0.55f, 0.42f, 0.24f, 0.55f));

        TextMeshProUGUI tmp = t.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = label;
            tmp.color = new Color(0.92f, 0.86f, 0.72f);
            tmp.fontStyle = FontStyles.Bold;
            tmp.characterSpacing = 3f;
        }
        else
        {
            Text uiText = t.GetComponentInChildren<Text>();
            if (uiText != null) uiText.text = label;
        }
    }

    static void StyleText(Transform root, string name, float size, Color color, FontStyles style)
    {
        Transform t = MainMenuStyler.FindDeep(root, name);
        if (t == null) return;
        TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
        if (tmp == null) return;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.fontStyle = style;
    }

    static GameObject Stretched(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go;
    }
}

// Tracks which hero card is selected and tints it.
public class HeroCardHighlighter : MonoBehaviour
{
    private Image current;
    private static readonly Color SelectedColor = new Color(0.30f, 0.16f, 0.10f, 1f);
    private static readonly Color NormalColor = new Color(0.10f, 0.085f, 0.13f, 0.95f);

    public void Highlight(Image card)
    {
        if (current != null) current.color = NormalColor;
        current = card;
        if (current != null) current.color = SelectedColor;
    }
}
