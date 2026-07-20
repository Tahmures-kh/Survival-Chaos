using UnityEngine;

public class XPCollectible : MonoBehaviour
{
    public int xpAmount = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerXP playerXP = other.GetComponent<PlayerXP>();
        if (playerXP != null)
        {
            PlayerAttributes attributes = other.GetComponent<PlayerAttributes>();
            PlayerShopStats shopStats = other.GetComponent<PlayerShopStats>();

            float multiplier = 1f;

            if (attributes != null)
                multiplier *= attributes.xpGainMultiplier;

            if (shopStats != null)
                multiplier *= 1f + shopStats.xpGainPercent;

            int finalXP = Mathf.Max(1, Mathf.RoundToInt(xpAmount * multiplier));
            playerXP.AddXP(finalXP);
        }

        Destroy(gameObject);
    }
}
