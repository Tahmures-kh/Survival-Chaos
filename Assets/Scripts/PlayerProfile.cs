using UnityEngine;

public class PlayerProfile : MonoBehaviour
{
    public static PlayerProfile Instance;

    public int coins;
    public int fragments;

    private const string CoinsKey = "Coins";
    private const string FragmentsKey = "Fragments";

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        Save();
    }

    public void AddFragments(int amount)
    {
        fragments += amount;
        Save();
    }

    public void Save()
    {
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.SetInt(FragmentsKey, fragments);
        PlayerPrefs.Save();

        Debug.Log("Saved | Coins: " + coins + " | Fragments: " + fragments);
    }

    public void Load()
    {
        coins = PlayerPrefs.GetInt(CoinsKey, 0);
        fragments = PlayerPrefs.GetInt(FragmentsKey, 0);

        Debug.Log("Loaded | Coins: " + coins + " | Fragments: " + fragments);
    }

    public void AddRewards(int coinAmount, int fragmentAmount)
    {
        coins += coinAmount;
        fragments += fragmentAmount;

        Save();

        Debug.Log("Rewards Saved Once | Coins: " + coins + " | Fragments: " + fragments);
    }
    
}