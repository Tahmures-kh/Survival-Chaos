using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Dark fantasy restyle for the Main Menu scene. Runs automatically when the
// MainMenu scene loads - no scene editing or prefab wiring required.
// Builds: layered dark background with vignette, ember particles, styled
// title with crimson-gold gradient, styled buttons, and a fade-in.
public static class MainMenuStyler
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Cover the case where MainMenu is the very first scene
        // (sceneLoaded has already fired for it).
        if (SceneManager.GetActiveScene().name == "MainMenu")
            Apply();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
            Apply();
    }

    static void Apply()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null) return;
        if (canvas.transform.Find("DF_Background") != null) return; // already styled

        BuildBackground(canvas);
        StyleTitle(canvas);
        StyleButtons(canvas);
        StyleCurrency(canvas);
        AddFooter(canvas);
        AddFadeIn(canvas);
    }

    // ---------- background ----------

    static void BuildBackground(Canvas canvas)
    {
        GameObject bg = CreateStretched("DF_Background", canvas.transform);
        bg.transform.SetAsFirstSibling();
        Image img = bg.AddComponent<Image>();
        img.sprite = MenuStyleUtil.MakeGradientSprite(
            new Color(0.055f, 0.045f, 0.075f),   // deep violet-black top
            new Color(0.020f, 0.016f, 0.028f));  // near black bottom
        img.raycastTarget = false;

        GameObject vig = CreateStretched("DF_Vignette", canvas.transform);
        vig.transform.SetSiblingIndex(1);
        Image vimg = vig.AddComponent<Image>();
        vimg.sprite = MenuStyleUtil.MakeVignetteSprite();
        vimg.raycastTarget = false;

        GameObject embers = CreateStretched("DF_Embers", canvas.transform);
        embers.transform.SetSiblingIndex(2);
        EmberField field = embers.AddComponent<EmberField>();
        field.emberColor = new Color(1f, 0.45f, 0.15f, 0.8f);
        field.count = 26;
    }

    // ---------- title ----------

    static void StyleTitle(Canvas canvas)
    {
        TextMeshProUGUI title = FindText(canvas, "TitleText");
        if (title == null) return;

        // Original box was 450x80 - far too narrow for "SURVIVOR CHAOS" at
        // any readable size, so it word-wrapped to 3 lines and the overflow
        // bled straight through the currency text below it. Widen the box,
        // force a single line, and let TMP autosize down to fit instead.
        RectTransform titleRT = title.GetComponent<RectTransform>();
        titleRT.sizeDelta = new Vector2(1500f, 110f);
        titleRT.anchoredPosition = new Vector2(0f, 220f);

        title.text = "SURVIVOR CHAOS";
        title.enableWordWrapping = false;
        title.enableAutoSizing = true;
        title.fontSizeMin = 36;
        title.fontSizeMax = 84;
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 4f;
        title.alignment = TextAlignmentOptions.Center;
        title.enableVertexGradient = true;
        title.colorGradient = new VertexGradient(
            new Color(0.98f, 0.82f, 0.45f),  // pale gold top
            new Color(0.98f, 0.82f, 0.45f),
            new Color(0.72f, 0.14f, 0.12f),  // dried-blood red bottom
            new Color(0.72f, 0.14f, 0.12f));

        Shadow shadow = title.gameObject.GetComponent<Shadow>();
        if (shadow == null) shadow = title.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(4f, -4f);

        // Anchored to the canvas directly (not as a child of the title) so
        // it doesn't move if the title's box ever changes again.
        GameObject sub = new GameObject("DF_Subtitle", typeof(RectTransform));
        sub.transform.SetParent(canvas.transform, false);
        RectTransform rt = sub.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(700f, 26f);
        rt.anchoredPosition = new Vector2(0f, 148f);
        TextMeshProUGUI subText = sub.AddComponent<TextMeshProUGUI>();
        subText.text = "- the cults are waiting -";
        subText.fontSize = 22;
        subText.fontStyle = FontStyles.Italic;
        subText.alignment = TextAlignmentOptions.Center;
        subText.color = new Color(0.62f, 0.55f, 0.68f, 0.9f);
    }

    // ---------- buttons ----------

    static void StyleButtons(Canvas canvas)
    {
        string[] names = { "PlayButton", "HeroesButton", "ExitButton" };
        string[] labels = { "ENTER  THE  CHAOS", "HEROES", "ABANDON" };

        for (int i = 0; i < names.Length; i++)
        {
            Transform t = FindDeep(canvas.transform, names[i]);
            if (t == null) continue;

            Button button = t.GetComponent<Button>();
            Image img = t.GetComponent<Image>();

            if (img != null)
            {
                img.sprite = null;
                img.color = new Color(0.10f, 0.085f, 0.13f, 0.95f);
            }

            if (button != null)
            {
                ColorBlock colors = button.colors;
                colors.normalColor = new Color(0.10f, 0.085f, 0.13f, 0.95f);
                colors.highlightedColor = new Color(0.24f, 0.12f, 0.14f, 1f);
                colors.pressedColor = new Color(0.32f, 0.10f, 0.10f, 1f);
                colors.selectedColor = colors.highlightedColor;
                colors.fadeDuration = 0.12f;
                button.colors = colors;
                button.transition = Selectable.Transition.ColorTint;
            }

            MenuStyleUtil.AddBorder(t, new Color(0.55f, 0.42f, 0.24f, 0.55f));

            TextMeshProUGUI label = t.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = labels[i];
                label.fontSize = i == 0 ? 30 : 24;
                label.characterSpacing = 4f;
                label.color = new Color(0.92f, 0.86f, 0.72f);
                label.fontStyle = FontStyles.Bold;
            }
            else
            {
                Text uiText = t.GetComponentInChildren<Text>();
                if (uiText != null)
                {
                    uiText.text = labels[i];
                    uiText.color = new Color(0.92f, 0.86f, 0.72f);
                }
            }
        }
    }

    // ---------- currency + footer ----------

    static void StyleCurrency(Canvas canvas)
    {
        TextMeshProUGUI coins = FindText(canvas, "CoinsText");
        TextMeshProUGUI fragments = FindText(canvas, "FragmentsText");

        if (coins != null) coins.color = new Color(0.98f, 0.82f, 0.45f);
        if (fragments != null) fragments.color = new Color(0.65f, 0.45f, 0.95f);
    }

    static void AddFooter(Canvas canvas)
    {
        GameObject footer = new GameObject("DF_Footer", typeof(RectTransform));
        footer.transform.SetParent(canvas.transform, false);
        RectTransform rt = footer.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.sizeDelta = new Vector2(600f, 30f);
        rt.anchoredPosition = new Vector2(0f, 18f);
        TextMeshProUGUI text = footer.AddComponent<TextMeshProUGUI>();
        text.text = "v0.9  |  a dark fantasy survival";
        text.fontSize = 16;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 1f, 1f, 0.28f);
    }

    static void AddFadeIn(Canvas canvas)
    {
        CanvasGroup group = canvas.GetComponent<CanvasGroup>();
        if (group == null) group = canvas.gameObject.AddComponent<CanvasGroup>();
        canvas.gameObject.AddComponent<MenuFadeIn>().group = group;
    }

    // ---------- utilities ----------

    static GameObject CreateStretched(string name, Transform parent)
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

    static TextMeshProUGUI FindText(Canvas canvas, string name)
    {
        Transform t = FindDeep(canvas.transform, name);
        return t != null ? t.GetComponent<TextMeshProUGUI>() : null;
    }

    public static Transform FindDeep(Transform root, string name)
    {
        if (root.name.TrimEnd() == name) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindDeep(root.GetChild(i), name);
            if (found != null) return found;
        }
        return null;
    }
}

// Shared procedural-sprite + border helpers for menu styling.
public static class MenuStyleUtil
{
    public static Sprite MakeGradientSprite(Color top, Color bottom)
    {
        Texture2D tex = new Texture2D(4, 128, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < 128; y++)
        {
            Color c = Color.Lerp(bottom, top, y / 127f);
            for (int x = 0; x < 4; x++) tex.SetPixel(x, y, c);
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 128), new Vector2(0.5f, 0.5f));
    }

    public static Sprite MakeVignetteSprite()
    {
        int s = 128;
        Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Vector2 center = new Vector2(s / 2f, s / 2f);
        float maxDist = s * 0.62f;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center) / maxDist;
                float a = Mathf.Clamp01((d - 0.55f) / 0.45f) * 0.75f;
                tex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
    }

    public static Sprite MakeSoftDot()
    {
        int s = 32;
        Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        Vector2 c = new Vector2(s / 2f, s / 2f);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c) / (s / 2f);
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
    }

    public static void AddBorder(Transform target, Color color)
    {
        if (target.Find("DF_Border") != null) return;
        GameObject border = new GameObject("DF_Border", typeof(RectTransform));
        border.transform.SetParent(target, false);
        border.transform.SetAsFirstSibling();
        RectTransform rt = border.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(-3f, -3f);
        rt.offsetMax = new Vector2(3f, 3f);
        Image img = border.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }
}

// Slowly rising ember motes rendered as UI images.
public class EmberField : MonoBehaviour
{
    public int count = 24;
    public Color emberColor = new Color(1f, 0.45f, 0.15f, 0.8f);

    private RectTransform[] embers;
    private float[] speeds;
    private float[] drifts;
    private float[] phases;
    private RectTransform area;

    void Start()
    {
        area = GetComponent<RectTransform>();
        embers = new RectTransform[count];
        speeds = new float[count];
        drifts = new float[count];
        phases = new float[count];

        Sprite dot = MenuStyleUtil.MakeSoftDot();

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Ember_" + i, typeof(RectTransform));
            go.transform.SetParent(transform, false);
            Image img = go.AddComponent<Image>();
            img.sprite = dot;
            float shade = Random.Range(0.6f, 1f);
            img.color = new Color(emberColor.r * shade, emberColor.g * shade, emberColor.b * shade,
                emberColor.a * Random.Range(0.25f, 0.8f));
            img.raycastTarget = false;

            RectTransform rt = go.GetComponent<RectTransform>();
            float size = Random.Range(3f, 9f);
            rt.sizeDelta = new Vector2(size, size);

            embers[i] = rt;
            ResetEmber(i, true);
        }
    }

    void ResetEmber(int i, bool randomHeight)
    {
        Rect r = area.rect;
        float x = Random.Range(-r.width / 2f, r.width / 2f);
        float y = randomHeight
            ? Random.Range(-r.height / 2f, r.height / 2f)
            : -r.height / 2f - 10f;
        embers[i].anchoredPosition = new Vector2(x, y);
        speeds[i] = Random.Range(14f, 45f);
        drifts[i] = Random.Range(8f, 26f);
        phases[i] = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        if (embers == null || area == null) return;
        float halfH = area.rect.height / 2f;

        for (int i = 0; i < count; i++)
        {
            if (embers[i] == null) continue;
            Vector2 p = embers[i].anchoredPosition;
            p.y += speeds[i] * Time.unscaledDeltaTime;
            p.x += Mathf.Sin(Time.unscaledTime * 0.7f + phases[i]) * drifts[i] * Time.unscaledDeltaTime;
            embers[i].anchoredPosition = p;

            if (p.y > halfH + 12f)
                ResetEmber(i, false);
        }
    }
}

// Simple unscaled-time fade-in for menu canvases.
public class MenuFadeIn : MonoBehaviour
{
    public CanvasGroup group;
    public float duration = 0.8f;
    private float t;

    void Start()
    {
        if (group != null) group.alpha = 0f;
    }

    void Update()
    {
        if (group == null) { Destroy(this); return; }
        t += Time.unscaledDeltaTime;
        group.alpha = Mathf.Clamp01(t / duration);
        if (t >= duration) Destroy(this);
    }
}
