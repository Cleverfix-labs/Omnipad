public static class PenCommandHandler
{
    public static void Process(string action, string[] p)
    {
        if (action == "INK_UP") { PenController.Up(); return; }

        // Safety check: ensure we have at least X and Y
        if (p.Length < 3) return;

        float x = float.Parse(p[1]);
        float y = float.Parse(p[2]);

        if (action == "INK_DOWN") PenController.Down(x, y);
        else if (action == "INK_MOVE") PenController.Move(x, y);
        else if (action == "PEN_SIZE") PenController.SetSize((int)x, (int)y);
    }
}