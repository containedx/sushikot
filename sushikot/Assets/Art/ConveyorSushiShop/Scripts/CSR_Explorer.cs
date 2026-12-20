using System.Collections.Generic;
using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>
    /// First-person explorer for the demo scene, made for looking at the models up close.
    ///
    /// WASD move, Shift fast, mouse look (click to capture, Esc to release), hold the right mouse button to zoom,
    /// E or left click opens or closes what the crosshair points at, or picks up and puts down items (hold R to turn a held item), Tab fly mode (no collision, Space / C up and down),
    /// 1-9 and 0 view points, O open or close everything, N day / night, H help.
    /// Needs a CharacterController (added automatically) and uses the main camera.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class CSR_Explorer : MonoBehaviour
    {
        public Camera view;
        public float walkSpeed = 2.4f;
        public float fastMultiplier = 2f;
        public float flySpeed = 2.4f;
        public float lookSensitivity = 2.2f;
        public float gravity = 14f;
        public float jumpSpeed = 4f;
        [Tooltip("Camera height above the feet.")]
        public float eyeHeight = 1.55f;
        public float fieldOfView = 68f;
        public float zoomFieldOfView = 24f;
        [Tooltip("How far the crosshair can reach to open things or read their name (metres).")]
        public float reach = 3.5f;
        public bool captureOnStart = true;
        [Tooltip("Optional: the sun and the lights that are only on at night (N key).")]
        public Light sun;
        public GameObject nightLights;

        public List<CSR_ViewPoint> viewPoints = new List<CSR_ViewPoint>();

        public int CurrentView { get; private set; } = -1;
        public bool Flying { get; private set; }
        public bool Night { get; private set; }
        public string LastAction { get; private set; } = "";
        public float LastActionTime { get; private set; } = -10f;
        /// <summary>The part the crosshair points at (null if nothing opens there).</summary>
        public CSR_Openable Target { get; private set; }
        /// <summary>The item the crosshair points at (null if there is none).</summary>
        public CSR_Grabbable TargetItem { get; private set; }
        /// <summary>The item in the player's hands.</summary>
        public CSR_Grabbable Held { get; set; }
        /// <summary>The name of the prefab the crosshair points at.</summary>
        public string TargetName { get; private set; } = "";

        CharacterController cc;
        float yaw, pitch, vy;
        bool allOpen;
        Color daySky, dayEquator, dayGround;
        CameraClearFlags dayClear;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            if (!view) view = Camera.main;
            if (view)
            {
                view.transform.SetParent(transform, false);
                view.transform.localPosition = new Vector3(0, eyeHeight, 0);
                view.transform.localRotation = Quaternion.identity;
                view.nearClipPlane = 0.03f;
                view.fieldOfView = fieldOfView;
                dayClear = view.clearFlags;
            }
            daySky = RenderSettings.ambientSkyColor;
            dayEquator = RenderSettings.ambientEquatorColor;
            dayGround = RenderSettings.ambientGroundColor;
            yaw = transform.eulerAngles.y;
        }

        void Start()
        {
            if (viewPoints.Count > 0) GoTo(0);
            if (captureOnStart) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        }

        void Note(string s) { LastAction = s; LastActionTime = Time.time; }

        public void GoTo(int i)
        {
            if (i < 0 || i >= viewPoints.Count || !viewPoints[i]) return;
            var vp = viewPoints[i];
            cc.enabled = false;
            transform.position = vp.transform.position - Vector3.up * eyeHeight;
            cc.enabled = true;
            var e = vp.transform.eulerAngles;
            yaw = e.y;
            pitch = e.x > 180 ? e.x - 360 : e.x;
            vy = 0;
            CurrentView = i;
            Note(vp.label);
        }

        void Update()
        {
            bool captured = Cursor.lockState == CursorLockMode.Locked;
            bool justCaptured = false;
            if (CSR_Input.MouseDown(0) && !captured) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; justCaptured = true; }
            if (CSR_Input.Down(KeyCode.Escape)) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            bool zoom = CSR_Input.MouseHeld(1);
            if (captured)
            {
                var d = CSR_Input.MouseDelta() * lookSensitivity * (zoom ? zoomFieldOfView / fieldOfView : 1f);
                yaw += d.x;
                pitch = Mathf.Clamp(pitch - d.y, -88f, 88f);
            }
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            if (view)
            {
                view.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
                view.fieldOfView = Mathf.Lerp(view.fieldOfView, zoom ? zoomFieldOfView : fieldOfView, 1f - Mathf.Exp(-Time.deltaTime * 12f));
            }

            if (CSR_Input.Down(KeyCode.Tab)) { Flying = !Flying; vy = 0; Note(Flying ? "Fly mode (no collision)" : "Walk mode"); }
            for (int k = 0; k < 10; k++)
                if (CSR_Input.Down(KeyCode.Alpha0 + k)) GoTo(k == 0 ? 9 : k - 1);
            if (CSR_Input.Down(KeyCode.N)) SetNight(!Night);
            if (CSR_Input.Down(KeyCode.O)) ToggleEverything();

            Aim();
            if (Held && CSR_Input.Held(KeyCode.R)) Held.transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.Self);
            if (CSR_Input.Down(KeyCode.E) || (CSR_Input.MouseDown(0) && !justCaptured && captured)) Interact();
            Move();
        }

        void Move()
        {
            var input = new Vector3((CSR_Input.Held(KeyCode.D) ? 1 : 0) - (CSR_Input.Held(KeyCode.A) ? 1 : 0), 0,
                                    (CSR_Input.Held(KeyCode.W) ? 1 : 0) - (CSR_Input.Held(KeyCode.S) ? 1 : 0));
            input = Vector3.ClampMagnitude(input, 1f);
            float boost = CSR_Input.Held(KeyCode.LeftShift) ? fastMultiplier : 1f;
            if (Flying)
            {
                var basis = view ? view.transform : transform;
                var v = (basis.forward * input.z + basis.right * input.x) * flySpeed * boost;
                if (CSR_Input.Held(KeyCode.Space)) v += Vector3.up * flySpeed * boost;
                if (CSR_Input.Held(KeyCode.C)) v -= Vector3.up * flySpeed * boost;
                if (cc.enabled) cc.enabled = false;   // no collision: fly through walls and right up to any model
                transform.position += v * Time.deltaTime;
                return;
            }
            if (!cc.enabled) cc.enabled = true;
            var vel = (transform.forward * input.z + transform.right * input.x) * walkSpeed * boost;
            if (cc.isGrounded) { vy = -1f; if (CSR_Input.Down(KeyCode.Space)) vy = jumpSpeed; }
            vy -= gravity * Time.deltaTime;
            vel.y = vy;
            cc.Move(vel * Time.deltaTime);
        }

        void Aim()
        {
            Target = null;
            TargetItem = null;
            TargetName = Held ? Held.name : "";
            if (!view || Held) return;
            if (!Physics.Raycast(view.transform.position, view.transform.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore)) return;
            Transform named = null;
            for (var t = hit.collider.transform; t; t = t.parent)
                if (t.name.StartsWith("CSR_") || t.name.StartsWith("SC_")) named = t;
            if (named) TargetName = named.name;
            // the nearest of the two in the hierarchy wins: a lid on a small box opens (instead of taking the box),
            // an item standing on a drawer is taken (instead of moving the drawer)
            CSR_Openable op = null;
            for (var t = hit.collider.transform; t; t = t.parent)
            {
                var g = t.GetComponent<CSR_Grabbable>();
                if (g) { TargetItem = g; TargetName = g.name; return; }
                var o = t.GetComponent<CSR_Openable>();
                if (o) { op = o; break; }
            }
            if (op && op.GetComponentInParent<CSR_AutoDoor>()) op = null;
            if (!op && named)
            {
                // pointing at the cabinet next to a door or drawer: take the nearest moving part of the same model
                float best = 0.7f;
                foreach (var o in named.GetComponentsInChildren<CSR_Openable>())
                {
                    if (o.GetComponentInParent<CSR_AutoDoor>()) continue;
                    var col = o.GetComponent<Collider>();
                    var c = col ? col.bounds.ClosestPoint(hit.point) : o.transform.position;
                    float dist = Vector3.Distance(c, hit.point);
                    if (dist < best) { best = dist; op = o; }
                }
            }
            Target = op;
        }

        /// <summary>Takes the item into the player's hands.</summary>
        public void TakeItem(CSR_Grabbable item)
        {
            if (Held || !item || !view) return;
            Held = item;
            item.Take(view.transform, new Vector3(0f, -0.12f, 0.42f));
            Note("Picked up");
        }

        /// <summary>Puts the held item on the surface under the crosshair, or lets it fall if there is none.</summary>
        public void PutDownItem()
        {
            if (!Held || !view) return;
            var item = Held;
            Held = null;
            if (Physics.Raycast(view.transform.position, view.transform.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.6f)
            {
                item.PlaceAt(hit.point + Vector3.up * 0.002f, yaw, hit.collider.GetComponentInParent<CSR_Openable>()?.transform);
                Note("Put down");
            }
            else
            {
                item.Drop();
                Note("Dropped");
            }
        }

        void Interact()
        {
            if (Held) { PutDownItem(); return; }
            if (TargetItem) { TakeItem(TargetItem); return; }
            if (!Target) return;
            Target.Toggle();
            Note(Target.IsOpen ? "Open" : "Close");
        }

        /// <summary>Opens every door, lid and drawer in the scene, or closes them all again.</summary>
        public void ToggleEverything()
        {
            allOpen = !allOpen;
            foreach (var o in FindObjectsOfType<CSR_Openable>())
            {
                if (o.GetComponentInParent<CSR_AutoDoor>()) continue;
                if (allOpen) o.Open(); else o.Close();
            }
            Note(allOpen ? "Everything open" : "Everything closed");
        }

        public void SetNight(bool night)
        {
            Night = night;
            if (sun) sun.enabled = !night;
            if (nightLights) nightLights.SetActive(night);
            RenderSettings.ambientSkyColor = night ? new Color(0.07f, 0.08f, 0.14f) : daySky;
            RenderSettings.ambientEquatorColor = night ? new Color(0.06f, 0.05f, 0.07f) : dayEquator;
            RenderSettings.ambientGroundColor = night ? new Color(0.03f, 0.03f, 0.03f) : dayGround;
            if (view)
            {
                view.clearFlags = night ? CameraClearFlags.SolidColor : dayClear;
                if (night) view.backgroundColor = new Color(0.03f, 0.04f, 0.09f);
            }
            Note(night ? "Night" : "Day");
        }
    }
}
