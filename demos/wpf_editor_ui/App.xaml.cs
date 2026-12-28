using System;
using System.Globalization;
using System.Threading;
using System.Windows;

namespace Demos
{
    /// <summary>WPF application host for the public-source Sirius3 editor controls.</summary>
    public partial class App : Application
    {
        private bool coreInitialized;
        private MainWindow demoWindow;

        /// <inheritdoc />
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string locale = "en-US";
            //string locale = "ko-KR";
            //string locale = "zh-CN";
            //string locale = "ja-JP";
            //string locale = "de-DE";
            //string locale = "vi-VN";
            //string locale = "es-ES";
            var culture = new CultureInfo(locale);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            try
            {
                bool licensed = SpiralLab.Sirius3.Core.Initialize();
                coreInitialized = true;
                if (!licensed)
                    throw new InvalidOperationException("This demo requires a valid Sirius3 license.");

                demoWindow = new MainWindow();
                MainWindow = demoWindow;
                demoWindow.Show();
            }
            catch (Exception exception)
            {
                if (demoWindow != null)
                {
                    try { await demoWindow.DisposeEditorAsync(); }
                    catch (Exception cleanupException) { System.Diagnostics.Trace.WriteLine(cleanupException); }
                }
                MessageBox.Show(exception.ToString(), "Sirius3 initialization failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(-1);
            }
        }

        /// <inheritdoc />
        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                if (coreInitialized)
                {
                    coreInitialized = false;
                    SpiralLab.Sirius3.Core.Cleanup();
                }
            }
            finally
            {
                base.OnExit(e);
            }
        }
    }
}
