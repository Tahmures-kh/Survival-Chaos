using UnityEngine;
using TMPro;
using System.Linq;

public class HUDManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerXP playerXP;
    public DamageTracker damageTracker;
    public WaveDirector waveDirector;

    public TextMeshProUGUI hudText;
    public TextMeshProUGUI timerText;

    void Start()
    {
        RefreshReferences();
        ConfigureTimerText();
    }

    void ConfigureTimerText()
    {
        if (timerText == null) return;

        timerText.enableWordWrapping = false;
        timerText.overflowMode = TextOverflowModes.Overflow;
        timerText.alignment = TextAlignmentOptions.Top;
        timerText.fontSize = 34;
    }

    void Update()
    {
        UpdateHUD();
        UpdateTimerAndWaveInfo();
    }

    void RefreshReferences()
    {
        if (waveDirector == null)
            waveDirector = FindObjectOfType<WaveDirector>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (playerHealth == null) playerHealth = player.GetComponent<PlayerHealth>();
            if (playerXP == null) playerXP = player.GetComponent<PlayerXP>();
        }

        if (damageTracker == null)
            damageTracker = FindObjectOfType<DamageTracker>();
    }

    void UpdateHUD()
    {
        if (playerHealth == null || playerXP == null || hudText == null)
        {
            RefreshReferences();
            if (playerHealth == null || playerXP == null || hudText == null)
                return;
        }

        int coins = 0;
        int shards = 0;

        if (RunManager.Instance != null)
        {
            coins = RunManager.Instance.runCoins;
            shards = RunManager.Instance.chaosShards;
        }

        hudText.text =
            "HP: " + playerHealth.currentHealth + " / " + playerHealth.maxHealth +
            "\nLevel: " + playerXP.level +
            "\nXP: " + playerXP.currentXP + " / " + playerXP.xpToNextLevel +
            "\nCoins: " + coins +
            "\nShards: " + shards +
            "\n\nDamage:" +
            GetDamageText();
    }

    void UpdateTimerAndWaveInfo()
    {
        if (timerText == null)
            return;

        if (RunManager.Instance == null)
            return;

        if (waveDirector == null)
            waveDirector = FindObjectOfType<WaveDirector>();

        string text = "<size=42><b>" + RunManager.Instance.GetFormattedTime() + "</b></size>";

        if (waveDirector != null)
        {
            if (waveDirector.shopPhaseActive)
            {
                text += "\n<color=#FFD37A><size=30><b>SAFE ZONE - SHOP</b></size></color>";
            }
            else
            {
                text += "\n<size=28><b>WAVE " + waveDirector.currentWave + "/" + waveDirector.totalWaves + "</b>  <size=22>" + waveDirector.GetWaveTitle() + "</size></size>";

                string encounterLabel = waveDirector.GetNextMajorEncounterLabel();
                string encounterIcon = encounterLabel == "Final Boss" ? "👑" : "👹";
                string encounterTime;

                if (waveDirector.IsMajorEncounterActive())
                    encounterTime = encounterLabel == "Final Boss" ? "FINAL ACTIVE" : "BOSS ACTIVE";
                else
                    encounterTime = FormatSeconds(waveDirector.GetRemainingMajorEncounterTime());

                if (waveDirector.waveClearPhaseActive)
                {
                    text += "\n<size=22>Wave Ended: <color=#FFD37A>Clear enemies</color>" +
                            "     " + encounterIcon + " " + encounterLabel + ": <color=#FF7878>" + encounterTime + "</color></size>";
                }
                else
                {
                    text += "\n<size=22>Wave Ends: <color=#FFD37A>" + FormatSeconds(waveDirector.GetRemainingWaveTime()) + "</color>" +
                            "     " + encounterIcon + " " + encounterLabel + ": <color=#FF7878>" + encounterTime + "</color></size>";
                }
            }
        }

        timerText.text = text;
    }

    string FormatSeconds(float seconds)
    {
        seconds = Mathf.Max(0f, seconds);
        int minutes = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }

    string GetDamageText()
    {
        if (damageTracker == null)
            return "";

        string result = "";

        foreach (var pair in damageTracker.weaponDamage.OrderByDescending(x => x.Value))
        {
            result += "\n• " + pair.Key + ": " + pair.Value;
        }

        return result;
    }
}
