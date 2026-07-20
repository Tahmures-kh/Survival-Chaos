using UnityEngine;

public class StatusProjectileVisualPulse : MonoBehaviour
{
    public float pulseSpeed = 9f;
    public float pulseAmount = 0.12f;
    public float spinSpeed = 180f;

    private Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * pulse;
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }
}
