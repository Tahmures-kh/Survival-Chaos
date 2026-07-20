using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI fragmentsText;

    void Start()
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        if (PlayerProfile.Instance == null)
        {
            Debug.LogWarning("PlayerProfile missing.");
            return;
        }

        if (coinsText != null)
            coinsText.text = "Coins: " + PlayerProfile.Instance.coins;

        if (fragmentsText != null)
            fragmentsText.text = "Fragments: " + PlayerProfile.Instance.fragments;
    }

    public void PlayGame()
    {
        Debug.Log("Play button clicked. Loading HeroSelection...");
        SceneManager.LoadScene("HeroSelection");
    }
        public void OpenHeroesMenu()
    {
        Debug.Log("Heroes button clicked. Loading HeroSelection...");
        SceneManager.LoadScene("HeroSelection");
    }

    public void ExitGame()
    {
        Debug.Log("Exit button clicked.");
        Application.Quit();
    }
}