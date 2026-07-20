using UnityEngine;

public class StatusProjectileImpactVFX : MonoBehaviour
{
    public StatusWeaponRuntimeVFX.VfxTheme theme = StatusWeaponRuntimeVFX.VfxTheme.Frost;

    void OnDestroy()
    {
        if (!Application.isPlaying) return;
        StatusWeaponRuntimeVFX.SpawnHitBurst(transform.position, theme, 0.25f);
    }
}
