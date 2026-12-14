using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BezierOrb : MonoBehaviour
{
    public Transform orb;
    public Transform p0, p1, p2, p3;
    [Min(0.1f)] public float travelSeconds = 3f;

    float elapsed;
    Vector3 originalScale;

    void Start()
    {
        originalScale = orb.localScale;
        DrawPath();
    }

    public Vector3 Point(float t)
    {
        float u = 1f - t;
        return u * u * u * p0.localPosition
             + 3f * u * u * t * p1.localPosition
             + 3f * u * t * t * p2.localPosition
             + t * t * t * p3.localPosition;
    }

    public void DrawPath()
    {
        // The control points, line and orb share the same local space.
        LineRenderer path = GetComponent<LineRenderer>();
        path.useWorldSpace = false;
        path.positionCount = 65;
        for (int i = 0; i <= 64; i++)
            path.SetPosition(i, Point(i / 64f));
    }

    void Update()
    {
        elapsed += Time.deltaTime;

        // Cosine slows the orb at each end before it reverses.
        float t = 0.5f - 0.5f * Mathf.Cos(elapsed * Mathf.PI / travelSeconds);
        orb.localPosition = Point(t);

        // Two nearby points give the direction of the curve.
        Vector3 tangent = Point(t + 0.001f) - Point(t - 0.001f);
        orb.localRotation = Quaternion.LookRotation(tangent);

        float pulse = 1f + 0.08f * Mathf.Sin(elapsed * 4f);
        orb.localScale = originalScale * pulse;
    }
}
