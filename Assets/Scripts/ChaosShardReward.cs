using UnityEngine;

public class ChaosShardReward : MonoBehaviour
{
    [Header("Shard Reward")]
    public int minShards = 1;
    public int maxShards = 1;

    [Range(0f, 1f)]
    public float dropChance = 1f;

    public void GiveReward()
    {
        if (RunManager.Instance == null) return;
        if (Random.value > dropChance) return;

        int amount = Random.Range(minShards, maxShards + 1);
        RunManager.Instance.AddChaosShards(amount);

        Debug.Log(gameObject.name + " dropped Chaos Shards: +" + amount);
    }
}