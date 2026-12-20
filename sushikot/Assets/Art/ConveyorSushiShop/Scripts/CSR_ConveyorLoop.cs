using System.Collections.Generic;
using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>
    /// Moves every child of this object along a closed path (a conveyor-belt sushi loop).
    /// Children keep their spacing: at Start each child is projected onto the path, then all advance at the same speed.
    /// Put plates (or any object) as children, set the path points (local space, belt height), press Play.
    /// Use "Fill Evenly" in the context menu to spread the current children evenly along the loop.
    /// </summary>
    [AddComponentMenu("Conveyor Sushi Shop/Conveyor Loop")]
    public class CSR_ConveyorLoop : MonoBehaviour
    {
        [Tooltip("Closed path in local space (last point connects back to the first). Y = belt height, e.g. 0.76.")]
        public List<Vector3> points = new List<Vector3>();

        [Tooltip("Belt speed in metres per second (real shops run at about 0.04 - 0.08 m/s).")]
        public float speed = 0.06f;

        [Tooltip("Rotate items to follow the direction of the belt.")]
        public bool alignToPath = true;

        [Tooltip("Optional: belt surfaces whose chain texture should scroll at the same speed.")]
        public CSR_BeltScroll beltScroll;

        float[] cumulative;
        float length;
        readonly List<Transform> items = new List<Transform>();
        readonly List<float> offsets = new List<float>();
        readonly List<Quaternion> baseRotations = new List<Quaternion>();
        float travelled;

        public float Length { get { Build(); return length; } }

        void Build()
        {
            int n = points.Count;
            if (cumulative != null && cumulative.Length == n + 1) return;
            cumulative = new float[n + 1];
            length = 0f;
            for (int i = 0; i < n; i++)
            {
                cumulative[i] = length;
                length += Vector3.Distance(points[i], points[(i + 1) % n]);
            }
            cumulative[n] = length;
        }

        /// <summary>Point and direction (local space) at distance d along the loop.</summary>
        public Vector3 Evaluate(float d, out Vector3 tangent)
        {
            Build();
            tangent = Vector3.forward;
            int n = points.Count;
            if (n < 2 || length <= 0f) return n > 0 ? points[0] : Vector3.zero;
            d = Mathf.Repeat(d, length);
            int lo = 0, hi = n - 1;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (cumulative[mid] <= d) lo = mid; else hi = mid - 1;
            }
            var a = points[lo];
            var b = points[(lo + 1) % n];
            float seg = cumulative[lo + 1] - cumulative[lo];
            tangent = (b - a).normalized;
            return seg > 1e-6f ? Vector3.Lerp(a, b, (d - cumulative[lo]) / seg) : a;
        }

        /// <summary>Distance along the loop of the point closest to p (local space).</summary>
        public float Project(Vector3 p)
        {
            Build();
            int n = points.Count;
            float best = float.MaxValue, bestD = 0f;
            for (int i = 0; i < n; i++)
            {
                var a = points[i];
                var b = points[(i + 1) % n];
                var ab = b - a;
                float t = ab.sqrMagnitude > 1e-9f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                float dist = (a + ab * t - p).sqrMagnitude;
                if (dist < best)
                {
                    best = dist;
                    bestD = cumulative[i] + ab.magnitude * t;
                }
            }
            return bestD;
        }

        void Start()
        {
            cumulative = null;
            items.Clear();
            offsets.Clear();
            baseRotations.Clear();
            foreach (Transform child in transform)
            {
                float d = Project(child.localPosition);
                Evaluate(d, out var tan);
                items.Add(child);
                offsets.Add(d);
                // keep the item's own yaw relative to the belt direction
                var pathRot = tan.sqrMagnitude > 0 ? Quaternion.LookRotation(tan, Vector3.up) : Quaternion.identity;
                baseRotations.Add(Quaternion.Inverse(pathRot) * child.localRotation);
            }
        }

        void Update()
        {
            if (points.Count < 2) return;
            travelled += speed * Time.deltaTime;
            for (int i = 0; i < items.Count; i++)
            {
                if (!items[i]) continue;
                var p = Evaluate(offsets[i] + travelled, out var tan);
                items[i].localPosition = new Vector3(p.x, items[i].localPosition.y, p.z);
                if (alignToPath && tan.sqrMagnitude > 0)
                    items[i].localRotation = Quaternion.LookRotation(tan, Vector3.up) * baseRotations[i];
            }
            if (beltScroll) beltScroll.speed = speed;
        }

        [ContextMenu("Fill Evenly")]
        public void FillEvenly()
        {
            cumulative = null;
            Build();
            int count = transform.childCount;
            for (int i = 0; i < count; i++)
            {
                var c = transform.GetChild(i);
                var p = Evaluate(length * i / Mathf.Max(1, count), out var tan);
                c.localPosition = p;
                if (alignToPath && tan.sqrMagnitude > 0) c.localRotation = Quaternion.LookRotation(tan, Vector3.up);
            }
        }

        void OnValidate() { cumulative = null; }

        void OnDrawGizmosSelected()
        {
            if (points.Count < 2) return;
            Gizmos.color = new Color(1f, 0.6f, 0.1f);
            Gizmos.matrix = transform.localToWorldMatrix;
            for (int i = 0; i < points.Count; i++) Gizmos.DrawLine(points[i], points[(i + 1) % points.Count]);
        }
    }
}
