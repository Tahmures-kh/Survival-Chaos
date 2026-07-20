using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject bossBarPanel;
    public TextMeshProUGUI bossNameText;
    public Slider bossHealthSlider;
    public Image fillImage;

    [Header("Colors")]
    public Color highHealthColor = Color.green;
    public Color midHealthColor = Color.yellow;
    public Color lowHealthColor = Color.red;

    private EnemyHealth bossHealth;

    void Start()
    {
        HideBossBar();
    }

    void Update()
    {
        // Do not show the final boss bar during normal waves or shop.
        // The previous package accidentally allowed the scene boss bar to stay visible.
        if (RunManager.Instance == null || RunManager.Instance.currentState != RunState.FinalBossActive)
        {
            bossHealth = null;
            HideBossBar();
            return;
        }

        if (bossHealth == null)
        {
            TryFindBoss();
            return;
        }

        UpdateBossBar();
    }

    void TryFindBoss()
    {
        FinalBoss boss = FindObjectOfType<FinalBoss>();

        if (boss == null)
            return;

        bossHealth = boss.GetComponent<EnemyHealth>();

        if (bossHealth == null)
            return;

        ShowBossBar();
    }

    void ShowBossBar()
    {
        if (bossBarPanel != null)
            bossBarPanel.SetActive(true);

        if (bossNameText != null)
            bossNameText.text = "GRUK THE FALLEN CHIEF";

        if (bossHealthSlider != null)
        {
            bossHealthSlider.maxValue = bossHealth.maxHealth;
            bossHealthSlider.value = bossHealth.currentHealth;
        }

        UpdateBarColor();
    }

    void UpdateBossBar()
    {
        if (bossHealth == null || bossHealthSlider == null)
            return;

        bossHealthSlider.maxValue = bossHealth.maxHealth;
        bossHealthSlider.value = bossHealth.currentHealth;

        UpdateBarColor();

        if (bossHealth.currentHealth <= 0)
            HideBossBar();
    }

    void UpdateBarColor()
    {
        if (fillImage == null || bossHealth == null)
            return;

        float healthPercent = (float)bossHealth.currentHealth / bossHealth.maxHealth;

        if (healthPercent > 0.5f)
            fillImage.color = highHealthColor;
        else if (healthPercent > 0.25f)
            fillImage.color = midHealthColor;
        else
            fillImage.color = lowHealthColor;
    }

    void HideBossBar()
    {
        if (bossBarPanel != null)
            bossBarPanel.SetActive(false);
    }
}