using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class SwirlRibbon : MaskableGraphic
{
    [SerializeField] private float Width_Ribbon = 140f;
    [SerializeField] private float Length_Ribbon = 0.9f;
    [SerializeField] private AnimationCurve Curve_Width = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
    [SerializeField] private Vector2[] Points = { new(900, 0), new(0, -200), new(-900, 0) };

    [SerializeField, Range(0f, 2f)] private float _progress = 1f;

    public float Length => Length_Ribbon;

    public void SetProgress(float progress)
    {
        _progress = Mathf.Clamp(progress, 0f, 2f);
        SetVerticesDirty();
    }

    private Vector2 GetPoint(float u)
    {
        int last = Points.Length - 1;
        float f = Mathf.Clamp01(u) * last;
        int i = Mathf.Min((int)f, last - 1);
        float t = f - i;

        Vector2 p0 = Points[Mathf.Max(i - 1, 0)];
        Vector2 p1 = Points[i];
        Vector2 p2 = Points[i + 1];
        Vector2 p3 = Points[Mathf.Min(i + 2, last)];

        return 0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t + (3f * p1 - p0 - 3f * p2 + p3) * t * t * t);
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (Points == null || Points.Length < 2)
        {
            return;
        }

        float head = Mathf.Clamp01(_progress);
        float tail = Mathf.Clamp01(_progress - Length_Ribbon);
        
        if (head <= tail)
        {
            return;
        }

        const int count = 100;

        for (int i = 0; i <= count; i++)
        {
            float k = i / (float)count;
            float u = Mathf.Lerp(tail, head, k);

            Vector2 point = GetPoint(u);
            Vector2 tangent = (GetPoint(u + 0.001f) - GetPoint(u - 0.001f)).normalized;
            Vector2 normal = new Vector2(-tangent.y, tangent.x);

            float tip = Mathf.Clamp01(k / 0.2f) * Mathf.Clamp01((1f - k) / 0.08f);
            float half = Width_Ribbon * Curve_Width.Evaluate(u) * tip * 0.5f;

            vh.AddVert(point + normal * half, color, new Vector2(u, 1f));
            vh.AddVert(point - normal * half, color, new Vector2(u, 0f));

            if (i > 0)
            {
                int v = i * 2;
                vh.AddTriangle(v - 2, v, v - 1);
                vh.AddTriangle(v, v + 1, v - 1);
            }
        }
    }
}