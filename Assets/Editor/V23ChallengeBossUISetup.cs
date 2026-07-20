#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class V23ChallengeBossUISetup
{
    [MenuItem("Survivor Chaos/V23 Setup Challenge Boss Summon UI")]
    public static void Setup()
    {
        ChallengeBossDirector director = Object.FindObjectOfType<ChallengeBossDirector>();
        if (director == null)
        {
            GameObject directorObject = new GameObject("ChallengeBossDirector");
            director = directorObject.AddComponent<ChallengeBossDirector>();
        }

        director.autoSummonWhenReady = false;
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

        ChallengeBossSummonUI existingUI = Object.FindObjectOfType<ChallengeBossSummonUI>();
        if (existingUI == null)
        {
            GameObject uiObject = new GameObject("ChallengeBossSummonUI");
            uiObject.transform.SetParent(canvas.transform, false);
            existingUI = uiObject.AddComponent<ChallengeBossSummonUI>();
            Undo.RegisterCreatedObjectUndo(uiObject, "Create Challenge Boss Summon UI");
        }

        existingUI.director = director;
        EditorUtility.SetDirty(existingUI);

        Debug.Log("V23 setup complete: Challenge Boss Summon UI added. Challenges are now player-summoned, not auto-summoned.");
    }
}
#endif
