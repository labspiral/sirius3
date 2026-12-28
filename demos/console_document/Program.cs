using System.Globalization;

using SpiralLab.Sirius3.Document;
using SpiralLab.Sirius3.Entity;
using SpiralLab.Sirius3.Entity.Hatch;
using SpiralLab.Sirius3.IO;
using SpiralLab.Sirius3.Laser;
using SpiralLab.Sirius3.Marker;
using SpiralLab.Sirius3.PowerMeter;
using SpiralLab.Sirius3.Scanner.Rtc;
using SpiralLab.Sirius3.UI.WinForms;

namespace Demos
{
    internal static class Program
    {

        static IDocument document;
        static IRtc rtc;
        static ILaser laser;
        static IDInput dInExt1;
        static IDInput dInLaserPort;
        static IDOutput dOutExt1;
        static IDOutput dOutExt2;
        static IDOutput dOutLaserPort;
        static IPowerMeter powerMeter;
        static IMarker marker;

        static bool terminated = false;
        static bool documentLoaded;
        static Task<bool> marking = Task.FromResult(true);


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

            var context = SynchronizationContext.Current;
            bool initialized = false;
            try
            {
                SpiralLab.Sirius3.Core.Initialize();
                initialized = true;

                CreateDocument();
                CreateDevices();
                CreateEntities();
                ApplyPenValues();
                documentLoaded = true;

                RunConsole();
            }
            catch (Exception error)
            {
                Console.Error.WriteLine($"Document demo failed. {error.Message}");
                Environment.ExitCode = 1;
            }
            finally
            {
                if (initialized)
                {
                    try { DestroyDevices(); }
                    finally { SpiralLab.Sirius3.Core.Cleanup(); }
                }
                SynchronizationContext.SetSynchronizationContext(context);
            }
        }

        static void RunConsole()
        {
            while (!terminated)
            {
                Console.WriteLine("");
                Console.WriteLine("Console Document Demo - (c)SpiralLAB");
                Console.WriteLine("1. Marker start");
                Console.WriteLine("2. Marker stop");
                Console.WriteLine("3. Open document");
                Console.WriteLine("4. Save document");
                Console.WriteLine("V. Viewer");
                Console.WriteLine("E. Editor");
                Console.WriteLine("Q. Quit");
                Console.Write("Select Item : ");

                var key = Console.ReadKey().Key;
                if (key != ConsoleKey.D2 && key != ConsoleKey.Q &&
                    (!marking.IsCompleted || marker.IsBusy || document.IsSimulationWorking))
                {
                    Console.WriteLine("The document is busy. Stop the current job first.");
                    continue;
                }

                // WinForms may leave a context behind after the viewer or editor closes.
                if (key == ConsoleKey.D1 || key == ConsoleKey.D2 || key == ConsoleKey.Q)
                    SynchronizationContext.SetSynchronizationContext(null);

                switch (key)
                {
                    case ConsoleKey.D1:
                        Console.WriteLine("");
                        CreateMarkerStart();
                        break;
                    case ConsoleKey.D2:
                        Console.WriteLine("");
                        CreateMarkerStop();
                        break;
                    case ConsoleKey.D3:
                        {
                            Console.WriteLine("");
                            using var ofd = new OpenFileDialog();
                            ofd.Title = "Open Sirius3 File";
                            ofd.Filter = "sirius3 file (*.sirius3)|*.sirius3";
                            ofd.DefaultExt = "sirius3";
                            DialogResult result = ofd.ShowDialog();
                            if (result != DialogResult.OK)
                                break;
                            try
                            {
                                documentLoaded = document.ActOpen(ofd.FileName) && document.ActRegen() && marker.Ready(document);
                                if (!documentLoaded)
                                    Console.Error.WriteLine($"Could not open or prepare {ofd.FileName}.");
                            }
                            catch (Exception error)
                            {
                                documentLoaded = false;
                                Console.Error.WriteLine(error.Message);
                            }
                        }
                        break;
                    case ConsoleKey.D4:
                        {
                            Console.WriteLine("");
                            using var sfd = new SaveFileDialog();
                            sfd.Title = "Save Sirius3 File";
                            sfd.Filter = "sirius3 file (*.sirius3)|*.sirius3";
                            sfd.DefaultExt = "sirius3";
                            DialogResult result = sfd.ShowDialog();
                            if (result != DialogResult.OK)
                                break;
                            if (!document.ActSave(sfd.FileName))
                                Console.Error.WriteLine($"Could not save {sfd.FileName}.");
                        }
                        break;

                    case ConsoleKey.V:
                        {
                            Console.WriteLine("");
                            using var font = new Font("Segoe UI", 8.25F);
                            using var dynamicForm = new Form();
                            dynamicForm.SuspendLayout();
                            dynamicForm.AutoScaleDimensions = new SizeF(6F, 13F);
                            dynamicForm.AutoScaleMode = AutoScaleMode.Font;
                            dynamicForm.Font = font;
                            dynamicForm.Text = "ViewerControl - (c)SpiralLab";
                            dynamicForm.Size = new Size(800, 600);
                            dynamicForm.StartPosition = FormStartPosition.WindowsDefaultLocation;

                            var viewerControl = new SpiralLab.Sirius3.UI.WinForms.ViewerControl();
                            viewerControl.AliasName = "MyView";
                            dynamicForm.Controls.Add(viewerControl);
                            viewerControl.Dock = DockStyle.Fill;
                            viewerControl.Document = document;
                            dynamicForm.ResumeLayout(false);

                            Application.Run(dynamicForm);
                        }
                        break;

                    case ConsoleKey.E:
                        {
                            Console.WriteLine("");
                            using var font = new Font("Segoe UI", 8.25F);
                            using var dynamicForm = new Form();
                            dynamicForm.SuspendLayout();
                            dynamicForm.AutoScaleDimensions = new SizeF(6F, 13F);
                            dynamicForm.AutoScaleMode = AutoScaleMode.Font;
                            dynamicForm.Font = font;
                            dynamicForm.Text = "EditorControl - (c)SpiralLab";
                            dynamicForm.Size = new Size(800, 600);
                            dynamicForm.StartPosition = FormStartPosition.WindowsDefaultLocation;

                            var editorControl = new SpiralLab.Sirius3.UI.WinForms.EditorControl();
                            dynamicForm.Controls.Add(editorControl);
                            editorControl.Dock = DockStyle.Fill;
                            editorControl.Document = document;
                            dynamicForm.ResumeLayout(false);

                            Application.Run(dynamicForm);
                        }
                        break;

                    case ConsoleKey.Q:
                        terminated = CreateMarkerStop();
                        break;
                }
                Console.WriteLine("");
            }
        }

        /// <summary>
        /// Create Document
        /// </summary>
        static void CreateDocument()
        {
            document = DocumentFactory.CreateDefault();

            document.OnBeforeOpen += Document_OnBeforeOpen;
            document.OnAfterOpen += Document_OnAfterOpen;
            document.OnAfterSave += Document_OnAfterSave;
        }

        private static void Document_OnBeforeOpen(IDocument document)
        {
            documentLoaded = false;
        }

        private static void Document_OnAfterSave(IDocument document, string fileName)
        {
            Console.Title = $"Saved: {fileName}";
        }

        private static void Document_OnAfterOpen(IDocument document, string fileName)
        {
            documentLoaded = true;
            Console.Title = $"Opened: {fileName}";
        }

        /// <summary>
        /// Create Devices
        /// </summary>
        static void CreateDevices()
        {
            if (!EditorHelper.CreateDevices(out rtc, out laser, out dInExt1, out dInLaserPort,
                out dOutExt1, out dOutExt2, out dOutLaserPort, out powerMeter, out marker))
                throw new InvalidOperationException("Could not initialize the devices.");

            marker.OnStarted += Marker_OnStarted;
            marker.OnEnded += Marker_OnEnded;

            if (!marker.Ready(document, null, rtc, laser, powerMeter))
                throw new InvalidOperationException("Could not prepare the marker.");
        }

        /// <summary>
        /// Create Sample Entities
        /// </summary>
        static void CreateEntities()
        {
            var colors = SpiralLab.Sirius3.UI.Config.EntityPenColors;
            if (colors == null || colors.Length == 0)
                throw new InvalidOperationException("No entity pen colors are configured.");
            var color = colors[0];

            {
                var entity = EntityFactory.CreateDataMatrix("0123456789", EntityBarcode2DBase.Barcode2DCells.Dots, 10, 10);
                entity.PenColor = color;
                entity.CellDot.DotFactor = 2;
                entity.IsReversed = true;
                entity.Translate(0, 10);
                if (!document.ActAdd(entity))
                    throw new InvalidOperationException("Could not add the sample DataMatrix.");
            }

            {
                var entity = new EntitySiriusText("ocra.cxf", EntitySiriusText.LetterSpaces.Variable, 0.2, 0.5, 1, "0123456789", 2);
                entity.PenColor = color;
                var hatch = HatchFactory.CreateLine(90, 0.1);
                hatch.Joint = HatchJoints.Miter;
                hatch.Exclude = 0.05;
                hatch.IsZigZag = true;
                hatch.Order = HatchOrders.Descending;
                hatch.Sort = HatchSorts.Nearest;
                entity.HatchMarkOption = HatchMarkOptions.HatchFirst;
                entity.AddHatch(hatch);
                entity.Translate(0, -12.5);
                if (!document.ActAdd(entity))
                    throw new InvalidOperationException("Could not add the sample text.");
            }

            if (!document.ActRegen())
                throw new InvalidOperationException("Could not regenerate the sample document.");
        }

        static void ApplyPenValues()
        {
            {
                var color = SpiralLab.Sirius3.UI.Config.EntityPenColors[0];
                if (!document.FindByEntityPenColor(color, out var pen) || pen == null)
                    throw new InvalidOperationException("The sample entity pen is unavailable.");

                pen.Frequency = 50_000;
                pen.PulseWidth = 2;
                pen.Power = 2.0;
                pen.JumpSpeed = 500;
                pen.MarkSpeed = 500;

                pen.RasterMode = RasterModes.JumpAndShoot;
                pen.PixelTime = 200;
            }

            {
                var color = document.ActivePage.ActiveLayer.PenColor;
                if (!document.FindByLayerPenColor(color, out var pen) || pen == null)
                    throw new InvalidOperationException("The active layer pen is unavailable.");

                pen.IsSkyWritingEnabled = false;

                pen.IsALC = false;

                pen.IsVariablePolygonDelay = true;
                pen.VariablePolygonDelayEdgeLevel = 100;
            }
        }

        /// <summary>
        /// Marker Start
        /// </summary>
        static void CreateMarkerStart()
        {
            var page = document.Page;
            if (!documentLoaded || document.ActivePage == null || !marker.Reset() || !marker.Ready(document) ||
                !marker.IsReady || marker.Document != document || document.Page != page)
            {
                Console.Error.WriteLine("Check the document and marker before starting.");
                return;
            }

            // Keep the console available for Stop while the current page is being marked.
            marking = marker.Start(page);
        }

        /// <summary>
        /// Event fired when marker has started
        /// </summary>
        /// <param name="marker"></param>
        private static void Marker_OnStarted(IMarker marker)
        {
            Console.Title = $"Started ...";
        }

        /// <summary>
        /// Event fired when marker has ended
        /// </summary>
        /// <param name="marker"></param>
        /// <param name="success"></param>
        /// <param name="timeSpan"></param>
        private static void Marker_OnEnded(IMarker marker, bool success, TimeSpan? timeSpan)
        {
            if (success)
                Console.Title = timeSpan.HasValue ? $"Ended : {timeSpan.Value.TotalSeconds:F1} sec" : "Ended";
            else
                Console.Title = $"Failed";
        }

        /// <summary>
        /// Marker stop
        /// </summary>
        static bool CreateMarkerStop()
        {
            bool stopped = marker.Stop().GetAwaiter().GetResult();
            if (!stopped)
                Console.Error.WriteLine("The marker reported a stop failure.");
            if ((!marking.IsCompleted && (!stopped || !marking.Wait(1000))) || marker.IsBusy)
            {
                Console.Error.WriteLine("The marker is still running. Retry Stop before quitting.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Destroy Devices
        /// </summary>
        static void DestroyDevices()
        {
            if (!marking.IsCompleted)
            {
                SynchronizationContext.SetSynchronizationContext(null);
                try { CreateMarkerStop(); }
                catch (Exception error) { Console.Error.WriteLine($"Could not stop the marker. {error.Message}"); }
                try { marking.GetAwaiter().GetResult(); }
                catch (Exception error) { Console.Error.WriteLine(error.Message); }
            }

            if (marker != null)
            {
                marker.OnStarted -= Marker_OnStarted;
                marker.OnEnded -= Marker_OnEnded;
            }
            if (document != null)
            {
                document.OnBeforeOpen -= Document_OnBeforeOpen;
                document.OnAfterOpen -= Document_OnAfterOpen;
                document.OnAfterSave -= Document_OnAfterSave;
            }

            foreach (var resource in new IDisposable[] { marker, dInExt1, dInLaserPort, dOutExt1, dOutExt2,
                dOutLaserPort, powerMeter, laser, rtc, document })
            {
                try { resource?.Dispose(); }
                catch (Exception error)
                {
                    Console.Error.WriteLine($"Could not release {resource.GetType().Name}. {error.Message}");
                    Environment.ExitCode = 1;
                }
            }
        }
    }
}
