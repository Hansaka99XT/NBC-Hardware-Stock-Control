using System;
using System.Windows.Forms;
using Hansaka_017_GUI_CW_2026;

namespace WindowsFormsApp44
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new loginForm());
        }
    }
}