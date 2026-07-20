using UnityEngine;

public class LightningEffect : MonoBehaviour
{
    public float duration = 0.12f;
    public float width = 0.08f;

    private LineRenderer lineRenderer;
    private float timer;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer == null)
            lineRenderer = gameObject.AddComponent<LineRenderer>();
    }

    void Start()
    {
        timer = duration;
    }

    public void Setup(Vector3 startPosition, Vector3 endPosition)
    {
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, startPosition);
        lineRenderer.SetPosition(1, endPosition);

        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width;

        lineRenderer.useWorldSpace = true;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
            Destroy(gameObject);
    }
}