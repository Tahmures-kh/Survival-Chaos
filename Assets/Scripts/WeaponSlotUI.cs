using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponSlotUI : MonoBehaviour
{
    public Button button;
    public Image backgroundImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI rarityText;
    public TextMeshProUGUI lockText;

    private EquippedWeapon weapon;
    private System.Action<EquippedWeapon, WeaponSlotUI> onClick;

    void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (backgroundImage == null)
            backgroundImage = GetComponent<Image>();
    }

    public void Setup(EquippedWeapon newWeapon, System.Action<EquippedWeapon, WeaponSlotUI> clickAction)
    {
        weapon = newWeapon;
        onClick = clickAction;

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClicked);
        }

        Refresh();
    }

    void OnClicked()
    {
        if (weapon == null || weapon.weaponData == null)
            return;

        onClick?.Invoke(weapon, this);
    }

    void Refresh()
    {
        if (weapon == null || weapon.weaponData == null)
        {
            if (nameText != null)
                nameText.text = "Empty";

            if (rarityText != null)
                rarityText.text = "";

            if (lockText != null)
                lockText.text = "";

            SetSelected(false);
            return;
        }

        if (nameText != null)
            nameText.text = weapon.weaponData.weaponName;

        if (rarityText != null)
            rarityText.text = weapon.weaponData.weaponTier.ToString();

        if (lockText != null)
            lockText.text = weapon.isLocked ? "LOCK" : "";
    }

    public void SetSelected(bool selected)
    {
        if (backgroundImage == null) return;

        backgroundImage.color = selected
            ? new Color(1f, 0.85f, 0.25f)
            : new Color(0.17f, 0.17f, 0.17f);
    }
}