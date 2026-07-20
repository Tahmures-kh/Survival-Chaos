using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreenUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI detailText;

    void Start()
    {
        SetupPanel();

        if (panel != null)
            panel.SetActive(false);
    }

    void SetupPanel()
    {
        if (panel == null) return;

        RectTransform rect = panel.GetComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;

        Image img = panel.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.type = Image.Type.Simple;
            img.color = new Color(0f, 0f, 0f, 1f);
        }
    }

    public void ShowVictory(int coins, int fragments)
    {
        SetupPanel();

        panel.SetActive(true);
        titleText.text = "VICTORY";
        detailText.text =
            "You defeated the Final Boss!" +
            "\n\nCoins: +" + coins +
            "\nFragments: +" + fragments +
            "\n";

        Time.timeScale = 0f;
    }

    public void ShowDefeat(int coins, int fragments)
    {
        SetupPanel();

        panel.SetActive(true);
        titleText.text = "DEFEAT";
        detailText.text =
            "You died." +
            "\n\nCoins: +" + coins +
            "\nFragments: +" + fragments;

        Time.timeScale = 0f;
    }

    public void ContinueToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}