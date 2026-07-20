using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCardUI : MonoBehaviour
{
    [Header("Main")]
    public Button button;
    public Image background;
    public Outline outline;

    [Header("Optional Card Frames")]
    public Sprite commonFrame;
    public Sprite rareFrame;
    public Sprite epicFrame;

    [Header("Texts")]
    public TextMeshProUGUI categoryText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI valueText;
    public TextMeshProUGUI rarityText;

    private UpgradeData upgrade;

    public void Setup(
        UpgradeData newUpgrade,
        string category,
        Color cardColor,
        Color themeBorderColor,
        Color highlightColor,
        System.Action<UpgradeData> onClick
    )
    {
        upgrade = newUpgrade;

        Color rarityColor = GetRarityColor(upgrade);
        Color rarityBackground = GetRarityBackgroundColor(upgrade, cardColor);

        if (background != null)
        {
            background.color = rarityBackground;
            background.sprite = GetRaritySprite(upgrade);
            background.type = Image.Type.Sliced;
        }

        if (outline != null)
        {
            outline.effectColor = rarityColor;
            outline.effectDistance = GetRarityOutlineSize(upgrade);
        }

        if (categoryText != null)
        {
            categoryText.text = category;
            categoryText.color = themeBorderColor;
            categoryText.raycastTarget = false;
        }

        if (nameText != null)
        {
            nameText.text = upgrade != null
                ? upgrade.upgradeName.ToUpper()
                : "EMPTY";

            nameText.color = Color.white;
            nameText.raycastTarget = false;
        }

        if (descriptionText != null)
        {
            descriptionText.text = upgrade != null
                ? upgrade.description
                : "";

            descriptionText.color = new Color(0.88f, 0.88f, 0.88f, 1f);
            descriptionText.raycastTarget = false;
        }

        if (valueText != null)
        {
            valueText.text = upgrade != null
                ? GetValueText(upgrade)
                : "";

            valueText.color = rarityColor;
            valueText.raycastTarget = false;
        }

        if (rarityText != null)
        {
            rarityText.text = upgrade != null
                ? upgrade.rarity.ToString().ToUpper()
                : "";

            rarityText.color = rarityColor;
            rarityText.raycastTarget = false;
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();

            button.onClick.AddListener(() =>
            {
                onClick?.Invoke(upgrade);
            });

            button.targetGraphic = background;

            if (background != null)
                background.raycastTarget = true;

            button.interactable = true;
            button.transition = Selectable.Transition.ColorTint;
            button.navigation = new Navigation
            {
                mode = Navigation.Mode.None
            };

            ColorBlock colors = button.colors;

            colors.normalColor = Color.white;
            colors.highlightedColor = highlightColor;
            colors.pressedColor = rarityColor;
            colors.selectedColor = highlightColor;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;

            button.colors = colors;
        }
    }

    string GetValueText(UpgradeData upgrade)
    {
        if (upgrade == null)
            return "";

        float value = upgrade.GetFinalValue();

        switch (upgrade.statType)
        {
            case UpgradeStatType.STR:
                return "+" + Mathf.RoundToInt(value) + " STR";

            case UpgradeStatType.AGI:
                return "+" + Mathf.RoundToInt(value) + " AGI";

            case UpgradeStatType.INT:
                return "+" + Mathf.RoundToInt(value) + " INT";

            case UpgradeStatType.MaxHealth:
                return "+" + Mathf.RoundToInt(value) + " HP";

            case UpgradeStatType.Armor:
                return "+" + Mathf.RoundToInt(value) + " Armor";

            case UpgradeStatType.MagicResist:
                return "+" + Mathf.RoundToInt(value) + " MR";

            case UpgradeStatType.MoveSpeed:
                return "+" + value.ToString("0.0") + " Speed";

            case UpgradeStatType.Damage:
                return "+" + Mathf.RoundToInt(value * 100f) + "% Damage";

            case UpgradeStatType.AttackSpeed:
                return "+" + Mathf.RoundToInt(value * 100f) + "% Attack Speed";

            case UpgradeStatType.CooldownReduction:
                return "-" + Mathf.RoundToInt(value * 100f) + "% Cooldown";

            case UpgradeStatType.AOEDamage:
                return "+" + Mathf.RoundToInt(value * 100f) + "% AOE";

            case UpgradeStatType.XPGain:
                return "+" + Mathf.RoundToInt(value * 100f) + "% XP";


            default:
                return "+" + value;
        }
    }

    Sprite GetRaritySprite(UpgradeData upgrade)
    {
        if (upgrade == null)
            return commonFrame;

        switch (upgrade.rarity)
        {
            case WeaponRarity.Common:
                return commonFrame;

            case WeaponRarity.Rare:
                return rareFrame;

            case WeaponRarity.Epic:
                return epicFrame;

            default:
                return commonFrame;
        }
    }

    Color GetRarityColor(UpgradeData upgrade)
    {
        if (upgrade == null)
            return Color.gray;

        switch (upgrade.rarity)
        {
            case WeaponRarity.Common:
                return new Color(0.75f, 0.75f, 0.75f, 1f);

            case WeaponRarity.Rare:
                return new Color(0.25f, 0.55f, 1f, 1f);

            case WeaponRarity.Epic:
                return new Color(0.85f, 0.25f, 1f, 1f);

            default:
                return Color.white;
        }
    }

    Color GetRarityBackgroundColor(UpgradeData upgrade, Color defaultColor)
    {
        if (upgrade == null)
            return defaultColor;

        switch (upgrade.rarity)
        {
            case WeaponRarity.Common:
                return new Color(0.06f, 0.07f, 0.10f, 1f);

            case WeaponRarity.Rare:
                return new Color(0.02f, 0.11f, 0.35f, 1f);

            case WeaponRarity.Epic:
                return new Color(0.18f, 0.03f, 0.32f, 1f);

            default:
                return defaultColor;
        }
    }

    Vector2 GetRarityOutlineSize(UpgradeData upgrade)
    {
        if (upgrade == null)
            return new Vector2(3, 3);

        switch (upgrade.rarity)
        {
            case WeaponRarity.Common:
                return new Vector2(3, 3);

            case WeaponRarity.Rare:
                return new Vector2(5, 5);

            case WeaponRarity.Epic:
                return new Vector2(7, 7);

            default:
                return new Vector2(3, 3);
        }
    }
}