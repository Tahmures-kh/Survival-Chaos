using UnityEngine;
using TMPro;

public class DamageText : MonoBehaviour
{
    [Header("Motion")]
    public float moveSpeed = 2f;

    [Header("Lifetime")]
    public float lifeTime = 0.75f;
    public bool fadeOut = true;

    private TMP_Text[] textComponents;
    private Color[] originalColors;
    private float age = 0f;
    private bool initialized = false;

    void Awake()
    {
        CacheTextComponents();
    }

    void OnEnable()
    {
        age = 0f;
        initialized = true;
        RestoreOriginalColors();
    }

    void Update()
    {
        // IMPORTANT:
        // Damage numbers must keep aging even when Time.timeScale = 0.
        // The shop pauses the run, and old damage numbers were staying forever because
        // Destroy(gameObject, lifeTime) and Time.deltaTime both pause with timeScale.
        float dt = Time.unscaledDeltaTime;
        age += dt;

        transform.position += Vector3.up * moveSpeed * dt;

        if (fadeOut)
            ApplyFade();

        if (age >= Mathf.Max(0.05f, lifeTime))
            Destroy(gameObject);
    }

    void CacheTextComponents()
    {
        textComponents = GetComponentsInChildren<TMP_Text>(true);
        originalColors = new Color[textComponents.Length];

        for (int i = 0; i < textComponents.Length; i++)
        {
            if (textComponents[i] != null)
                originalColors[i] = textComponents[i].color;
        }
    }

    void RestoreOriginalColors()
    {
        if (textComponents == null || textComponents.Length == 0)
            CacheTextComponents();

        for (int i = 0; i < textComponents.Length; i++)
        {
            if (textComponents[i] == null) continue;
            if (originalColors != null && originalColors.Length > i)
                textComponents[i].color = originalColors[i];
        }
    }

    void ApplyFade()
    {
        if (textComponents == null || textComponents.Length == 0)
            return;

        float alpha = Mathf.Clamp01(1f - age / Mathf.Max(0.05f, lifeTime));

        for (int i = 0; i < textComponents.Length; i++)
        {
            if (textComponents[i] == null) continue;

            Color color = originalColors != null && originalColors.Length > i
                ? originalColors[i]
                : textComponents[i].color;

            color.a *= alpha;
            textComponents[i].color = color;
        }
    }

    public void SetDamage(int damage)
    {
        SetText(Mathf.Max(0, damage).ToString());
    }

    public void SetDamage(int damage, bool isCritical)
    {
        SetText(isCritical ? "CRIT " + Mathf.Max(0, damage).ToString() : Mathf.Max(0, damage).ToString());

        if (isCritical)
            SetColor(new Color(1f, 0.18f, 0.12f, 1f));
    }

    public void SetColor(Color color)
    {
        if (textComponents == null || textComponents.Length == 0)
            CacheTextComponents();

        for (int i = 0; i < textComponents.Length; i++)
        {
            if (textComponents[i] == null) continue;
            textComponents[i].color = color;
        }

        originalColors = new Color[textComponents.Length];
        for (int i = 0; i < textComponents.Length; i++)
        {
            if (textComponents[i] != null)
                originalColors[i] = textComponents[i].color;
        }
    }

    public void SetText(string value)
    {
        if (textComponents == null || textComponents.Length == 0)
            CacheTextComponents();

        if (textComponents == null || textComponents.Length == 0)
        {
            Debug.LogWarning("DamageText has no TMP_Text or TextMeshProUGUI component.");
            return;
        }

        for (int i = 0; i < textComponents.Length; i++)
        {
            if (textComponents[i] != null)
                textComponents[i].text = value;
        }
    }
}
