using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasAkhir.View;
using System.Runtime.InteropServices;

namespace TugasAkhir
{
    internal static class Program
    {
        // Try Per-Monitor v2 awareness on Windows 10+, fallback to legacy API
        private static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")] 
        private static extern bool SetProcessDpiAwarenessContext(IntPtr dpiFlag);

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // try to enable Per Monitor V2 first (Windows 10+). If it fails, call legacy API.
                try
                {
                    SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
                }
                catch
                {
                    // fallback for older OS
                    try { SetProcessDPIAware(); } catch { }
                }
            }
            catch { }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ListFilm());
        }
    }
}
