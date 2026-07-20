using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class HeroSelectionManager : MonoBehaviour
{
    public HeroData knight;
    public HeroData ranger;
    public HeroData mage;

    public TextMeshProUGUI heroNameText;
    public TextMeshProUGUI heroDescriptionText;

    public Button startButton;

    public Image knightImage;
    public Image rangerImage;
    public Image mageImage;

    private HeroData selectedHero;

    void Start()
    {
        if (HeroSelectionStorage.SelectedHero != null)
        {
            SelectHero(HeroSelectionStorage.SelectedHero);
        }
        else
        {
            if (startButton != null)
                startButton.interactable = false;

            ResetButtonColors();
        }
    }

    public void SelectHero(HeroData hero)
    {
        if (hero == null) return;

        selectedHero = hero;

        heroNameText.text = hero.heroName;
        heroDescriptionText.text = hero.description;

        if (startButton != null)
            startButton.interactable = true;

        ResetButtonColors();

        if (hero == knight && knightImage != null)
            knightImage.color = Color.green;

        if (hero == ranger && rangerImage != null)
            rangerImage.color = Color.green;

        if (hero == mage && mageImage != null)
            mageImage.color = Color.green;
    }

    void ResetButtonColors()
    {
        if (knightImage != null)
            knightImage.color = Color.white;

        if (rangerImage != null)
            rangerImage.color = Color.white;

        if (mageImage != null)
            mageImage.color = Color.white;
    }

    public void StartGame()
    {
        if (selectedHero == null)
        {
            Debug.LogWarning("No hero selected.");
            return;
        }

        HeroSelectionStorage.SelectedHero = selectedHero;

        SceneManager.LoadScene("SampleScene");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}