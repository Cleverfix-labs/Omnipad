using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net;
using System.Net.Sockets;
using System.Text;

public static class PenController
{
    // --- Win32 API Setup ---
    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    struct INPUT { public uint type; public MOUSEINPUT mi; }

    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT
    {
        public int dx; public int dy; public uint mouseData;
        public uint dwFlags; public uint time; public IntPtr dwExtraInfo;
    }

    const uint INPUT_MOUSE = 0;
    const uint MOUSEEVENTF_MOVE = 0x0001;
    const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    const uint MOUSEEVENTF_LEFTUP = 0x0004;
    const uint MOUSEEVENTF_ABSOLUTE = 0x8000;

    // --- State Variables ---
    private static float _pW = 1, _pH = 1;
    private static Rectangle _cropArea = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);

    // --- Persistence & Communication ---
    private static IPEndPoint _lastMobileEndPoint;
    private static UdpClient _serverReference;

    // Call this in your main loop: PenController.UpdateMobileContact(remoteEP, udpServer);
    public static void UpdateMobileContact(IPEndPoint ep, UdpClient client)
    {
        _lastMobileEndPoint = ep;
        _serverReference = client;
    }

    // --- Dynamic Crop Sync ---
    public static void SendCropToMobile(Rectangle rect)
    {
        if (_lastMobileEndPoint == null || _serverReference == null)
        {
            Console.WriteLine("⚠️ Coordination Warning: No phone contact stored. Mapping works, but phone UI won't sync.");
            return;
        }

        try
        {
            // Format: CROP:X:Y:Width:Height
            string msg = $"CROP:{rect.X}:{rect.Y}:{rect.Width}:{rect.Height}";
            byte[] data = Encoding.UTF8.GetBytes(msg);

            // Send back to the phone's dynamic IP and Port
            _serverReference.Send(data, data.Length, _lastMobileEndPoint);
            Console.WriteLine($"✅ Coordination Synced: {msg}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Sync Failed: {ex.Message}");
        }
    }

    // --- Configuration ---
    public static void SetSize(int w, int h)
    {
        _pW = w;
        _pH = h;
    }

    public static void SetCropArea(Rectangle area)
    {
        _cropArea = area;
    }

    // --- Execution Methods ---
    public static void Down(float x, float y) => Send(x, y, MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE | MOUSEEVENTF_LEFTDOWN);

    public static void Move(float x, float y) => Send(x, y, MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE);

    public static void Up() => Send(0, 0, MOUSEEVENTF_LEFTUP);

    // --- The Calculation Engine ---
    private static void Send(float x, float y, uint flags)
    {
        // 1. Map Phone coordinate to Crop area
        float monitorX = x;
        float monitorY = y;

        var screenBounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
        float screenW = screenBounds.Width;
        float screenH = screenBounds.Height;

        // 2. Convert to Windows Absolute (0-65535)
        int absX = (int)((monitorX / screenW) * 65535);
        int absY = (int)((monitorY / screenH) * 65535);

        INPUT[] inputs = new INPUT[1];
        inputs[0].type = INPUT_MOUSE;
        inputs[0].mi = new MOUSEINPUT
        {
            dx = absX,
            dy = absY,
            dwFlags = flags,
            mouseData = 0,
            time = 0,
            dwExtraInfo = IntPtr.Zero
        };

        SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
    }
}