using UnityEngine;

public static class ShopCombatUtility
{
    public static void ApplyLifesteal(GameObject playerObject, AttackType attackType, int damageDealt)
    {
        if (playerObject == null || damageDealt <= 0) return;

        PlayerShopStats shopStats = playerObject.GetComponent<PlayerShopStats>();
        PlayerHealth playerHealth = playerObject.GetComponent<PlayerHealth>();

        if (shopStats == null || playerHealth == null) return;

        float lifesteal = attackType == AttackType.Spell
            ? shopStats.spellLifestealPercent
            : shopStats.lifestealPercent;

        if (lifesteal <= 0f) return;

        int healAmount = Mathf.FloorToInt(damageDealt * lifesteal);
        if (healAmount > 0)
            playerHealth.Heal(healAmount);
    }
}
