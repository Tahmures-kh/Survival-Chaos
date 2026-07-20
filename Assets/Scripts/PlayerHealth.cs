using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Base Health")]
    public int baseMaxHealth = 100;

    [Header("Runtime Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Bonus From Cards")]
    public int bonusMaxHealthFromCards = 0;
    public int bonusArmorFromCards = 0;
    public int bonusMagicResistFromCards = 0;

    [Header("Final Defense")]
    public int armor = 0;
    public int magicResist = 0;

    private bool initialized = false;
    private float regenBank = 0f;

    void Start()
    {
        if (!initialized)
        {
            maxHealth = baseMaxHealth;
            currentHealth = maxHealth;
            initialized = true;
        }

        PlayerAttributes attributes = GetComponent<PlayerAttributes>();

        if (attributes != null)
        {
            SyncWithAttributes(attributes);
        }
    }

    void Update()
    {
        RegenerateHealth();
    }

    void RegenerateHealth()
    {
        if (!initialized) return;
        if (currentHealth <= 0 || currentHealth >= maxHealth) return;

        PlayerShopStats shopStats = GetComponent<PlayerShopStats>();
        if (shopStats == null || shopStats.hpRegenFlat <= 0f) return;

        regenBank += shopStats.hpRegenFlat * Time.deltaTime;

        if (regenBank >= 1f)
        {
            int heal = Mathf.FloorToInt(regenBank);
            regenBank -= heal;
            currentHealth = Mathf.Min(maxHealth, currentHealth + heal);
        }
    }

    public void SyncWithAttributes(PlayerAttributes attributes)
    {
        if (attributes == null) return;

        int oldMaxHealth = maxHealth;

        SynergyStats synergyStats = null;
        if (SynergyManager.Instance != null)
            synergyStats = SynergyManager.Instance.GetStats();

        float maxHealthPercent = synergyStats != null ? synergyStats.maxHealthPercent : 0f;
        float armorPercent = synergyStats != null ? synergyStats.armorPercent : 0f;
        float magicResistPercent = synergyStats != null ? synergyStats.magicResistPercent : 0f;

        PlayerShopStats shopStats = GetComponent<PlayerShopStats>();

        int shopMaxHealth = shopStats != null ? Mathf.RoundToInt(shopStats.maxHealthFlat) : 0;
        int shopArmor = shopStats != null ? Mathf.RoundToInt(shopStats.armorFlat) : 0;
        int shopMagicResist = shopStats != null ? Mathf.RoundToInt(shopStats.magicResistFlat) : 0;

        int rawMaxHealth =
            baseMaxHealth +
            attributes.bonusMaxHealth +
            bonusMaxHealthFromCards +
            shopMaxHealth;

        int rawArmor =
            attributes.bonusArmor +
            bonusArmorFromCards +
            shopArmor;

        int rawMagicResist = bonusMagicResistFromCards + shopMagicResist;

        maxHealth = Mathf.RoundToInt(rawMaxHealth * (1f + maxHealthPercent / 100f));
        armor = Mathf.RoundToInt(rawArmor * (1f + armorPercent / 100f));
        magicResist = Mathf.RoundToInt(rawMagicResist * (1f + magicResistPercent / 100f));

        if (!initialized)
        {
            currentHealth = maxHealth;
            initialized = true;
        }
        else
        {
            int gainedHealth = maxHealth - oldMaxHealth;

            if (gainedHealth > 0)
            {
                currentHealth += gainedHealth;
            }

            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }
    }

    public void AddMaxHealth(int amount)
    {
        bonusMaxHealthFromCards += amount;
        RefreshDefenseStats();
    }

    public void RefreshDefenseStats()
    {
        PlayerAttributes attributes = GetComponent<PlayerAttributes>();

        if (attributes != null)
            SyncWithAttributes(attributes);
    }

    public void AddArmor(int amount)
    {
        bonusArmorFromCards += amount;
        RefreshDefenseStats();
    }

    public void AddMagicResist(int amount)
    {
        bonusMagicResistFromCards += amount;
        RefreshDefenseStats();
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, DamageType.Physical);
    }

    public void TakeDamage(int damage, DamageType damageType)
    {
        if (currentHealth <= 0) return;

        PlayerShopStats shopStats = GetComponent<PlayerShopStats>();
        if (shopStats != null && shopStats.evasionPercent > 0f && Random.value < Mathf.Clamp01(shopStats.evasionPercent))
        {
            Debug.Log("Player evaded damage.");
            return;
        }

        int finalDamage = damage;

        if (damageType == DamageType.Physical)
            finalDamage -= armor;

        if (damageType == DamageType.Magical)
            finalDamage -= magicResist;

        finalDamage = Mathf.Max(1, finalDamage);

        currentHealth -= finalDamage;

        Debug.Log("Player HP: " + currentHealth + " / " + maxHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;

            Debug.Log("Player Dead");

            if (RunManager.Instance != null)
                RunManager.Instance.Defeat();

            gameObject.SetActive(false);
        }
    }
}
