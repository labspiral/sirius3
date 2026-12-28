using System.Globalization;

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

            string locale = "en-US";
            //string locale = "ko-KR";
            //string locale = "zh-CN";
            //string locale = "ja-JP";
            //string locale = "de-DE";
            //string locale = "vi-VN";
            //string locale = "es-ES";
            var cultureInfo = new CultureInfo(locale);
            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;

            // The application owns Core. The form owns the editor and its devices.
            // 앱에서 Core를 관리하고 폼에서 편집기와 장치를 관리합니다.
            SpiralLab.Sirius3.Core.Initialize();
            try
            {
                Application.Run(new Form1());
            }
            finally
            {
                SpiralLab.Sirius3.Core.Cleanup();
            }
        }
    }
}
