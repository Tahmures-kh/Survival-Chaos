#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class V24ChallengeBossUIFixSetup
{
    [MenuItem("Survivor Chaos/V24 Separate Challenge Cooldowns + Fix Damage Text")]
    public static void Setup()
    {
        ChallengeBossDirector director = Object.FindObjectOfType<ChallengeBossDirector>();
        if (director == null)
        {
            GameObject directorObject = new GameObject("ChallengeBossDirector");
            director = directorObject.AddComponent<ChallengeBossDirector>();
            Undo.RegisterCreatedObjectUndo(directorObject, "Create ChallengeBossDirector");
        }

        Undo.RecordObject(director, "V24 Configure ChallengeBossDirector");
        director.autoSummonWhenReady = false;
        director.maxChallengesPerType = 7;
        director.maxChallengeBossesPerRun = 21;
        EditorUtility.SetDirty(director);

        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Gameplay Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create Gameplay Canvas");
        }

        ChallengeBossSummonUI ui = Object.FindObjectOfType<ChallengeBossSummonUI>();
        if (ui == null)
        {
            GameObject uiObject = new GameObject("ChallengeBossSummonUI");
            uiObject.transform.SetParent(canvas.transform, false);
            ui = uiObject.AddComponent<ChallengeBossSummonUI>();
            Undo.RegisterCreatedObjectUndo(uiObject, "Create Challenge Boss Summon UI");
        }

        Undo.RecordObject(ui, "V24 Configure ChallengeBossSummonUI");
        ui.director = director;
        ui.panelSize = new Vector2(320f, 168f);

        if (ui.counterText != null)
        {
            ui.counterText.text = "";
            ui.counterText.gameObject.SetActive(false);
        }

        Transform counterChild = ui.transform.Find("Counter");
        if (counterChild != null)
            counterChild.gameObject.SetActive(false);

        EditorUtility.SetDirty(ui);

        DamageText[] damageTexts = Resources.FindObjectsOfTypeAll<DamageText>();
        int damageTextCount = 0;
        foreach (DamageText damageText in damageTexts)
        {
            if (damageText == null) continue;
            Undo.RecordObject(damageText, "V24 Configure DamageText");
            damageText.lifeTime = 0.75f;
            damageText.fadeOut = true;
            EditorUtility.SetDirty(damageText);
            damageTextCount++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.MarkAllScenesDirty();

        Debug.Log("V24 setup complete: Gold/XP/Weapon challenge bosses now have separate cooldowns, summon count UI is hidden, and DamageText is set to fade/destroy correctly. DamageText objects touched: " + damageTextCount);
    }
}
#endif
