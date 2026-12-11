using System;
using System.Windows.Forms;
using etlc_rms.Views.Shell;

namespace etlc_rms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new StartupPlaceholderForm());
        }
    }
}
