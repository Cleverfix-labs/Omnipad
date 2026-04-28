using System;
using System.Runtime.InteropServices;

public static class Trackpad
{
    // --- Win32 Setup ---
    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

    [StructLayout(LayoutKind.Sequential)]
    struct INPUT { public uint type; public MOUSEINPUT mi; }

    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT
    {
        public int dx; public int dy; public uint mouseData;
        public uint dwFlags; public uint time; public IntPtr dwExtraInfo;
    }

    // --- Constants ---
    const uint INPUT_MOUSE = 0;
    const uint MOUSEEVENTF_MOVE = 0x0001;
    const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    const uint MOUSEEVENTF_LEFTUP = 0x0004;
    const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    const uint MOUSEEVENTF_WHEEL = 0x0800;
    const uint MOUSEEVENTF_HWHEEL = 0x1000;

    const uint KEYEVENTF_KEYUP = 0x0002;

    // --- Logic Variables ---
    private static float smoothX = 0, smoothY = 0;
    private const float SENSITIVITY = 1.2f;
    private const float LERP_FACTOR = 0.9f;

    private static float vAccumulator = 0;
    private static float hAccumulator = 0;
    private const float SCROLL_THRESHOLD = 0.5f;

    // 🔥 NEW: State tracking for Alt+Tab session
    private static bool _isAltHeld = false;

    // --- PUBLIC METHODS ---

    public static void Move(float x, float y)
    {
        float tx = x * SENSITIVITY;
        float ty = y * SENSITIVITY;
        smoothX = (tx * LERP_FACTOR) + (smoothX * (1 - LERP_FACTOR));
        smoothY = (ty * LERP_FACTOR) + (smoothY * (1 - LERP_FACTOR));

        SendMouseInput((int)Math.Round(smoothX), (int)Math.Round(smoothY), MOUSEEVENTF_MOVE, 0);
        smoothX = 0; smoothY = 0;
    }

    public static void LeftClick() => SendMouseInput(0, 0, MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, 0);
    public static void RightClick() => SendMouseInput(0, 0, MOUSEEVENTF_RIGHTDOWN | MOUSEEVENTF_RIGHTUP, 0);
    public static void DragStart() => SendMouseInput(0, 0, MOUSEEVENTF_LEFTDOWN, 0);
    public static void DragEnd() => SendMouseInput(0, 0, MOUSEEVENTF_LEFTUP, 0);

    public static void Scroll(float delta)
    {
        vAccumulator += delta;
        if (Math.Abs(vAccumulator) >= SCROLL_THRESHOLD)
        {
            int ticks = (int)(vAccumulator * -45);
            SendMouseInput(0, 0, MOUSEEVENTF_WHEEL, (uint)ticks);
            vAccumulator = 0;
        }
    }

    public static void HorizontalScroll(float delta)
    {
        hAccumulator += delta;
        if (Math.Abs(hAccumulator) >= SCROLL_THRESHOLD)
        {
            int ticks = (int)(hAccumulator * 45);
            SendMouseInput(0, 0, MOUSEEVENTF_HWHEEL, (uint)ticks);
            hAccumulator = 0;
        }
    }

    public static void ZoomIn()
    {
        Keyboard.Modifier("CTRL", true);
        SendMouseInput(0, 0, MOUSEEVENTF_WHEEL, 120);
        Keyboard.Modifier("CTRL", false);
    }

    public static void ZoomOut()
    {
        Keyboard.Modifier("CTRL", true);
        SendMouseInput(0, 0, MOUSEEVENTF_WHEEL, unchecked((uint)-120));
        Keyboard.Modifier("CTRL", false);
    }

    // --- Three-Finger Gesture Methods ---

    public static void TaskView()
    {
        Keyboard.Modifier("WIN", true);
        keybd_event(0x09, 0, 0, 0); // Tab Down
        keybd_event(0x09, 0, KEYEVENTF_KEYUP, 0); // Tab Up
        Keyboard.Modifier("WIN", false);
    }

    public static void ShowDesktop()
    {
        Keyboard.Modifier("WIN", true);
        keybd_event(0x44, 0, 0, 0); // D Down
        keybd_event(0x44, 0, KEYEVENTF_KEYUP, 0); // D Up
        Keyboard.Modifier("WIN", false);
    }

    public static void NavRight()
    {
        // Start the Alt session if it's not already active
        if (!_isAltHeld)
        {
            Keyboard.Modifier("ALT", true);
            _isAltHeld = true;
        }

        // Tap Tab to move right in the switcher
        keybd_event(0x09, 0, 0, 0);
        keybd_event(0x09, 0, KEYEVENTF_KEYUP, 0);
    }

    public static void NavLeft()
    {
        if (!_isAltHeld)
        {
            Keyboard.Modifier("ALT", true);
            _isAltHeld = true;
        }

        // Hold Shift + Tap Tab to move left
        Keyboard.Modifier("SHIFT", true);
        keybd_event(0x09, 0, 0, 0);
        keybd_event(0x09, 0, KEYEVENTF_KEYUP, 0);
        Keyboard.Modifier("SHIFT", false);
    }

    public static void FinalizeAppSwitch()
    {
        // Only release Alt if we are actually holding it
        if (_isAltHeld)
        {
            Keyboard.Modifier("ALT", false);
            _isAltHeld = false;
        }
    }

    // --- CORE SENDER ---
    private static void SendMouseInput(int x, int y, uint flags, uint data)
    {
        INPUT[] inputs = new INPUT[1];
        inputs[0].type = INPUT_MOUSE;
        inputs[0].mi = new MOUSEINPUT
        {
            dx = x,
            dy = y,
            dwFlags = flags,
            mouseData = data,
            time = 0,
            dwExtraInfo = IntPtr.Zero
        };
        SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
    }
}