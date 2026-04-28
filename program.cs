using System;
using System.Windows.Forms;

namespace Omnipad
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 🔥 FIXED: Changed 'mainprogram' to 'Form1'
            Application.Run(new Form1());
        }
    }
}