#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;

public static class WeaponDatabaseBuilder
{
    private const string DatabaseFolder = "Assets/Resources";
    private const string DatabasePath = "Assets/Resources/WeaponDatabase.asset";
    private const string WeaponRootFolder = "Assets/Data/Weapons";

    [MenuItem("Survivor Chaos/V19 Build Weapon Database + Clean Weapon Folders")]
    public static void BuildWeaponDatabaseAndCleanFolders()
    {
        EnsureFolder("Assets", "Resources");
        EnsureFolder("Assets", "Data");
        EnsureFolder("Assets/Data", "Weapons");
        EnsureFolder(WeaponRootFolder, "Common");
        EnsureFolder(WeaponRootFolder, "Uncommon");
        EnsureFolder(WeaponRootFolder, "Rare");
        EnsureFolder(WeaponRootFolder, "Epic");
        EnsureFolder(WeaponRootFolder, "Legendary");
        EnsureFolder(WeaponRootFolder, "_Unsorted");

        WeaponDatabase database = AssetDatabase.LoadAssetAtPath<WeaponDatabase>(DatabasePath);
        if (database == null)
        {
            database = ScriptableObject.CreateInstance<WeaponDatabase>();
            AssetDatabase.CreateAsset(database, DatabasePath);
        }

        string[] guids = AssetDatabase.FindAssets("t:WeaponData", new[] { "Assets" });
        List<WeaponData> weapons = new List<WeaponData>();

        foreach (string guid in guids)
        {
            string oldPath = AssetDatabase.GUIDToAssetPath(guid);
            WeaponData weapon = AssetDatabase.LoadAssetAtPath<WeaponData>(oldPath);
            if (weapon == null) continue;

            string targetFolder = GetTierFolder(weapon.weaponTier);
            string safeName = MakeSafeFileName(string.IsNullOrWhiteSpace(weapon.weaponName) ? weapon.name : weapon.weaponName);
            string targetPath = AssetDatabase.GenerateUniqueAssetPath(targetFolder + "/" + safeName + ".asset");

            if (!oldPath.StartsWith(targetFolder + "/"))
            {
                string moveResult = AssetDatabase.MoveAsset(oldPath, targetPath);
                if (!string.IsNullOrEmpty(moveResult))
                {
                    Debug.LogWarning("Could not move weapon asset: " + oldPath + " | " + moveResult);
                }
                else
                {
                    weapon = AssetDatabase.LoadAssetAtPath<WeaponData>(targetPath);
                }
            }

            if (weapon != null && !weapons.Contains(weapon))
                weapons.Add(weapon);
        }

        weapons.Sort((a, b) => string.Compare(a.weaponName, b.weaponName, true));

        Undo.RecordObject(database, "Rebuild Weapon Database");
        database.allWeapons.Clear();
        database.allWeapons.AddRange(weapons);
        database.RebuildTierLists();
        EditorUtility.SetDirty(database);

        AssignDatabaseToWeaponInventories(database);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.MarkAllScenesDirty();

        Debug.Log(
            "V19 Weapon Database rebuilt. Total: " + database.allWeapons.Count +
            " | Common: " + database.commonWeapons.Count +
            " | Uncommon: " + database.uncommonWeapons.Count +
            " | Rare: " + database.rareWeapons.Count +
            " | Epic: " + database.epicWeapons.Count +
            " | Legendary: " + database.legendaryWeapons.Count
        );
    }

    [MenuItem("Survivor Chaos/V19 Assign Weapon Database To Scene")]
    public static void AssignDatabaseOnly()
    {
        WeaponDatabase database = AssetDatabase.LoadAssetAtPath<WeaponDatabase>(DatabasePath);
        if (database == null)
        {
            Debug.LogWarning("No WeaponDatabase found. Run V19 Build Weapon Database first.");
            return;
        }

        AssignDatabaseToWeaponInventories(database);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log("WeaponDatabase assigned to WeaponInventory objects.");
    }

    private static void AssignDatabaseToWeaponInventories(WeaponDatabase database)
    {
        WeaponInventory[] inventories = Resources.FindObjectsOfTypeAll<WeaponInventory>();

        foreach (WeaponInventory inventory in inventories)
        {
            if (inventory == null) continue;
            if (EditorUtility.IsPersistent(inventory.gameObject)) continue;

            Undo.RecordObject(inventory, "Assign Weapon Database");
            inventory.weaponDatabase = database;

            // Keep the old hidden list synced for temporary fallback/debug compatibility.
            inventory.allWeapons.Clear();
            inventory.allWeapons.AddRange(database.allWeapons);

            EditorUtility.SetDirty(inventory);
        }
    }

    private static string GetTierFolder(WeaponTier tier)
    {
        switch (tier)
        {
            case WeaponTier.Common:
                return WeaponRootFolder + "/Common";
            case WeaponTier.Uncommon:
                return WeaponRootFolder + "/Uncommon";
            case WeaponTier.Rare:
                return WeaponRootFolder + "/Rare";
            case WeaponTier.Epic:
                return WeaponRootFolder + "/Epic";
            case WeaponTier.Legendary:
                return WeaponRootFolder + "/Legendary";
            default:
                return WeaponRootFolder + "/_Unsorted";
        }
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, child);
    }

    private static string MakeSafeFileName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            name = "Weapon";

        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c.ToString(), "");

        name = name.Replace(" ", "");
        return name;
    }
}
#endif
