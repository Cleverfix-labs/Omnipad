using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;

namespace Omnipad
{
    public partial class Form1 : Form
    {
        private UdpClient listener;
        private bool isRunning = true;
        private int port = 8080;

        public Form1()
        {
            InitializeComponent();

            // Apply Omni Theme to the Window
            this.BackColor = Color.FromArgb(10, 14, 23); // #0A0E17
            this.ForeColor = Color.White;
            this.Text = "Omni Pad Server Pro";

            // --- ADDED BRANDING SECTION ---
            Label lblBranding = new Label();
            lblBranding.AutoSize = false;
            lblBranding.Size = new Size(this.ClientSize.Width, 40);
            lblBranding.Location = new Point(0, this.ClientSize.Height - 45);
            lblBranding.TextAlign = ContentAlignment.MiddleCenter;

            // Set your Initiative and Name here
            lblBranding.Text = "Cleverfix Labs\nDeveloped by Vishal Kanani";

            lblBranding.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblBranding.ForeColor = Color.FromArgb(150, 150, 150); // Subtle Gray
            this.Controls.Add(lblBranding);
            lblBranding.BringToFront();
            // ------------------------------

            // Start the Server Engine in the background
            Task.Run(() => StartServer());
        }

        private void StartServer()
        {
            string localIP = GetLocalIPAddress();

            // Update UI with QR and IP info
            this.Invoke((MethodInvoker)delegate {
                DisplayQRCode(localIP, port);
                lblStatus.Text = $"Listening on {localIP}:{port}";
            });

            try
            {
                listener = new UdpClient(port);
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

                while (isRunning)
                {
                    byte[] data = listener.Receive(ref remoteEP);

                    // Update contact for Pen features
                    PenController.UpdateMobileContact(remoteEP, listener);

                    string receivedMsg = Encoding.UTF8.GetString(data).Trim();

                    // ── PING/PONG Logic ──────────
                    if (receivedMsg == "PING")
                    {
                        byte[] pong = Encoding.UTF8.GetBytes("PONG");
                        listener.Send(pong, pong.Length, remoteEP);
                        continue;
                    }

                    // Process the command
                    ParseAndExecute(receivedMsg);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Server Error: " + ex.Message);
            }
        }

        private void DisplayQRCode(string ip, int port)
        {
            try
            {
                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode($"{ip}:{port}", QRCodeGenerator.ECCLevel.Q);
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        // Using your Omni Blue for the QR modules
                        picQRCode.Image = qrCode.GetGraphic(20, Color.FromArgb(8, 232, 255), Color.FromArgb(10, 14, 23), true);
                        picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch { }
        }

        private void ParseAndExecute(string msg)
        {
            try
            {
                if (string.IsNullOrEmpty(msg)) return;

                string[] p = msg.Split(':');
                string action = p[0];

                if (action.StartsWith("INK_") || action.StartsWith("PEN_"))
                {
                    PenCommandHandler.Process(action, p);
                    return;
                }

                switch (action)
                {
                    case "VOL":
                        if (p.Length > 1 && int.TryParse(p[1], out int volVal))
                            SystemControl.UpdateVolume(volVal);
                        break;

                    case "BRIGHT":
                        if (p.Length > 1 && int.TryParse(p[1], out int brightVal))
                            SystemControl.SetBrightness(brightVal);
                        break;

                    case "START_CROP":
                        System.Threading.Thread cropThread = new System.Threading.Thread(() => {
                            Application.EnableVisualStyles();
                            Application.Run(new CropOverlay());
                        });
                        cropThread.SetApartmentState(System.Threading.ApartmentState.STA);
                        cropThread.Start();
                        break;

                    case "MOVE":
                        if (p.Length > 1)
                        {
                            string[] coords = p[1].Split(',');
                            Trackpad.Move(float.Parse(coords[0]), float.Parse(coords[1]));
                        }
                        break;

                    case "L_CLICK": Trackpad.LeftClick(); break;
                    case "R_CLICK": Trackpad.RightClick(); break;
                    case "SCROLL": Trackpad.Scroll(float.Parse(p[1])); break;
                    case "H_SCROLL": Trackpad.HorizontalScroll(float.Parse(p[1])); break;
                    case "SCROLL_UP": Trackpad.Scroll(1f); break;
                    case "SCROLL_DOWN": Trackpad.Scroll(-1f); break;
                    case "SCROLL_LEFT": Trackpad.HorizontalScroll(-1f); break;
                    case "SCROLL_RIGHT": Trackpad.HorizontalScroll(1f); break;
                    case "DRAG_START": Trackpad.DragStart(); break;
                    case "DRAG_END": Trackpad.DragEnd(); break;
                    case "ZOOM_IN": Trackpad.ZoomIn(); break;
                    case "ZOOM_OUT": Trackpad.ZoomOut(); break;

                    case "NAV_LEFT": Trackpad.NavLeft(); break;
                    case "NAV_RIGHT": Trackpad.NavRight(); break;
                    case "FINALIZE_SWITCH": Trackpad.FinalizeAppSwitch(); break;

                    case "KEY":
                    case "SYNC_TEXT":
                        if (p.Length > 1) Keyboard.TypeText(p[1]);
                        break;

                    case "BACKSPACE": Keyboard.Backspace(); break;
                    case "FINALIZE": Keyboard.Enter(); break;
                    case "ESC": Keyboard.Esc(); break;
                    case "TAB": Keyboard.Tab(); break;
                    case "INSERT": Keyboard.Insert(); break;
                    case "HOME": Keyboard.Home(); break;
                    case "END": Keyboard.End(); break;
                    case "PAGE_UP": Keyboard.PageUp(); break;
                    case "PAGE_DOWN": Keyboard.PageDown(); break;
                    case "PRTSC": Keyboard.PrintScreen(); break;
                    case "WIN_KEY": Keyboard.Win(); break;
                    case "UP": Keyboard.ArrowUp(); break;
                    case "DOWN": Keyboard.ArrowDown(); break;
                    case "LEFT": Keyboard.ArrowLeft(); break;
                    case "RIGHT": Keyboard.ArrowRight(); break;
                    case "TASK_VIEW": Keyboard.TaskView(); break;
                    case "SWITCH_APP": Keyboard.SwitchApp(); break;
                    case "SHOW_DESKTOP": Keyboard.ShowDesktop(); break;
                    case "SEARCH": Keyboard.Search(); break;
                    case "ACTION_CENTER": Keyboard.ActionCenter(); break;
                    case "DESKTOP_LEFT": Keyboard.DesktopLeft(); break;
                    case "DESKTOP_RIGHT": Keyboard.DesktopRight(); break;

                    case "MOD":
                        if (p.Length > 2) Keyboard.Modifier(p[1], p[2] == "ON");
                        break;

                    case "OPEN_OSK":
                        try { System.Diagnostics.Process.Start("cmd.exe", "/c start tabtip.exe"); }
                        catch { System.Diagnostics.Process.Start("osk.exe"); }
                        break;

                    default:
                        if (action.StartsWith("F"))
                        {
                            if (int.TryParse(action.Substring(1), out int fNum))
                            {
                                bool isFnMode = p.Length > 1 && p[1] == "TRUE";
                                Keyboard.HandleFunctionKey(fNum, isFnMode);
                            }
                        }
                        break;
                }
            }
            catch { }
        }

        private string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork && !ip.ToString().StartsWith("127."))
                    return ip.ToString();
            }
            return "127.0.0.1";
        }

        private Label lblStatus;
        private PictureBox picQRCode;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblStatus = new System.Windows.Forms.Label();
            this.picQRCode = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).BeginInit();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(20, 20);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(300, 32);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Waiting for connection...";
            // 
            // picQRCode
            // 
            this.picQRCode.Location = new System.Drawing.Point(50, 60);
            this.picQRCode.Name = "picQRCode";
            this.picQRCode.Size = new System.Drawing.Size(300, 300);
            this.picQRCode.TabIndex = 1;
            this.picQRCode.TabStop = false;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(400, 450);
            this.Controls.Add(this.picQRCode);
            this.Controls.Add(this.lblStatus);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Omni Pad Server Pro";
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}