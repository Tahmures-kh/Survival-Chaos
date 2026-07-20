using UnityEngine;

public class PlayerVisualPolish : MonoBehaviour
{
    [Header("Motion")]
    public bool enableBob = true;
    public float bobAmount = 0.045f;
    public float bobSpeed = 7.5f;

    [Header("Facing")]
    public bool flipToMovement = true;
    public Transform movementSource;

    [Header("Orientation")]
    public bool forceFlipY = true;

    private Vector3 baseLocalPosition;
    private SpriteRenderer spriteRenderer;
    private Vector3 lastSourcePosition;

    void Awake()
    {
        baseLocalPosition = transform.localPosition;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (movementSource == null && transform.parent != null)
            movementSource = transform.parent;

        Transform source = movementSource != null ? movementSource : transform;
        lastSourcePosition = source.position;

        if (spriteRenderer != null && forceFlipY)
            spriteRenderer.flipY = true;
    }

    void Update()
    {
        if (enableBob)
        {
            float y = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            transform.localPosition = baseLocalPosition + new Vector3(0f, y, 0f);
        }

        if (spriteRenderer != null && forceFlipY)
            spriteRenderer.flipY = true;

        if (flipToMovement && spriteRenderer != null)
        {
            Transform source = movementSource != null ? movementSource : transform;
            float dx = source.position.x - lastSourcePosition.x;

            if (Mathf.Abs(dx) > 0.002f)
                spriteRenderer.flipX = dx < 0f;

            lastSourcePosition = source.position;
        }
    }
}
