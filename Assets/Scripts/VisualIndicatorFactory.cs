using UnityEngine;

public static class VisualIndicatorFactory
{
    public static GameObject CreateRing(Transform parent, string objectName, Color color, float scale, int sortingOrder)
    {
        if (parent == null) return null;

        GameObject ring = new GameObject(objectName);
        ring.transform.SetParent(parent, false);
        ring.transform.localPosition = new Vector3(0f, -0.08f, 0f);
        ring.transform.localRotation = Quaternion.identity;
        ring.transform.localScale = new Vector3(scale, scale * 0.42f, 1f);

        SpriteRenderer renderer = ring.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateCircleSprite(color);
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;

        return ring;
    }

    public static Sprite CreateCircleSprite(Color color)
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(size / 2f, size / 2f);
        float outerRadius = size * 0.46f;
        float innerRadius = size * 0.34f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);

                if (distance <= outerRadius && distance >= innerRadius)
                    texture.SetPixel(x, y, Color.white);
                else
                    texture.SetPixel(x, y, Color.clear);
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );
    }
}
