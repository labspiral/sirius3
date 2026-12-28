using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace Demos
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
#if NET8_0_OR_GREATER
            ApplicationConfiguration.Initialize();
#endif
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SpiralLab.Sirius3.Core.Initialize();
            try
            {
                using (var form = new Form1())
                    Application.Run(form);
            }
            finally
            {
                SpiralLab.Sirius3.Core.Cleanup();
            }
        }
    }
}