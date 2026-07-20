using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class V22ChallengeBossSetup
{
    [MenuItem("Survivor Chaos/V22 Setup Challenge Boss System")]
    public static void SetupChallengeBossSystem()
    {
        ChallengeBossDirector director = Object.FindObjectOfType<ChallengeBossDirector>();

        if (director == null)
        {
            GameObject directorObject = new GameObject("ChallengeBossDirector");
            director = directorObject.AddComponent<ChallengeBossDirector>();
            Undo.RegisterCreatedObjectUndo(directorObject, "Create ChallengeBossDirector");
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            director.player = player.transform;

        EnemySpawner spawner = Object.FindObjectOfType<EnemySpawner>();
        if (spawner != null)
        {
            if (director.goldChallengeBossPrefab == null)
                director.goldChallengeBossPrefab = spawner.ogreTank != null ? spawner.ogreTank : spawner.slimeNormal;

            if (director.xpChallengeBossPrefab == null)
                director.xpChallengeBossPrefab = spawner.goblinFast != null ? spawner.goblinFast : spawner.slimeNormal;

            if (director.weaponChallengeBossPrefab == null)
                director.weaponChallengeBossPrefab = spawner.ogreTank != null ? spawner.ogreTank : spawner.slimeNormal;
        }

        if (director.goldChallengeBossPrefab == null)
            director.goldChallengeBossPrefab = FindPrefabByName("Ogre_Tank");

        if (director.xpChallengeBossPrefab == null)
            director.xpChallengeBossPrefab = FindPrefabByName("Goblin_Fast");

        if (director.weaponChallengeBossPrefab == null)
            director.weaponChallengeBossPrefab = FindPrefabByName("Ogre_Tank");

        director.enableChallengeBosses = true;
        director.firstChallengeDelay = 30f;
        director.minCooldownAfterDefeat = 120f;
        director.maxCooldownAfterDefeat = 150f;
        director.maxChallengeBossesPerRun = 7;
        director.spawnDistance = 7.5f;

        director.baseChaosShards = 1;
        director.baseGoldReward = 60;
        director.baseXPReward = 80;

        director.healthIncreasePerChallenge = 0.55f;
        director.damageIncreasePerChallenge = 0.32f;
        director.speedIncreasePerChallenge = 0.06f;

        EditorUtility.SetDirty(director);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("V22 Challenge Boss System setup complete. First boss spawns at 00:30, max 7 per run.");
    }

    static GameObject FindPrefabByName(string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:Prefab");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab != null && prefab.name.ToLower().Contains(name.ToLower()))
                return prefab;
        }

        return null;
    }
}
