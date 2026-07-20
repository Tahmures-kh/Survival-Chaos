using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public UpgradeData[] attributeUpgrades;
    public UpgradeData[] utilityUpgrades;
    public UpgradeData[] combatUpgrades;

    private PlayerAttributes playerAttributes;
    private PlayerMovement playerMovement;
    private PlayerHealth playerHealth;
    private WeaponInventory weaponInventory;

    void Awake()
    {
        RefreshReferences();
    }

    void RefreshReferences()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerAttributes = player.GetComponent<PlayerAttributes>();
            playerMovement = player.GetComponent<PlayerMovement>();
            playerHealth = player.GetComponent<PlayerHealth>();
            weaponInventory = player.GetComponent<WeaponInventory>();
        }

        if (playerAttributes == null)
            playerAttributes = FindObjectOfType<PlayerAttributes>();

        if (playerMovement == null)
            playerMovement = FindObjectOfType<PlayerMovement>();

        if (playerHealth == null)
            playerHealth = FindObjectOfType<PlayerHealth>();

        if (weaponInventory == null)
            weaponInventory = FindObjectOfType<WeaponInventory>();
    }

    public UpgradeData GetRandomAttributeUpgrade()
    {
        return CreateRolledUpgrade(GetRandomUpgrade(attributeUpgrades));
    }

    public UpgradeData GetRandomUtilityUpgrade()
    {
        return CreateRolledUpgrade(GetRandomUpgrade(utilityUpgrades));
    }

    public UpgradeData GetRandomCombatUpgrade()
    {
        return CreateRolledUpgrade(GetRandomUpgrade(combatUpgrades));
    }

    UpgradeData GetRandomUpgrade(UpgradeData[] upgrades)
    {
        if (upgrades == null || upgrades.Length == 0)
            return null;

        return upgrades[Random.Range(0, upgrades.Length)];
    }

    UpgradeData CreateRolledUpgrade(UpgradeData baseUpgrade)
    {
        if (baseUpgrade == null) return null;

        UpgradeData rolledUpgrade = ScriptableObject.Instantiate(baseUpgrade);
        rolledUpgrade.rarity = RollRarity();

        return rolledUpgrade;
    }

    WeaponRarity RollRarity()
    {
        int roll = Random.Range(1, 101);

        if (roll <= 70)
            return WeaponRarity.Common;

        if (roll <= 95)
            return WeaponRarity.Rare;

        return WeaponRarity.Epic;
    }

    public void ApplyUpgrade(UpgradeData upgrade)
    {
        if (upgrade == null) return;

        RefreshReferences();

        float finalValue = upgrade.GetFinalValue();
        int intValue = Mathf.RoundToInt(finalValue);

        Debug.Log("=== APPLYING UPGRADE ===");
        Debug.Log("Upgrade: " + upgrade.upgradeName);
        Debug.Log("Stat Type: " + upgrade.statType);
        Debug.Log("Final Value: " + finalValue);
        Debug.Log("PlayerMovement: " + playerMovement);
        Debug.Log("WeaponInventory: " + weaponInventory);

        switch (upgrade.statType)
        {
            case UpgradeStatType.STR:
                if (playerAttributes != null)
                    playerAttributes.AddStrength(finalValue);
                break;

            case UpgradeStatType.AGI:
                if (playerAttributes != null)
                    playerAttributes.AddAgility(finalValue);
                break;

            case UpgradeStatType.INT:
                if (playerAttributes != null)
                    playerAttributes.AddIntelligence(finalValue);
                break;

            case UpgradeStatType.MaxHealth:
                if (playerHealth != null)
                    playerHealth.AddMaxHealth(intValue);
                break;

            case UpgradeStatType.Armor:
                if (playerHealth != null)
                    playerHealth.AddArmor(intValue);
                break;

            case UpgradeStatType.MagicResist:
                if (playerHealth != null)
                    playerHealth.AddMagicResist(intValue);
                break;

            case UpgradeStatType.MoveSpeed:
                if (playerMovement != null)
                    playerMovement.AddMoveSpeed(finalValue);
                break;

            case UpgradeStatType.Damage:
                if (weaponInventory != null)
                    weaponInventory.AddDamageModifier(finalValue);
                break;

            case UpgradeStatType.AttackSpeed:
                if (weaponInventory != null)
                    weaponInventory.AddAttackSpeedModifier(finalValue);
                break;

            case UpgradeStatType.CooldownReduction:
                if (weaponInventory != null)
                    weaponInventory.AddCooldownReduction(finalValue);
                break;

            case UpgradeStatType.AOEDamage:
                if (weaponInventory != null)
                    weaponInventory.AddAOEDamageModifier(finalValue);
                break;

            default:
                Debug.LogWarning("Upgrade not implemented yet: " + upgrade.statType);
                break;
        }

        Debug.Log("Upgrade Applied Complete: " + upgrade.upgradeName);
    }
}