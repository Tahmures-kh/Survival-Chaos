using UnityEngine;

public class LevelUpMenu : MonoBehaviour
{
    [Header("Shop Panel")]
    public GameObject panel; // Assign LevelUpShopPanel here
    public ShopManager shopManager;

    [Header("Old References - Safe To Leave Assigned")]
    public UpgradeManager upgradeManager;
    public HeroManager heroManager;

    private WaveDirector activeWaveDirector;

    void Start()
    {
        if (shopManager == null)
            shopManager = FindObjectOfType<ShopManager>();

        if (panel != null)
            panel.SetActive(false);
    }

    // Kept for old button/event compatibility.
    public void ShowMenu()
    {
        ShowShopOnly();
    }

    // Kept for old button/event compatibility.
    public void ShowLevelUp()
    {
        ShowShopOnly();
    }

    public void ShowWaveShop(WaveDirector waveDirector)
    {
        activeWaveDirector = waveDirector;
        ShowShopOnly();
    }

    public void ShowShopOnly()
    {
        if (panel == null)
        {
            Debug.LogWarning("LevelUpMenu panel is missing. Assign LevelUpShopPanel to the Panel field.");
            return;
        }

        if (shopManager == null)
            shopManager = FindObjectOfType<ShopManager>();

        if (shopManager != null)
        {
            shopManager.GenerateGoldOffers();
            shopManager.RefreshUI();
        }

        panel.SetActive(true);
        Time.timeScale = 0f;

        Debug.Log("Wave shop opened.");
    }

    public void ContinueGame()
    {
        CloseShop();
    }

    public void CloseShop()
    {
        if (panel != null)
            panel.SetActive(false);

        Time.timeScale = 1f;

        if (activeWaveDirector != null)
        {
            WaveDirector director = activeWaveDirector;
            activeWaveDirector = null;
            director.StartNextWave();
        }
        else if (RunManager.Instance != null && RunManager.Instance.currentState == RunState.Shopping)
        {
            RunManager.Instance.ExitShopPhase();
        }
    }
}
