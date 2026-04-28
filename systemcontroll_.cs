using System;
using System.Management; // Ensure you have installed the NuGet package for this!

public static class SystemControl
{
    public static void SetBrightness(int level)
    {
        // 1. Force the level to be within 0-100 to avoid WMI crashes
        if (level < 0) level = 0;
        if (level > 100) level = 100;

        try
        {
            // Use full namespace to avoid "ManagementScope is ambiguous" errors
            System.Management.ManagementScope scope = new System.Management.ManagementScope(@"\\.\root\wmi");
            System.Management.SelectQuery query = new System.Management.SelectQuery("WmiMonitorBrightnessMethods");

            using (System.Management.ManagementObjectSearcher searcher = new System.Management.ManagementObjectSearcher(scope, query))
            {
                using (System.Management.ManagementObjectCollection instances = searcher.Get())
                {
                    foreach (System.Management.ManagementObject instance in instances)
                    {
                        // uint.MaxValue is the timeout, (byte)level is the actual brightness
                        instance.InvokeMethod("WmiSetBrightness", new object[] { uint.MaxValue, (byte)level });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Brightness Error: {ex.Message}");
        }
    }

    // Keep your Volume logic here too...
    private static int lastVolume = 50;
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

    public static void UpdateVolume(int newLevel)
    {
        if (newLevel > lastVolume) keybd_event(0xAF, 0, 0, 0); // Up
        else if (newLevel < lastVolume) keybd_event(0xAE, 0, 0, 0); // Down
        lastVolume = newLevel;
    }
}