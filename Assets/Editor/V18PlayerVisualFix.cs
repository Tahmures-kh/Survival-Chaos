using UnityEditor;
using UnityEngine;

public static class V18PlayerVisualFix
{
    [MenuItem("Survivor Chaos/V18 Fix Player Visual Movement")]
    public static void Apply()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogError("V18: No scene object named Player found.");
            return;
        }

        FixPlayerObject(player);

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player.prefab");
        if (prefab != null) FixPlayerObject(prefab);

        GameObject prefab2 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
        if (prefab2 != null) FixPlayerObject(prefab2);

        AssetDatabase.SaveAssets();
        Debug.Log("V18 applied: Player visual moved to child object, root movement restored, sprite flipped upright.");
    }

    private static void FixPlayerObject(GameObject player)
    {
        // Remove old polish script from root. It was moving the root transform and blocking PlayerMovement.
        PlayerVisualPolish oldPolish = player.GetComponent<PlayerVisualPolish>();
        if (oldPolish != null)
            Object.DestroyImmediate(oldPolish, true);

        Sprite sprite = null;
        SpriteRenderer rootSr = player.GetComponent<SpriteRenderer>();
        if (rootSr != null)
        {
            sprite = rootSr.sprite;
            Object.DestroyImmediate(rootSr, true);
        }

        if (sprite == null)
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Generated/PlayerHero_Knight.png");

        Transform visual = player.transform.Find("PlayerVisual");
        if (visual == null)
        {
            GameObject visualObj = new GameObject("PlayerVisual");
            visualObj.transform.SetParent(player.transform);
            visual = visualObj.transform;
        }

        visual.localPosition = Vector3.zero;
        visual.localRotation = Quaternion.identity;
        visual.localScale = Vector3.one;

        SpriteRenderer visualSr = visual.GetComponent<SpriteRenderer>();
        if (visualSr == null) visualSr = visual.gameObject.AddComponent<SpriteRenderer>();

        visualSr.sprite = sprite;
        visualSr.color = Color.white;
        visualSr.sortingOrder = 5;
        visualSr.flipY = true;

        PlayerVisualPolish polish = visual.GetComponent<PlayerVisualPolish>();
        if (polish == null) polish = visual.gameObject.AddComponent<PlayerVisualPolish>();

        polish.movementSource = player.transform;
        polish.enableBob = true;
        polish.flipToMovement = true;
        polish.forceFlipY = true;

        EditorUtility.SetDirty(player);
    }
}
