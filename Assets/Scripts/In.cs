using UnityEngine;
using UnityEngine.InputSystem;

/// Keyboard, mouse and gamepad in one place.
public static class In
{
#if GNOMON_TEST
    public static Vector2 BotMove; public static bool BotAttack, BotDash, BotLamp, BotUse, BotAny, BotSwap, BotPause, BotMight, BotThrow, BotPlant, BotRoad, BotBlast, BotFall, BotLast; public static int BotNum = -1;
    static Keyboard K => null; static Mouse M => null; static Gamepad G => null;   // the test player must not react to whoever is at the desk
#else
    public const bool BotAny = false; const bool BotAttack = false, BotDash = false, BotLamp = false, BotUse = false, BotSwap = false, BotPause = false, BotMight = false, BotThrow = false, BotPlant = false, BotRoad = false, BotBlast = false, BotFall = false, BotLast = false; const int BotNum = -1;
    static Vector2 BotMove => Vector2.zero;
    static Keyboard K => Keyboard.current; static Mouse M => Mouse.current; static Gamepad G => Gamepad.current;
#endif
    static bool Key(params Key[] keys) { if (K != null) foreach (var k in keys) if (K[k].wasPressedThisFrame) return true; return false; }

    public static Vector2 Move
    {
        get
        {
            var v = Vector2.zero;
            if (K != null)
            {
                if (K.wKey.isPressed || K.upArrowKey.isPressed) v.y++; if (K.sKey.isPressed || K.downArrowKey.isPressed) v.y--;
                if (K.dKey.isPressed || K.rightArrowKey.isPressed) v.x++; if (K.aKey.isPressed || K.leftArrowKey.isPressed) v.x--;
            }
            if (G != null) v += G.leftStick.ReadValue();
            return v;
        }
    }
    /// The direction to walk in, seen from the camera.
    public static Vector3 Walk(float yaw)
    {
        var v = Vector2.ClampMagnitude(Move, 1); return Quaternion.Euler(0, yaw, 0) * new Vector3(v.x, 0, v.y) + new Vector3(BotMove.x, 0, BotMove.y);
    }
    /// How far to turn the camera, in degrees.
    public static Vector2 Look
    {
        get
        {
            var v = Vector2.zero; if (M != null && Cursor.lockState == CursorLockMode.Locked) v += M.delta.ReadValue() * .11f;
            if (G != null) v += G.rightStick.ReadValue() * 150 * Time.unscaledDeltaTime; return v;
        }
    }
    public static bool Attack => BotAttack || Key(UnityEngine.InputSystem.Key.Space, UnityEngine.InputSystem.Key.J) || M != null && M.leftButton.wasPressedThisFrame || G != null && G.buttonWest.wasPressedThisFrame;
    public static bool Dash => BotDash || Key(UnityEngine.InputSystem.Key.LeftShift, UnityEngine.InputSystem.Key.K) || G != null && G.buttonSouth.wasPressedThisFrame;
    public static bool Lamp => BotLamp || Key(UnityEngine.InputSystem.Key.F, UnityEngine.InputSystem.Key.L) || M != null && M.rightButton.wasPressedThisFrame || G != null && G.buttonNorth.wasPressedThisFrame;
    public static bool Use => BotUse || Key(UnityEngine.InputSystem.Key.E, UnityEngine.InputSystem.Key.Enter) || G != null && G.buttonEast.wasPressedThisFrame;
    public static bool Cycle => Key(UnityEngine.InputSystem.Key.Q, UnityEngine.InputSystem.Key.Tab) || G != null && G.rightShoulder.wasPressedThisFrame;
    /// The weapon's own power.
    public static bool Might => BotMight || Key(UnityEngine.InputSystem.Key.C, UnityEngine.InputSystem.Key.V) || M != null && M.middleButton.wasPressedThisFrame || G != null && G.leftTrigger.wasPressedThisFrame;
    /// Throws the axe, or calls it back from wherever it is.
    public static bool Throw => BotThrow || Key(UnityEngine.InputSystem.Key.G) || G != null && G.rightTrigger.wasPressedThisFrame;
    public static bool Plant => BotPlant || Key(UnityEngine.InputSystem.Key.H) || G != null && G.dpad.down.wasPressedThisFrame;
    public static bool Road => BotRoad || Key(UnityEngine.InputSystem.Key.B) || G != null && G.dpad.up.wasPressedThisFrame;
    /// The axe's own attacks.
    public static bool Blast => BotBlast || Key(UnityEngine.InputSystem.Key.X) || G != null && G.leftStickButton.wasPressedThisFrame;
    public static bool Skyfall => BotFall || Key(UnityEngine.InputSystem.Key.Z) || G != null && G.rightStickButton.wasPressedThisFrame;
    public static bool LastStorm => BotLast || Key(UnityEngine.InputSystem.Key.T) || G != null && G.selectButton.wasPressedThisFrame;
    public static bool Clicked => M != null && M.leftButton.wasPressedThisFrame; public static bool Moved => M != null && (M.delta.ReadValue().sqrMagnitude > .1f || Clicked);
    public static bool Over(RectTransform r) => M != null && RectTransformUtility.RectangleContainsScreenPoint(r, M.position.ReadValue(), null);
    public static bool Swap => BotSwap || Key(UnityEngine.InputSystem.Key.R) || G != null && G.leftShoulder.wasPressedThisFrame;
    public static bool Pause => BotPause || Key(UnityEngine.InputSystem.Key.Escape, UnityEngine.InputSystem.Key.P) || G != null && G.startButton.wasPressedThisFrame;
    public static bool Num(int i) => BotNum == i || K != null && K[UnityEngine.InputSystem.Key.Digit1 + i].wasPressedThisFrame;
    public static bool Any => BotAny || K != null && K.anyKey.wasPressedThisFrame || M != null && M.leftButton.wasPressedThisFrame || G != null && (G.buttonSouth.wasPressedThisFrame || G.startButton.wasPressedThisFrame);
    public static bool Left => Key(UnityEngine.InputSystem.Key.A, UnityEngine.InputSystem.Key.LeftArrow) || G != null && G.dpad.left.wasPressedThisFrame;
    public static bool Right => Key(UnityEngine.InputSystem.Key.D, UnityEngine.InputSystem.Key.RightArrow) || G != null && G.dpad.right.wasPressedThisFrame;
    public static bool Up => Key(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.UpArrow) || G != null && G.dpad.up.wasPressedThisFrame;
    public static bool BotDown;
    public static bool Down => BotDown || Key(UnityEngine.InputSystem.Key.S, UnityEngine.InputSystem.Key.DownArrow) || G != null && G.dpad.down.wasPressedThisFrame;
}
