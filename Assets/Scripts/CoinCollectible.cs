using UnityEngine;

public class CoinCollectible : MonoBehaviour
{
    public int coinAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        int finalAmount = coinAmount;

        PlayerAttributes attributes = other.GetComponent<PlayerAttributes>();
        PlayerShopStats shopStats = other.GetComponent<PlayerShopStats>();

        float multiplier = 1f;

        if (attributes != null)
            multiplier *= attributes.goldGainMultiplier;

        if (shopStats != null)
            multiplier *= 1f + shopStats.goldGainPercent;

        finalAmount = Mathf.Max(1, Mathf.RoundToInt(coinAmount * multiplier));

        if (RunManager.Instance != null)
            RunManager.Instance.AddRunCoins(finalAmount);

        Destroy(gameObject);
    }
}
