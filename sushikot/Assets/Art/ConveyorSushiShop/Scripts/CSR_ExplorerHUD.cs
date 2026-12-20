using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>
    /// On-screen panel for the demo explorer (IMGUI, no UI package needed): crosshair, the name of the model under it,
    /// what E does, the view point list and the keys. H shows or hides the panels.
    /// </summary>
    public class CSR_ExplorerHUD : MonoBehaviour
    {
        public CSR_Explorer explorer;
        bool help = true;
        GUIStyle label;

        static readonly Color Panel = new Color(0.05f, 0.08f, 0.16f, 0.74f);
        static readonly Color Red = new Color(0.82f, 0.2f, 0.17f);
        static readonly Color Soft = new Color(0.82f, 0.86f, 0.92f);

        const string Keys = "WASD move    Shift fast    Mouse look (Esc frees, click captures)    Right mouse zoom    E / Left click open, take, put down    R turn item    " +
                            "Tab fly    Space / C up / down    1-0 view points    O open all    N day / night    H hide";

        void Start()
        {
            if (!explorer) explorer = FindObjectOfType<CSR_Explorer>();
        }

        void Update()
        {
            if (CSR_Input.Down(KeyCode.H)) help = !help;
        }

        static void Box(Rect r, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void Text(Rect r, string s, int size, Color c, TextAnchor a = TextAnchor.MiddleLeft, bool bold = false)
        {
            if (label == null) label = new GUIStyle(GUI.skin.label) { wordWrap = false };
            label.fontSize = size;
            label.alignment = a;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.normal.textColor = c;
            GUI.Label(r, s, label);
        }

        void OnGUI()
        {
            if (!explorer) return;
            float k = Mathf.Lerp(Screen.width / 1600f, Screen.height / 900f, 0.5f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1));
            float w = Screen.width / k, h = Screen.height / k;

            // crosshair: a dot that grows into a ring colour when something can be opened
            bool can = explorer.Target || explorer.TargetItem || explorer.Held;
            float s = can ? 10f : 6f;
            Box(new Rect(w / 2 - s / 2, h / 2 - s / 2, s, s), can ? new Color(1f, 0.8f, 0.2f, 0.95f) : new Color(1f, 1f, 1f, 0.75f));

            // the model under the crosshair and what E does
            if (explorer.TargetName.Length > 0)
            {
                float y = h / 2 + 26;
                Box(new Rect(w / 2 - 210, y, 420, can ? 58 : 32), Panel);
                Text(new Rect(w / 2 - 210, y, 420, 32), explorer.TargetName, 18, Color.white, TextAnchor.MiddleCenter, true);
                string verb = explorer.Held ? "[E]  Put down    [R]  Turn" : explorer.TargetItem ? "[E]  Take" : explorer.Target ? (explorer.Target.IsOpen ? "[E]  Close" : "[E]  Open") : "";
                if (can)
                    Text(new Rect(w / 2 - 210, y + 28, 420, 28), verb, 17, new Color(1f, 0.8f, 0.2f), TextAnchor.MiddleCenter, true);
            }

            if (Time.time - explorer.LastActionTime < 1.8f && explorer.LastAction.Length > 0)
            {
                Box(new Rect(w / 2 - 200, 26, 400, 42), Panel);
                Text(new Rect(w / 2 - 200, 26, 400, 42), explorer.LastAction, 21, Color.white, TextAnchor.MiddleCenter, true);
            }

            if (!help) return;
            var vps = explorer.viewPoints;
            float ph = 42 + vps.Count * 25;
            Box(new Rect(w - 262, 18, 244, ph), Panel);
            Box(new Rect(w - 262, 18, 5, ph), Red);
            Text(new Rect(w - 246, 22, 220, 28), "VIEW POINTS", 16, Color.white, TextAnchor.MiddleLeft, true);
            for (int i = 0; i < vps.Count; i++)
            {
                if (!vps[i]) continue;
                bool cur = i == explorer.CurrentView;
                Text(new Rect(w - 246, 48 + i * 25, 226, 25), $"{(i + 1) % 10}   {vps[i].label}", 16, cur ? Color.white : Soft, TextAnchor.MiddleLeft, cur);
            }
            Box(new Rect(w / 2 - 770, h - 52, 1540, 36), Panel);
            Text(new Rect(w / 2 - 770, h - 52, 1540, 36), Keys, 15, Color.white, TextAnchor.MiddleCenter);
            if (Cursor.lockState != CursorLockMode.Locked)
                Text(new Rect(w / 2 - 300, h / 2 - 70, 600, 36), "Click to capture the mouse", 22, Color.white, TextAnchor.MiddleCenter, true);
        }
    }
}
