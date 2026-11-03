using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.UI
{
    [AddComponentMenu("MasakMasak/UI/Rounded Rect Image")]
    [RequireComponent(typeof(CanvasRenderer))]
    public class RoundedRectImage : MaskableGraphic
    {
        [SerializeField] private float cornerRadius = 16f;
        [SerializeField, Range(2, 32)] private int cornerSegments = 12;

        public float CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                cornerRadius = Mathf.Max(0f, value);
                SetVerticesDirty();
            }
        }

        public int CornerSegments
        {
            get { return cornerSegments; }
            set
            {
                cornerSegments = Mathf.Max(2, value);
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }

            float radius = Mathf.Clamp(cornerRadius, 0f, Mathf.Min(rect.width, rect.height) * 0.5f);

            float x0 = rect.xMin;
            float x1 = rect.xMax;
            float y0 = rect.yMin;
            float y1 = rect.yMax;
            Vector2 center = new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f);
            Color32 col = color;
            int segments = Mathf.Max(1, cornerSegments);

            List<Vector2> points = new List<Vector2>();

            System.Func<float, float, float, Vector2> arcPoint =
                (centerX, centerY, angleDeg) =>
                {
                    float rad = angleDeg * Mathf.Deg2Rad;
                    return new Vector2(centerX, centerY) + new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;
                };

            if (radius <= 0.0001f)
            {
                points.Add(new Vector2(x0, y0));
                points.Add(new Vector2(x1, y0));
                points.Add(new Vector2(x1, y1));
                points.Add(new Vector2(x0, y1));
            }
            else
            {
                System.Action<float, float, float, float> addArc =
                    (centerX, centerY, fromAngle, toAngle) =>
                    {
                        for (int i = 0; i <= segments; i++)
                        {
                            points.Add(arcPoint(centerX, centerY, Mathf.Lerp(fromAngle, toAngle, i / (float)segments)));
                        }
                    };

                addArc(x0 + radius, y0 + radius, 180f, 270f);
                addArc(x1 - radius, y0 + radius, 270f, 360f);
                addArc(x1 - radius, y1 - radius, 0f, 90f);
                addArc(x0 + radius, y1 - radius, 90f, 180f);
            }

            vh.AddVert(center, col, Vector2.zero);
            for (int i = 0; i < points.Count; i++)
            {
                vh.AddVert(points[i], col, Vector2.zero);
            }

            int centerIndex = 0;
            for (int i = 0; i < points.Count; i++)
            {
                int next = (i + 1) % points.Count;
                vh.AddTriangle(centerIndex, i + 1, next + 1);
            }
        }
    }
}