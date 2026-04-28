using System;
using System.Drawing;
using System.Windows.Forms;

public class CropOverlay : Form
{
    private Point startPos;
    private Rectangle selection;
    private bool isSelecting = false;

    public CropOverlay()
    {
        this.WindowState = FormWindowState.Maximized;
        this.FormBorderStyle = FormBorderStyle.None;
        this.BackColor = Color.Black;
        this.Opacity = 0.40; // 40% darkness so you can see your desktop
        this.Cursor = Cursors.Cross;
        this.TopMost = true;         // 🔥 Force it to the front
        this.ShowInTaskbar = false;  // Hide it from the bottom bar
        this.DoubleBuffered = true;

        // This ensures the form is actually focused when it opens
        this.Load += (s, e) => { this.Activate(); };

        this.MouseDown += (s, e) => { isSelecting = true; startPos = e.Location; };
        this.MouseMove += (s, e) => {
            if (isSelecting)
            {
                selection = new Rectangle(
                    Math.Min(startPos.X, e.X), Math.Min(startPos.Y, e.Y),
                    Math.Abs(startPos.X - e.X), Math.Abs(startPos.Y - e.Y)
                );
                this.Invalidate(); // Redraw
            }
        };
        this.MouseUp += (s, e) => {
            isSelecting = false;
            PenController.SetCropArea(selection);
            // 🔥 SEND TO MOBILE
            PenController.SendCropToMobile(selection);
            this.Close();
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (isSelecting)
        {
            using (Pen pen = new Pen(Color.Cyan, 2))
            {
                e.Graphics.DrawRectangle(pen, selection);
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(50, 0, 255, 255)), selection);
            }
        }
    }
}