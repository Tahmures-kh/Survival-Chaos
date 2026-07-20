#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class V21DatabaseGameplayConnector
{
    private const string DatabasePath = "Assets/Resources/WeaponDatabase.asset";

    [MenuItem("Survivor Chaos/V21 Connect Database To Shop + Boss + Merge")]
    public static void ConnectDatabaseToGameplay()
    {
        WeaponDatabase database = AssetDatabase.LoadAssetAtPath<WeaponDatabase>(DatabasePath);

        if (database == null)
        {
            Debug.LogWarning("No WeaponDatabase found at " + DatabasePath + ". Run V19 Build Weapon Database first.");
            return;
        }

        database.RebuildTierLists();
        EditorUtility.SetDirty(database);

        int inventoryCount = 0;
        WeaponInventory[] inventories = Resources.FindObjectsOfTypeAll<WeaponInventory>();
        foreach (WeaponInventory inventory in inventories)
        {
            if (inventory == null) continue;
            if (EditorUtility.IsPersistent(inventory.gameObject)) continue;

            Undo.RecordObject(inventory, "V21 Assign WeaponDatabase To Inventory");
            inventory.weaponDatabase = database;
            inventory.allWeapons.Clear();
            inventory.allWeapons.AddRange(database.allWeapons);
            inventory.startingWeapons.Clear();
            EditorUtility.SetDirty(inventory);
            inventoryCount++;
        }

        int shopCount = 0;
        ShopManager[] shops = Resources.FindObjectsOfTypeAll<ShopManager>();
        foreach (ShopManager shop in shops)
        {
            if (shop == null) continue;
            if (EditorUtility.IsPersistent(shop.gameObject)) continue;

            Undo.RecordObject(shop, "V21 Assign WeaponDatabase To Shop");
            shop.weaponDatabase = database;
            EditorUtility.SetDirty(shop);
            shopCount++;
        }

        int bossRewardCount = 0;
        BossReward[] bossRewards = Resources.FindObjectsOfTypeAll<BossReward>();
        foreach (BossReward bossReward in bossRewards)
        {
            if (bossReward == null) continue;
            if (EditorUtility.IsPersistent(bossReward.gameObject)) continue;

            Undo.RecordObject(bossReward, "V21 Assign WeaponDatabase To BossReward");
            bossReward.weaponDatabase = database;
            EditorUtility.SetDirty(bossReward);
            bossRewardCount++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.MarkAllScenesDirty();

        Debug.Log(
            "V21 database connected. " +
            "Inventories: " + inventoryCount +
            " | Shops: " + shopCount +
            " | BossRewards: " + bossRewardCount +
            " | Total weapons: " + database.allWeapons.Count +
            " | Common: " + database.commonWeapons.Count +
            " | Uncommon: " + database.uncommonWeapons.Count +
            " | Rare: " + database.rareWeapons.Count +
            " | Epic: " + database.epicWeapons.Count +
            " | Legendary: " + database.legendaryWeapons.Count
        );
    }

    [MenuItem("Survivor Chaos/V21 Validate Weapon Database Gameplay")]
    public static void ValidateDatabaseGameplay()
    {
        WeaponDatabase database = AssetDatabase.LoadAssetAtPath<WeaponDatabase>(DatabasePath);

        if (database == null)
        {
            Debug.LogWarning("No WeaponDatabase found at " + DatabasePath + ".");
            return;
        }

        database.RebuildTierLists();

        WarnIfEmpty(database.commonWeapons.Count, "Common");
        WarnIfEmpty(database.uncommonWeapons.Count, "Uncommon");
        WarnIfEmpty(database.rareWeapons.Count, "Rare");
        WarnIfEmpty(database.epicWeapons.Count, "Epic");
        WarnIfEmpty(database.legendaryWeapons.Count, "Legendary");

        Debug.Log(
            "WeaponDatabase validation complete. " +
            "Total: " + database.allWeapons.Count +
            " | Common: " + database.commonWeapons.Count +
            " | Uncommon: " + database.uncommonWeapons.Count +
            " | Rare: " + database.rareWeapons.Count +
            " | Epic: " + database.epicWeapons.Count +
            " | Legendary: " + database.legendaryWeapons.Count
        );
    }

    private static void WarnIfEmpty(int count, string tierName)
    {
        if (count <= 0)
            Debug.LogWarning("WeaponDatabase has no " + tierName + " weapons. Shop/merge/boss drops for this tier will fail until you add some.");
    }
}
#endif
