using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class WeaponInventoryUI : MonoBehaviour
{
    [Header("References")]
    public WeaponInventory weaponInventory;

    [Header("Main Panel")]
    public GameObject panel;

    [Header("Slot Parents")]
    public Transform activeSlotParent;
    public Transform backpackSlotParent;

    [Header("Slot Prefab")]
    public WeaponSlotUI slotPrefab;

    [Header("Selected Weapon")]
    public TextMeshProUGUI selectedWeaponText;

    [Header("Action Buttons")]
    public Button equipSendButton;
    public Button mergeButton;
    public Button lockButton;
    public Button dropButton;
    public Button detailsButton;

    // Shard-upgrade sink (see WeaponInventory.TryShardUpgradeWeapon). If left
    // unassigned in the inspector, one is cloned from mergeButton at runtime
    // so this works without any scene/prefab editing.
    [Header("Shard Upgrade (auto-created if empty)")]
    public Button shardUpgradeButton;
    public TextMeshProUGUI shardUpgradeButtonText;

    [Header("Action Button Texts")]
    public TextMeshProUGUI equipSendButtonText;
    public TextMeshProUGUI lockButtonText;

    [Header("Details Popup")]
    public GameObject detailsPanel;
    public TextMeshProUGUI detailsNameText;
    public TextMeshProUGUI detailsRarityText;
    public TextMeshProUGUI detailsTypeText;
    public TextMeshProUGUI detailsDamageText;
    public TextMeshProUGUI detailsDescriptionText;
    public Button detailsCloseButton;

    private EquippedWeapon selectedWeapon;
    private WeaponSlotUI selectedSlot;
    private bool selectedFromActive;
    private bool isOpen = false;

    private List<WeaponSlotUI> spawnedSlots = new List<WeaponSlotUI>();

    void Start()
    {
        if (weaponInventory == null)
            weaponInventory = FindObjectOfType<WeaponInventory>();

        if (panel != null)
            panel.SetActive(false);

        if (detailsPanel != null)
            detailsPanel.SetActive(false);

        EnsureShardUpgradeButton();
        SetupButtons();
        ClearSelection();
    }

    // Clones the merge button's look/position (offset below it) so a
    // shard-upgrade option exists even in scenes that were never wired
    // for it in the inspector.
    void EnsureShardUpgradeButton()
    {
        if (shardUpgradeButton != null) return;
        if (mergeButton == null) return;

        GameObject clone = Instantiate(mergeButton.gameObject, mergeButton.transform.parent);
        clone.name = "ShardUpgradeButton";

        RectTransform sourceRT = mergeButton.GetComponent<RectTransform>();
        RectTransform cloneRT = clone.GetComponent<RectTransform>();
        if (sourceRT != null && cloneRT != null)
            cloneRT.anchoredPosition = sourceRT.anchoredPosition + new Vector2(0f, -60f);

        shardUpgradeButton = clone.GetComponent<Button>();
        shardUpgradeButtonText = clone.GetComponentInChildren<TextMeshProUGUI>();

        Image img = clone.GetComponent<Image>();
        if (img != null) img.color = new Color(0.45f, 0.25f, 0.65f, 0.95f); // distinct purple = shards
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
            TogglePanel();
    }

    void SetupButtons()
    {
        if (equipSendButton != null)
        {
            equipSendButton.onClick.RemoveAllListeners();
            equipSendButton.onClick.AddListener(OnEquipSendClicked);
        }

        if (mergeButton != null)
        {
            mergeButton.onClick.RemoveAllListeners();
            mergeButton.onClick.AddListener(OnMergeClicked);
        }

        if (shardUpgradeButton != null)
        {
            shardUpgradeButton.onClick.RemoveAllListeners();
            shardUpgradeButton.onClick.AddListener(OnShardUpgradeClicked);
        }

        if (lockButton != null)
        {
            lockButton.onClick.RemoveAllListeners();
            lockButton.onClick.AddListener(OnLockClicked);
        }

        if (dropButton != null)
        {
            dropButton.onClick.RemoveAllListeners();
            dropButton.onClick.AddListener(OnDropClicked);
        }

        if (detailsButton != null)
        {
            detailsButton.onClick.RemoveAllListeners();
            detailsButton.onClick.AddListener(OnDetailsClicked);
        }

        if (detailsCloseButton != null)
        {
            detailsCloseButton.onClick.RemoveAllListeners();
            detailsCloseButton.onClick.AddListener(CloseDetailsPanel);
        }
    }

    public void TogglePanel()
    {
        if (isOpen) ClosePanel();
        else OpenPanel();
    }

    public void OpenPanel()
    {
        isOpen = true;

        if (panel != null)
            panel.SetActive(true);

        RefreshUI();
        Time.timeScale = 0f;
    }

    public void ClosePanel()
    {
        isOpen = false;

        if (panel != null)
            panel.SetActive(false);

        CloseDetailsPanel();
        Time.timeScale = 1f;
    }

    public void RefreshUI()
    {
        spawnedSlots.Clear();
        selectedSlot = null;

        ClearSlots(activeSlotParent);
        ClearSlots(backpackSlotParent);

        if (weaponInventory == null || slotPrefab == null)
            return;

        CreateSlots(activeSlotParent, weaponInventory.activeWeapons, weaponInventory.maxActiveWeaponSlots, true);
        CreateSlots(backpackSlotParent, weaponInventory.backpackWeapons, weaponInventory.maxBackpackSlots, false);

        RefreshSelectionText();
        RefreshButtonStates();
    }

    void CreateSlots(Transform parent, List<EquippedWeapon> weapons, int maxSlots, bool isActiveSlot)
    {
        if (parent == null) return;

        for (int i = 0; i < maxSlots; i++)
        {
            WeaponSlotUI slot = Instantiate(slotPrefab, parent);
            spawnedSlots.Add(slot);

            EquippedWeapon weapon = null;

            if (weapons != null && i < weapons.Count)
                weapon = weapons[i];

            slot.Setup(weapon, (clickedWeapon, clickedSlot) =>
            {
                SelectWeapon(clickedWeapon, clickedSlot, isActiveSlot);
            });
        }
    }

    void ClearSlots(Transform parent)
    {
        if (parent == null) return;

        for (int i = parent.childCount - 1; i >= 0; i--)
            Destroy(parent.GetChild(i).gameObject);
    }

    void SelectWeapon(EquippedWeapon weapon, WeaponSlotUI clickedSlot, bool fromActive)
    {
        selectedWeapon = weapon;
        selectedSlot = clickedSlot;
        selectedFromActive = fromActive;

        foreach (WeaponSlotUI slot in spawnedSlots)
        {
            if (slot != null)
                slot.SetSelected(slot == selectedSlot);
        }

        RefreshSelectionText();
        RefreshButtonStates();
    }

    void ClearSelection()
    {
        selectedWeapon = null;
        selectedSlot = null;
        selectedFromActive = false;

        foreach (WeaponSlotUI slot in spawnedSlots)
        {
            if (slot != null)
                slot.SetSelected(false);
        }

        RefreshSelectionText();
        RefreshButtonStates();
    }

    void RefreshSelectionText()
    {
        if (selectedWeaponText == null) return;

        if (selectedWeapon == null || selectedWeapon.weaponData == null)
        {
            selectedWeaponText.text = "Selected: None";
            return;
        }

        selectedWeaponText.text = "Selected: " + selectedWeapon.weaponData.weaponName;
    }

    void RefreshButtonStates()
    {
        bool hasSelection = selectedWeapon != null && selectedWeapon.weaponData != null;

        if (equipSendButton != null) equipSendButton.gameObject.SetActive(hasSelection);
        if (mergeButton != null) mergeButton.gameObject.SetActive(hasSelection);
        if (lockButton != null) lockButton.gameObject.SetActive(hasSelection);
        if (dropButton != null) dropButton.gameObject.SetActive(hasSelection);
        if (detailsButton != null) detailsButton.gameObject.SetActive(hasSelection);

        RefreshShardUpgradeButton(hasSelection);

        if (!hasSelection) return;

        if (equipSendButtonText != null)
            equipSendButtonText.text = selectedFromActive ? "Send to Backpack" : "Equip";

        if (lockButtonText != null)
            lockButtonText.text = selectedWeapon.isLocked ? "Unlock" : "Lock";
    }

    void RefreshShardUpgradeButton(bool hasSelection)
    {
        if (shardUpgradeButton == null) return;

        bool canUpgrade = hasSelection && weaponInventory != null
            && weaponInventory.GetShardUpgradeCost(selectedWeapon.weaponData.weaponTier) > 0;

        shardUpgradeButton.gameObject.SetActive(canUpgrade);
        if (!canUpgrade) return;

        int cost = weaponInventory.GetShardUpgradeCost(selectedWeapon.weaponData.weaponTier);
        int haveShards = RunManager.Instance != null ? RunManager.Instance.chaosShards : 0;

        if (shardUpgradeButtonText != null)
            shardUpgradeButtonText.text = "Upgrade (" + cost + " Shards)";

        shardUpgradeButton.interactable = haveShards >= cost;
    }

    void OnEquipSendClicked()
    {
        if (selectedWeapon == null || weaponInventory == null) return;

        if (selectedFromActive)
        {
            if (!weaponInventory.CanAddBackpackWeapon())
            {
                Debug.Log("Backpack is full.");
                return;
            }

            weaponInventory.RemoveActiveWeapon(selectedWeapon);
            weaponInventory.backpackWeapons.Add(selectedWeapon);
            Debug.Log("Sent to backpack.");
        }
        else
        {
            if (!weaponInventory.CanAddActiveWeapon())
            {
                Debug.Log("Active weapon slots are full.");
                return;
            }

            weaponInventory.RemoveBackpackWeapon(selectedWeapon);
            weaponInventory.activeWeapons.Add(selectedWeapon);
            Debug.Log("Equipped weapon.");
        }

        ClearSelection();
        RefreshUI();
    }

    void OnMergeClicked()
    {
        if (selectedWeapon == null || weaponInventory == null)
            return;

        bool merged = weaponInventory.TryMergeWeapon(selectedWeapon, selectedFromActive);

        if (merged)
        {
            ClearSelection();
            RefreshUI();
        }
    }

    void OnShardUpgradeClicked()
    {
        if (selectedWeapon == null || weaponInventory == null)
            return;

        bool upgraded = weaponInventory.TryShardUpgradeWeapon(selectedWeapon);

        if (upgraded)
        {
            ClearSelection();
            RefreshUI();
        }
    }

    void OnLockClicked()
    {
        if (selectedWeapon == null) return;

        selectedWeapon.isLocked = !selectedWeapon.isLocked;

        RefreshSelectionText();
        RefreshButtonStates();
        RefreshUI();
    }

    void OnDropClicked()
    {
        if (selectedWeapon == null || weaponInventory == null) return;

        if (selectedWeapon.isLocked)
        {
            Debug.Log("Cannot drop locked weapon.");
            return;
        }

        if (selectedFromActive)
            weaponInventory.RemoveActiveWeapon(selectedWeapon);
        else
            weaponInventory.RemoveBackpackWeapon(selectedWeapon);

        Debug.Log("Weapon dropped.");

        ClearSelection();
        RefreshUI();
    }

    void OnDetailsClicked()
    {
        if (selectedWeapon == null || selectedWeapon.weaponData == null) return;

        WeaponData data = selectedWeapon.weaponData;

        if (detailsPanel != null)
            detailsPanel.SetActive(true);

        if (detailsNameText != null)
            detailsNameText.text = data.weaponName;

        if (detailsRarityText != null)
            detailsRarityText.text = data.weaponTier.ToString();

        if (detailsTypeText != null)
            detailsTypeText.text = data.attackType + " / " + data.damageType;

        if (detailsDamageText != null)
            detailsDamageText.text = "Damage: " + data.baseDamage;

        if (detailsDescriptionText != null)
            detailsDescriptionText.text = data.description;
    }

    void CloseDetailsPanel()
    {
        if (detailsPanel != null)
            detailsPanel.SetActive(false);
    }
}