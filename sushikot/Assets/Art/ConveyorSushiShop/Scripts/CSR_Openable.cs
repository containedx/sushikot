using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>
    /// Opens and closes one moving part: a hinged door (fridge door, cold table door) or a sliding part
    /// (drawer, lid). Put it on the moving part itself. The closed pose is recorded when the
    /// component is added (or at the first Awake) and saved with the object, so <see cref="SetImmediate"/> also works
    /// in edit mode to pose a door open in your scene.
    /// Call <see cref="Open"/>, <see cref="Close"/> or <see cref="Toggle"/> from your interaction code,
    /// or tick Toggle On Click to open it by clicking its collider (uses OnMouseDown, needs a Collider).
    /// A sliding part can have a second stage (slide out, then down).
    /// </summary>
    public class CSR_Openable : MonoBehaviour
    {
        public enum Mode { Hinge, Slide }

        public Mode mode = Mode.Hinge;
        [Tooltip("Hinge: local rotation axis. Slide: local direction of travel.")]
        public Vector3 axis = Vector3.up;
        [Tooltip("Hinge: degrees when fully open. Slide: metres when fully open.")]
        public float amount = 90f;
        [Tooltip("Slide only: optional second stage, travelled after the first one (local direction).")]
        public Vector3 axis2 = Vector3.zero;
        [Tooltip("Slide only: metres of the second stage (0 = no second stage).")]
        public float amount2 = 0f;
        [Tooltip("Seconds for a full open or close.")]
        public float duration = 0.4f;
        [Range(0f, 1f), Tooltip("How open the part is when the scene starts (0 = closed, 1 = open).")]
        public float startOpen = 0f;
        public bool toggleOnClick;
        public AudioSource sound;

        [SerializeField, HideInInspector] Vector3 closedPos;
        [SerializeField, HideInInspector] Quaternion closedRot = Quaternion.identity;
        [SerializeField, HideInInspector] bool hasClosedPose;
        float t, target;   // 0 = closed, 1 = open
        int lastToggleFrame = -1;

        public bool IsOpen => target > 0.5f;
        public float OpenAmount01 => t;

        void Reset() => RecordClosedPose();

        /// <summary>Records the current local pose as the closed pose (do this after moving the part in the editor).</summary>
        [ContextMenu("Record Closed Pose")]
        public void RecordClosedPose()
        {
            closedPos = transform.localPosition;
            closedRot = transform.localRotation;
            hasClosedPose = true;
        }

        void Awake()
        {
            if (!hasClosedPose) RecordClosedPose();
            SetImmediate(startOpen);
        }

        // Also available from the component's right-click menu in the Inspector.
        [ContextMenu("Open")] public void Open() { if (Application.isPlaying) Set(1f); else SetImmediate(1f); }
        [ContextMenu("Close")] public void Close() { if (Application.isPlaying) Set(0f); else SetImmediate(0f); }
        [ContextMenu("Toggle")]
        public void Toggle()
        {
            // Only once per frame: a click can reach this part through more than one route.
            if (Application.isPlaying && Time.frameCount == lastToggleFrame) return;
            lastToggleFrame = Time.frameCount;
            if (Application.isPlaying) Set(IsOpen ? 0f : 1f);
            else SetImmediate(IsOpen ? 0f : 1f);
        }

        void Set(float v)
        {
            if (Mathf.Approximately(v, target)) return;
            target = v;
            if (sound) sound.Play();
        }

        void OnMouseDown()
        {
            // With a locked cursor a first-person controller is aiming (it should call Toggle itself) and handles the click itself.
            if (toggleOnClick && Cursor.lockState != CursorLockMode.Locked) Toggle();
        }

        void Update()
        {
            if (Mathf.Approximately(t, target)) return;
            float d = Mathf.Max(duration, 0.01f) * (HasSecondStage ? 2f : 1f);
            t = Mathf.MoveTowards(t, target, Time.deltaTime / d);
            Apply(t);
        }

        /// <summary>Snap to a pose without animating (0 = closed, 1 = open). Works in edit mode too.</summary>
        public void SetImmediate(float open01)
        {
            if (!hasClosedPose) RecordClosedPose();
            t = target = Mathf.Clamp01(open01);
            Apply(t);
        }

        bool HasSecondStage => mode == Mode.Slide && amount2 != 0f && axis2 != Vector3.zero;

        static float Ease(float x) => x * x * (3f - 2f * x);

        void Apply(float x)
        {
            if (mode == Mode.Hinge)
            {
                transform.localRotation = closedRot * Quaternion.AngleAxis(amount * Ease(x), axis);
                return;
            }
            var offset = axis.normalized * amount;
            if (HasSecondStage)   // first half: stage 1, second half: stage 2
                offset = axis.normalized * (amount * Ease(Mathf.Clamp01(x * 2f))) + axis2.normalized * (amount2 * Ease(Mathf.Clamp01(x * 2f - 1f)));
            else
                offset *= Ease(x);
            transform.localPosition = closedPos + closedRot * offset;
        }
    }
}
