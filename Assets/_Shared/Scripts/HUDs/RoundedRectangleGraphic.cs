using UnityEngine;
using UnityEngine.UI;

namespace Kings.UI
{
    [AddComponentMenu("UI/Kings/Rounded Rectangle")]
    public sealed class RoundedRectangleGraphic : MaskableGraphic
    {
        [SerializeField, Min(0f)] private float cornerRadius = 14f;
        [SerializeField, Range(2, 12)] private int cornerSegments = 5;

        public float CornerRadius
        {
            get => cornerRadius;
            set
            {
                cornerRadius = Mathf.Max(0f, value);
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();

            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }

            float radius = Mathf.Min(cornerRadius, Mathf.Min(rect.width, rect.height) * 0.5f);
            if (radius <= 0.01f)
            {
                AddQuad(vertexHelper, rect);
                return;
            }

            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = color;
            vertex.position = rect.center;
            vertexHelper.AddVert(vertex);

            int segments = Mathf.Max(2, cornerSegments);
            AddCorner(vertexHelper, vertex, new Vector2(rect.xMax - radius, rect.yMin + radius), radius, -90f, 0f, segments);
            AddCorner(vertexHelper, vertex, new Vector2(rect.xMax - radius, rect.yMax - radius), radius, 0f, 90f, segments);
            AddCorner(vertexHelper, vertex, new Vector2(rect.xMin + radius, rect.yMax - radius), radius, 90f, 180f, segments);
            AddCorner(vertexHelper, vertex, new Vector2(rect.xMin + radius, rect.yMin + radius), radius, 180f, 270f, segments);

            int rimCount = vertexHelper.currentVertCount - 1;
            for (int i = 0; i < rimCount; i++)
            {
                int current = i + 1;
                int next = i == rimCount - 1 ? 1 : current + 1;
                // Unity UI's default material expects clockwise-facing triangles.
                vertexHelper.AddTriangle(0, next, current);
            }
        }

        private static void AddCorner(
            VertexHelper vertexHelper,
            UIVertex vertex,
            Vector2 center,
            float radius,
            float startAngle,
            float endAngle,
            int segments)
        {
            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.Lerp(startAngle, endAngle, i / (float)segments) * Mathf.Deg2Rad;
                vertex.position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                vertexHelper.AddVert(vertex);
            }
        }

        private void AddQuad(VertexHelper vertexHelper, Rect rect)
        {
            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = color;
            vertex.position = new Vector2(rect.xMin, rect.yMin);
            vertexHelper.AddVert(vertex);
            vertex.position = new Vector2(rect.xMin, rect.yMax);
            vertexHelper.AddVert(vertex);
            vertex.position = new Vector2(rect.xMax, rect.yMax);
            vertexHelper.AddVert(vertex);
            vertex.position = new Vector2(rect.xMax, rect.yMin);
            vertexHelper.AddVert(vertex);
            vertexHelper.AddTriangle(0, 1, 2);
            vertexHelper.AddTriangle(2, 3, 0);
        }
    }
}
