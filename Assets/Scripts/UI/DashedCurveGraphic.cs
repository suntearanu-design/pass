using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.UI
{
    /// <summary>
    /// Menggambar garis putus-putus mengikuti kurva kuadratik (quadratic bezier)
    /// di dalam RectTransform. Dipakai untuk penghubung antar level.
    /// </summary>
    [AddComponentMenu("MasakMasak/UI/Dashed Curve Graphic")]
    [RequireComponent(typeof(CanvasRenderer))]
    public class DashedCurveGraphic : MaskableGraphic
    {
        [SerializeField] private Vector2 startPoint;
        [SerializeField] private Vector2 controlPoint;
        [SerializeField] private Vector2 endPoint;
        [SerializeField] private float thickness = 5f;
        [SerializeField] private float dashLength = 26f;
        [SerializeField] private float gapLength = 16f;
        [SerializeField, Range(8, 128)] private int samples = 48;

        public float Thickness
        {
            get { return thickness; }
            set
            {
                thickness = Mathf.Max(0.1f, value);
                SetVerticesDirty();
            }
        }

        public float DashLength
        {
            get { return dashLength; }
            set
            {
                dashLength = Mathf.Max(0.1f, value);
                SetVerticesDirty();
            }
        }

        public float GapLength
        {
            get { return gapLength; }
            set
            {
                gapLength = Mathf.Max(0.1f, value);
                SetVerticesDirty();
            }
        }

        public void SetPath(Vector2 start, Vector2 control, Vector2 end)
        {
            startPoint = start;
            controlPoint = control;
            endPoint = end;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            if (thickness <= 0f || dashLength <= 0f)
            {
                return;
            }

            List<Vector2> path = BuildPath();
            if (path.Count < 2)
            {
                return;
            }

            float dashBudget = Mathf.Max(0.1f, dashLength);
            float gapBudget = Mathf.Max(0.1f, gapLength);
            float remaining = dashBudget;
            bool drawing = true;

            Vector2 current = path[0];

            for (int i = 1; i < path.Count; i++)
            {
                Vector2 target = path[i];
                Vector2 segment = target - current;
                float segmentLength = segment.magnitude;

                while (segmentLength > 0.0001f)
                {
                    float step = Mathf.Min(segmentLength, remaining);
                    Vector2 next = current + segment / segmentLength * step;

                    if (drawing)
                    {
                        AddDash(vh, current, next);
                    }

                    current = next;
                    segment = target - current;
                    segmentLength = segment.magnitude;
                    remaining -= step;

                    if (remaining <= 0.0001f)
                    {
                        drawing = !drawing;
                        remaining = drawing ? dashBudget : gapBudget;
                    }
                }
            }
        }

        private List<Vector2> BuildPath()
        {
            int count = Mathf.Max(8, samples);
            List<Vector2> points = new List<Vector2>(count + 1);

            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count;
                float oneMinusT = 1f - t;

                Vector2 point =
                    oneMinusT * oneMinusT * startPoint +
                    2f * oneMinusT * t * controlPoint +
                    t * t * endPoint;

                points.Add(point);
            }

            return points;
        }

        private void AddDash(VertexHelper vh, Vector2 from, Vector2 to)
        {
            Vector2 delta = to - from;
            float length = delta.magnitude;

            if (length <= 0.0001f)
            {
                return;
            }

            Vector2 normal = new Vector2(-delta.y, delta.x) / length * (thickness * 0.5f);
            Color32 tint = color;

            int index = vh.currentVertCount;
            vh.AddVert(from - normal, tint, Vector2.zero);
            vh.AddVert(from + normal, tint, Vector2.zero);
            vh.AddVert(to + normal, tint, Vector2.zero);
            vh.AddVert(to - normal, tint, Vector2.zero);

            vh.AddTriangle(index, index + 1, index + 2);
            vh.AddTriangle(index, index + 2, index + 3);
        }
    }
}
