using UnityEngine;

public class EnemyVisualAnimator : MonoBehaviour
{
    [Header("Motion")]
    public float bobAmount = 0.035f;
    public float bobSpeed = 5.5f;
    public float squashAmount = 0.06f;

    [Header("Elite Safety")]
    public bool keepEliteScale = true;

    private Vector3 baseScale;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private float seed;

    void Awake()
    {
        baseScale = transform.localScale;
        seed = Random.Range(0f, 100f);
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            baseColor = spriteRenderer.color;
    }

    void Update()
    {
        float wave = Mathf.Sin((Time.time + seed) * bobSpeed);
        float yScale = 1f + wave * squashAmount;
        float xScale = 1f - wave * squashAmount * 0.45f;

        transform.localScale = new Vector3(
            baseScale.x * xScale,
            baseScale.y * yScale,
            baseScale.z
        );
    }

    public void RefreshBaseScale()
    {
        baseScale = transform.localScale;
    }
}
