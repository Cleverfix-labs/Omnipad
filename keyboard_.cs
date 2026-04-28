using System;
using System.Runtime.InteropServices;

public static class Keyboard
{
    [DllImport("user32.dll")]
    static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

    [DllImport("user32.dll")]
    static extern short VkKeyScan(char ch);

    const uint KEYEVENTF_KEYUP = 0x0002;

    // --- Virtual Keys ---
    const byte VK_LWIN = 0x5B;
    const byte VK_TAB = 0x09;
    const byte VK_MENU = 0x12;
    const byte VK_CONTROL = 0x11;
    const byte VK_SHIFT = 0x10;
    const byte VK_BACK = 0x08;
    const byte VK_RETURN = 0x0D;
    const byte VK_HOME = 0x24;
    const byte VK_END = 0x23;
    const byte VK_LEFT = 0x25;
    const byte VK_UP = 0x26;
    const byte VK_RIGHT = 0x27;
    const byte VK_DOWN = 0x28;

    const byte VK_VOLUME_MUTE = 0xAD;
    const byte VK_VOLUME_DOWN = 0xAE;
    const byte VK_VOLUME_UP = 0xAF;

    // --- BASIC KEYS ---
    public static void Backspace() => Tap(VK_BACK);
    public static void Enter() => Tap(VK_RETURN);
    public static void Esc() => Tap(0x1B);
    public static void Tab() => Tap(VK_TAB);
    public static void Insert() => Tap(0x2D);
    public static void Home() => Tap(VK_HOME);
    public static void End() => Tap(VK_END);
    public static void PageUp() => Tap(0x21);
    public static void PageDown() => Tap(0x22);
    public static void PrintScreen() => Tap(0x2C);
    public static void Win() => Tap(VK_LWIN);

    public static void ArrowUp() => Tap(VK_UP);
    public static void ArrowDown() => Tap(VK_DOWN);
    public static void ArrowLeft() => Tap(VK_LEFT);
    public static void ArrowRight() => Tap(VK_RIGHT);

    // --- TEXT INPUT ---
    public static void TypeText(string text)
    {
        foreach (char c in text)
            SimulateKeyPress(c);
    }

    private static void SimulateKeyPress(char c)
    {
        short vk = VkKeyScan(c);
        byte vkey = (byte)(vk & 0xff);
        bool shift = (vk >> 8 & 1) == 1;

        if (shift) keybd_event(VK_SHIFT, 0, 0, 0);

        keybd_event(vkey, 0, 0, 0);
        keybd_event(vkey, 0, KEYEVENTF_KEYUP, 0);

        if (shift) keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYUP, 0);
    }

    // --- MODIFIERS ---
    public static void Modifier(string key, bool enable)
    {
        byte vk = key switch
        {
            "CTRL" => VK_CONTROL,
            "ALT" => VK_MENU,
            "WIN" => VK_LWIN,
            "SHIFT" => VK_SHIFT,
            _ => 0
        };

        if (vk == 0) return;

        keybd_event(vk, 0, enable ? 0 : KEYEVENTF_KEYUP, 0);
    }

    // --- COMBINATIONS ---
    public static void Combo(byte k1, byte k2)
    {
        keybd_event(k1, 0, 0, 0);
        keybd_event(k2, 0, 0, 0);

        keybd_event(k2, 0, KEYEVENTF_KEYUP, 0);
        keybd_event(k1, 0, KEYEVENTF_KEYUP, 0);
    }

    public static void TaskView() => Combo(VK_LWIN, VK_TAB);
    public static void SwitchApp() => Combo(VK_MENU, VK_TAB);
    public static void ShowDesktop() => Combo(VK_LWIN, (byte)'D');
    public static void Search() => Combo(VK_LWIN, (byte)'S');
    public static void ActionCenter() => Combo(VK_LWIN, (byte)'A');

    public static void DesktopLeft()
    {
        keybd_event(VK_CONTROL, 0, 0, 0);
        keybd_event(VK_LWIN, 0, 0, 0);
        Tap(VK_LEFT);
        keybd_event(VK_LWIN, 0, KEYEVENTF_KEYUP, 0);
        keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, 0);
    }

    public static void DesktopRight()
    {
        keybd_event(VK_CONTROL, 0, 0, 0);
        keybd_event(VK_LWIN, 0, 0, 0);
        Tap(VK_RIGHT);
        keybd_event(VK_LWIN, 0, KEYEVENTF_KEYUP, 0);
        keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, 0);
    }

    // --- FUNCTION KEYS ---
    public static void HandleFunctionKey(int fNum, bool isFnMode)
    {
        if (isFnMode)
        {
            switch (fNum)
            {
                case 1: Tap(VK_VOLUME_MUTE); break;
                case 2: Tap(VK_VOLUME_DOWN); break;
                case 3: Tap(VK_VOLUME_UP); break;
                case 4: Combo(VK_MENU, 0x73); break;
            }
        }
        else
        {
            byte fVk = (byte)(0x6F + fNum);
            Tap(fVk);
        }
    }

    // --- HELPER ---
    private static void Tap(byte key)
    {
        keybd_event(key, 0, 0, 0);
        keybd_event(key, 0, KEYEVENTF_KEYUP, 0);
    }
}