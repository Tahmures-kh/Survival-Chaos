using UnityEngine;
using System.Collections.Generic;

public class EnemyStatusVisuals : MonoBehaviour
{
    public enum StatusType
    {
        Burn,
        Bleed,
        Shock,
        Freeze,
        Root
    }

    [Header("Status Icon Layout")]
    public float iconYOffset = 1.05f;
    public float iconSpacing = 0.26f;
    public float iconScale = 0.34f;
    public int sortingOrder = 85;

    private readonly Dictionary<StatusType, GameObject> activeIcons = new Dictionary<StatusType, GameObject>();
    private readonly Dictionary<StatusType, float> activeUntil = new Dictionary<StatusType, float>();

    void Update()
    {
        if (activeIcons.Count == 0) return;

        List<StatusType> expired = new List<StatusType>();

        foreach (KeyValuePair<StatusType, float> pair in activeUntil)
        {
            if (Time.time >= pair.Value)
                expired.Add(pair.Key);
        }

        for (int i = 0; i < expired.Count; i++)
            HideStatus(expired[i]);

        RepositionIcons();
    }

    public void ShowStatus(StatusType type, float duration)
    {
        if (duration <= 0f) duration = 0.5f;

        activeUntil[type] = Time.time + duration;

        if (activeIcons.ContainsKey(type) && activeIcons[type] != null)
        {
            activeIcons[type].SetActive(true);
            RepositionIcons();
            return;
        }

        GameObject icon = new GameObject(type.ToString() + " Status Icon");
        icon.transform.SetParent(transform, false);
        icon.transform.localScale = Vector3.one * iconScale;

        SpriteRenderer sr = icon.AddComponent<SpriteRenderer>();
        sr.sprite = CreateStatusSprite(type);
        sr.color = GetStatusColor(type);
        sr.sortingOrder = sortingOrder;

        activeIcons[type] = icon;
        RepositionIcons();
    }

    public void HideStatus(StatusType type)
    {
        if (activeIcons.TryGetValue(type, out GameObject icon))
        {
            if (icon != null)
                Destroy(icon);
        }

        activeIcons.Remove(type);
        activeUntil.Remove(type);
        RepositionIcons();
    }

    void RepositionIcons()
    {
        int count = activeIcons.Count;
        if (count == 0) return;

        int index = 0;
        float startX = -((count - 1) * iconSpacing * 0.5f);

        foreach (KeyValuePair<StatusType, GameObject> pair in activeIcons)
        {
            if (pair.Value == null) continue;

            pair.Value.transform.localPosition = new Vector3(
                startX + index * iconSpacing,
                iconYOffset,
                0f
            );

            index++;
        }
    }

    Color GetStatusColor(StatusType type)
    {
        switch (type)
        {
            case StatusType.Burn:
                return new Color(1f, 0.38f, 0.05f, 1f);

            case StatusType.Bleed:
                return new Color(0.9f, 0.02f, 0.02f, 1f);

            case StatusType.Shock:
                return new Color(1f, 0.9f, 0.1f, 1f);

            case StatusType.Freeze:
                return new Color(0.35f, 0.85f, 1f, 1f);

            case StatusType.Root:
                return new Color(0.2f, 0.85f, 0.25f, 1f);
        }

        return Color.white;
    }

    Sprite CreateStatusSprite(StatusType type)
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
                texture.SetPixel(x, y, Color.clear);
        }

        switch (type)
        {
            case StatusType.Burn:
                DrawFlame(texture);
                break;

            case StatusType.Bleed:
                DrawDrop(texture);
                break;

            case StatusType.Shock:
                DrawBolt(texture);
                break;

            case StatusType.Freeze:
                DrawSnow(texture);
                break;

            case StatusType.Root:
                DrawLeaf(texture);
                break;
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );
    }

    void DrawFlame(Texture2D t)
    {
        DrawFilledCircle(t, 16, 20, 6, Color.white);
        DrawFilledCircle(t, 13, 14, 5, Color.white);
        DrawFilledCircle(t, 18, 13, 6, Color.white);
        DrawTriangle(t, new Vector2Int(16, 29), new Vector2Int(9, 15), new Vector2Int(22, 15), Color.white);
    }

    void DrawDrop(Texture2D t)
    {
        DrawFilledCircle(t, 16, 12, 7, Color.white);
        DrawTriangle(t, new Vector2Int(16, 29), new Vector2Int(9, 14), new Vector2Int(23, 14), Color.white);
    }

    void DrawBolt(Texture2D t)
    {
        DrawTriangle(t, new Vector2Int(18, 30), new Vector2Int(9, 14), new Vector2Int(17, 15), Color.white);
        DrawTriangle(t, new Vector2Int(14, 2), new Vector2Int(23, 18), new Vector2Int(15, 17), Color.white);
    }

    void DrawSnow(Texture2D t)
    {
        DrawLine(t, 16, 4, 16, 28, Color.white);
        DrawLine(t, 4, 16, 28, 16, Color.white);
        DrawLine(t, 7, 7, 25, 25, Color.white);
        DrawLine(t, 25, 7, 7, 25, Color.white);
        DrawFilledCircle(t, 16, 16, 3, Color.white);
    }

    void DrawLeaf(Texture2D t)
    {
        DrawFilledCircle(t, 13, 18, 7, Color.white);
        DrawFilledCircle(t, 19, 18, 7, Color.white);
        DrawTriangle(t, new Vector2Int(16, 5), new Vector2Int(9, 17), new Vector2Int(23, 17), Color.white);
        DrawLine(t, 16, 7, 16, 27, Color.clear);
    }

    void DrawFilledCircle(Texture2D t, int cx, int cy, int r, Color color)
    {
        for (int y = cy - r; y <= cy + r; y++)
        {
            for (int x = cx - r; x <= cx + r; x++)
            {
                if (x < 0 || y < 0 || x >= t.width || y >= t.height) continue;
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    t.SetPixel(x, y, color);
            }
        }
    }

    void DrawTriangle(Texture2D t, Vector2Int a, Vector2Int b, Vector2Int c, Color color)
    {
        int minX = Mathf.Min(a.x, Mathf.Min(b.x, c.x));
        int maxX = Mathf.Max(a.x, Mathf.Max(b.x, c.x));
        int minY = Mathf.Min(a.y, Mathf.Min(b.y, c.y));
        int maxY = Mathf.Max(a.y, Mathf.Max(b.y, c.y));

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                if (x < 0 || y < 0 || x >= t.width || y >= t.height) continue;
                if (PointInTriangle(new Vector2(x, y), a, b, c))
                    t.SetPixel(x, y, color);
            }
        }
    }

    bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float area = 0.5f * (-b.y * c.x + a.y * (-b.x + c.x) + a.x * (b.y - c.y) + b.x * c.y);
        float s = 1f / (2f * area) * (a.y * c.x - a.x * c.y + (c.y - a.y) * p.x + (a.x - c.x) * p.y);
        float tt = 1f / (2f * area) * (a.x * b.y - a.y * b.x + (a.y - b.y) * p.x + (b.x - a.x) * p.y);
        float u = 1f - s - tt;

        return s >= 0f && tt >= 0f && u >= 0f;
    }

    void DrawLine(Texture2D t, int x0, int y0, int x1, int y1, Color color)
    {
        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            DrawFilledCircle(t, x0, y0, 1, color);
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 > -dy)
            {
                err -= dy;
                x0 += sx;
            }
            if (e2 < dx)
            {
                err += dx;
                y0 += sy;
            }
        }
    }
}
