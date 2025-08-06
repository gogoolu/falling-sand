using UnityEngine;

public class CircleCursor : MonoSingleton<CircleCursor>
{
    public LineRenderer lineRenderer { get { return GetComponent<LineRenderer>(); } }
    public float radius = 100.0f;
    public float scrollSpeed = 100.0f;
    public int VertexCount = 10000;

    void Start()
    {
        lineRenderer.loop = true;
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = VertexCount;
        lineRenderer.startWidth = 4f;
        lineRenderer.endWidth = 4f;
    }

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            radius += scroll * scrollSpeed;
            radius = Mathf.Max(radius, 0);
        }

        var center = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        DrawCircle(new Vector3(center.x, center.y, 0));
    }

    private void DrawCircle(Vector3 center)
    {
        float theta_scale = 2 * Mathf.PI / VertexCount;
        for (int i = 0; i < VertexCount; i++)
        {
            float x = Mathf.Cos(i * theta_scale) * radius;
            float y = Mathf.Sin(i * theta_scale) * radius;
            lineRenderer.SetPosition(i, new Vector3(x, y, 0) + center);
        }
    }
}
