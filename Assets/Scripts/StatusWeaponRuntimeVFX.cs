using UnityEngine;

public class StatusWeaponRuntimeVFX : MonoBehaviour
{
    public enum VfxTheme
    {
        Frost,
        Vine,
        Fire,
        Lightning
    }

    public static void SpawnAoEBurst(Vector3 position, float radius, VfxTheme theme, float duration = 0.5f)
    {
        if (!IsValid(position)) return;

        EnemySynergyVisualFeedback.VisualTheme visualTheme = ConvertTheme(theme);

        radius = Mathf.Max(0.75f, radius);
        duration = Mathf.Max(0.35f, duration);

        EnemySynergyVisualFeedback.SpawnFlashDisc(position, radius * 0.55f, visualTheme, 0.16f);
        EnemySynergyVisualFeedback.SpawnRing(position, radius, visualTheme, duration, true);

        int shardCount = 20;
        if (theme == VfxTheme.Vine) shardCount = 16;
        if (theme == VfxTheme.Lightning) shardCount = 24;

        for (int i = 0; i < shardCount; i++)
        {
            float angle = (360f / shardCount) * i + Random.Range(-10f, 10f);
            float rad = angle * Mathf.Deg2Rad;
            Vector3 start = position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * Random.Range(0.05f, radius * 0.2f);

            if (theme == VfxTheme.Lightning)
            {
                EnemySynergyVisualFeedback.SpawnLineBurst(start, angle, Random.Range(radius * 0.35f, radius * 0.75f), visualTheme, 0.055f, Random.Range(0.10f, 0.22f), true);
            }
            else if (theme == VfxTheme.Vine)
            {
                EnemySynergyVisualFeedback.SpawnLineBurst(start, angle, Random.Range(radius * 0.25f, radius * 0.55f), visualTheme, 0.07f, Random.Range(0.35f, 0.7f), true);
            }
            else
            {
                EnemySynergyVisualFeedback.SpawnShard(start, angle, visualTheme, Random.Range(0.13f, 0.24f), Random.Range(2.0f, 4.0f), duration);
            }
        }

        if (theme == VfxTheme.Lightning)
            EnemySynergyVisualFeedback.SpawnLightningStrike(position, 0.26f);

        if (theme == VfxTheme.Vine)
            EnemySynergyVisualFeedback.SpawnRootVines(position, duration);
    }

    public static void SpawnHitBurst(Vector3 position, VfxTheme theme, float duration = 0.28f)
    {
        if (!IsValid(position)) return;

        EnemySynergyVisualFeedback.VisualTheme visualTheme = ConvertTheme(theme);
        int count = 10;
        if (theme == VfxTheme.Vine) count = 8;
        if (theme == VfxTheme.Lightning) count = 12;

        EnemySynergyVisualFeedback.SpawnFlashDisc(position, 0.38f, visualTheme, 0.10f);

        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, 360f);
            if (theme == VfxTheme.Lightning || theme == VfxTheme.Vine)
            {
                EnemySynergyVisualFeedback.SpawnLineBurst(position, angle, Random.Range(0.35f, 0.9f), visualTheme, 0.045f, duration, true);
            }
            else
            {
                EnemySynergyVisualFeedback.SpawnShard(position, angle, visualTheme, Random.Range(0.11f, 0.18f), Random.Range(1.8f, 3.4f), duration);
            }
        }
    }

    static EnemySynergyVisualFeedback.VisualTheme ConvertTheme(VfxTheme theme)
    {
        switch (theme)
        {
            case VfxTheme.Fire: return EnemySynergyVisualFeedback.VisualTheme.Fire;
            case VfxTheme.Lightning: return EnemySynergyVisualFeedback.VisualTheme.Lightning;
            case VfxTheme.Vine: return EnemySynergyVisualFeedback.VisualTheme.Nature;
            default: return EnemySynergyVisualFeedback.VisualTheme.Frost;
        }
    }

    static bool IsValid(Vector3 position)
    {
        return !(float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z) ||
                 float.IsInfinity(position.x) || float.IsInfinity(position.y) || float.IsInfinity(position.z));
    }
}
