using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>Tiny input wrapper so the demo explorer works with the old Input Manager and the new Input System.</summary>
    public static class CSR_Input
    {
#if ENABLE_INPUT_SYSTEM
        static KeyControl Key(KeyCode k)
        {
            var kb = Keyboard.current;
            if (kb == null) return null;
            switch (k)
            {
                case KeyCode.W: return kb.wKey; case KeyCode.A: return kb.aKey; case KeyCode.S: return kb.sKey; case KeyCode.D: return kb.dKey;
                case KeyCode.E: return kb.eKey; case KeyCode.Q: return kb.qKey; case KeyCode.C: return kb.cKey; case KeyCode.H: return kb.hKey;
                case KeyCode.N: return kb.nKey; case KeyCode.O: return kb.oKey; case KeyCode.R: return kb.rKey;
                case KeyCode.Space: return kb.spaceKey; case KeyCode.LeftShift: return kb.leftShiftKey;
                case KeyCode.Tab: return kb.tabKey; case KeyCode.Escape: return kb.escapeKey;
                case KeyCode.Alpha0: return kb.digit0Key; case KeyCode.Alpha1: return kb.digit1Key; case KeyCode.Alpha2: return kb.digit2Key;
                case KeyCode.Alpha3: return kb.digit3Key; case KeyCode.Alpha4: return kb.digit4Key; case KeyCode.Alpha5: return kb.digit5Key;
                case KeyCode.Alpha6: return kb.digit6Key; case KeyCode.Alpha7: return kb.digit7Key; case KeyCode.Alpha8: return kb.digit8Key;
                case KeyCode.Alpha9: return kb.digit9Key;
            }
            return null;
        }
        public static bool Held(KeyCode k) { var c = Key(k); return c != null && c.isPressed; }
        public static bool Down(KeyCode k) { var c = Key(k); return c != null && c.wasPressedThisFrame; }
        public static bool MouseDown(int b) => Mouse.current != null && (b == 0 ? Mouse.current.leftButton.wasPressedThisFrame : Mouse.current.rightButton.wasPressedThisFrame);
        public static bool MouseHeld(int b) => Mouse.current != null && (b == 0 ? Mouse.current.leftButton.isPressed : Mouse.current.rightButton.isPressed);
        public static Vector2 MouseDelta() => Mouse.current != null ? Mouse.current.delta.ReadValue() * 0.05f : Vector2.zero;
#else
        public static bool Held(KeyCode k) => Input.GetKey(k);
        public static bool Down(KeyCode k) => Input.GetKeyDown(k);
        public static bool MouseDown(int b) => Input.GetMouseButtonDown(b);
        public static bool MouseHeld(int b) => Input.GetMouseButton(b);
        public static Vector2 MouseDelta() => new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
#endif
    }
}
