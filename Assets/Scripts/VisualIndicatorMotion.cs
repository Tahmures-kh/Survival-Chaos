using UnityEngine;

public class VisualIndicatorMotion : MonoBehaviour
{
    [Header("Pulse")]
    public bool pulse = true;
    public float pulseAmount = 0.20f;
    public float pulseSpeed = 6.5f;

    [Header("Rotation")]
    public bool rotate = false;
    public float rotationSpeed = 18f;

    private Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        if (pulse)
        {
            float wave = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            float scale = 1f + wave * pulseAmount;
            transform.localScale = baseScale * scale;
        }

        if (rotate)
        {
            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}
