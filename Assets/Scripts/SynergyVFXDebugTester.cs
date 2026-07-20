using UnityEngine;

public class SynergyVFXDebugTester : MonoBehaviour
{
    [Header("Optional test helper")]
    public bool enableKeyboardTest = true;
    public KeyCode testKey = KeyCode.F6;
    public float testRadius = 1.8f;

    void Update()
    {
        if (!enableKeyboardTest) return;
        if (!Input.GetKeyDown(testKey)) return;

        Vector3 p = transform.position;
        StatusWeaponRuntimeVFX.SpawnAoEBurst(p + Vector3.left * 2f, testRadius, StatusWeaponRuntimeVFX.VfxTheme.Fire, 0.6f);
        StatusWeaponRuntimeVFX.SpawnAoEBurst(p, testRadius, StatusWeaponRuntimeVFX.VfxTheme.Lightning, 0.6f);
        StatusWeaponRuntimeVFX.SpawnAoEBurst(p + Vector3.right * 2f, testRadius, StatusWeaponRuntimeVFX.VfxTheme.Vine, 0.6f);
        EnemySynergyVisualFeedback.SpawnFrostShatter(p + Vector3.up * 1.8f);
    }
}
