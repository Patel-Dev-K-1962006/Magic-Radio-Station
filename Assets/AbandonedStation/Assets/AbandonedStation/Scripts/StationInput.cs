using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace AbandonedStation
{
    /// Input wrapper: works with the old Input Manager, the new Input System, or both.
    public static class StationInput
    {
#if ENABLE_INPUT_SYSTEM
        public static Vector2 Move()
        {
            var k = Keyboard.current;
            if (k == null) return Vector2.zero;
            return new Vector2(
                (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f),
                (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f));
        }
        public static Vector2 Look() { var m = Mouse.current; return m == null ? Vector2.zero : m.delta.ReadValue() * 0.1f; }
        public static bool Sprint { get { return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed; } }
        public static bool Key1Down { get { return Keyboard.current != null && Keyboard.current.digit1Key.wasPressedThisFrame; } }
        public static bool Key2Down { get { return Keyboard.current != null && Keyboard.current.digit2Key.wasPressedThisFrame; } }
        public static bool Key3Down { get { return Keyboard.current != null && Keyboard.current.digit3Key.wasPressedThisFrame; } }
        public static bool Key0Down { get { return Keyboard.current != null && Keyboard.current.digit0Key.wasPressedThisFrame; } }
        public static bool EscapePressed { get { return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame; } }
        public static bool ClickPressed { get { return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame; } }
        public static bool InteractPressed
        {
            get
            {
                return (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                    || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            }
        }
#else
        public static Vector2 Move()
        {
            return new Vector2(
                (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f),
                (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f));
        }
        public static Vector2 Look() { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); }
        public static bool Sprint { get { return Input.GetKey(KeyCode.LeftShift); } }
        public static bool Key1Down { get { return Input.GetKeyDown(KeyCode.Alpha1); } }
        public static bool Key2Down { get { return Input.GetKeyDown(KeyCode.Alpha2); } }
        public static bool Key3Down { get { return Input.GetKeyDown(KeyCode.Alpha3); } }
        public static bool Key0Down { get { return Input.GetKeyDown(KeyCode.Alpha0); } }
        public static bool EscapePressed { get { return Input.GetKeyDown(KeyCode.Escape); } }
        public static bool ClickPressed { get { return Input.GetMouseButtonDown(0); } }
        public static bool InteractPressed { get { return Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0); } }
#endif
    }
}
