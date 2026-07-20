#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public static class V20WeaponDatabaseGameplayCleaner
{
    private const string DatabasePath = "Assets/Resources/WeaponDatabase.asset";

    [MenuItem("Survivor Chaos/V20 Clean Manual Weapon Lists + Validate Hero Starts")]
    public static void CleanManualWeaponListsAndValidateHeroStarts()
    {
        WeaponDatabase database = AssetDatabase.LoadAssetAtPath<WeaponDatabase>(DatabasePath);
        if (database == null)
        {
            Debug.LogWarning("No WeaponDatabase found. Run V19 Build Weapon Database first.");
            return;
        }

        database.RebuildTierLists();
        EditorUtility.SetDirty(database);

        int inventoriesFixed = 0;
        WeaponInventory[] inventories = Resources.FindObjectsOfTypeAll<WeaponInventory>();
        foreach (WeaponInventory inventory in inventories)
        {
            if (inventory == null) continue;
            if (EditorUtility.IsPersistent(inventory.gameObject)) continue;

            Undo.RecordObject(inventory, "V20 Clean WeaponInventory");
            inventory.weaponDatabase = database;
            inventory.allWeapons.Clear();
            inventory.allWeapons.AddRange(database.allWeapons); // hidden fallback only
            inventory.startingWeapons.Clear(); // real start weapons now come from HeroData
            EditorUtility.SetDirty(inventory);
            inventoriesFixed++;
        }

        int heroesChecked = 0;
        int missingHeroWeapons = 0;
        string[] heroGuids = AssetDatabase.FindAssets("t:HeroData", new[] { "Assets" });
        foreach (string guid in heroGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            HeroData hero = AssetDatabase.LoadAssetAtPath<HeroData>(path);
            if (hero == null) continue;

            heroesChecked++;

            if (hero.startingWeapon == null)
            {
                Debug.LogWarning("Hero has no starting weapon: " + hero.heroName + " | " + path);
                missingHeroWeapons++;
                continue;
            }

            if (!database.ContainsWeapon(hero.startingWeapon))
            {
                Debug.LogWarning("Hero starting weapon is not in WeaponDatabase: " + hero.heroName + " -> " + hero.startingWeapon.weaponName + " | " + path);
                missingHeroWeapons++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.MarkAllScenesDirty();

        Debug.Log(
            "V20 cleanup complete. Inventories fixed: " + inventoriesFixed +
            " | Heroes checked: " + heroesChecked +
            " | Hero weapon warnings: " + missingHeroWeapons +
            " | Database weapons: " + database.allWeapons.Count
        );
    }
}
#endif
