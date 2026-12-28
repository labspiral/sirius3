using System;
using SpiralLab.Sirius3.Document;
using SpiralLab.Sirius3.Scanner;
using SpiralLab.Sirius3.IO;
using SpiralLab.Sirius3.Scanner.Rtc;
using SpiralLab.Sirius3.PowerMeter;
using SpiralLab.Sirius3.Laser;
using SpiralLab.Sirius3.Marker;
using SpiralLab.Sirius3.Entity;
using System.Text;
using SpiralLab.Sirius3.Entity.Hatch;
using Microsoft.Extensions.Logging;
using SpiralLab.Sirius3;
using SpiralLab.Sirius3.UI.WinForms;

#if OPENTK3
using OpenTK;
using DVec2 = OpenTK.Vector2d;
using DVec3 = OpenTK.Vector3d;
using DVec4 = OpenTK.Vector4d;
using DMat3 = OpenTK.Matrix3d;
using DMat4 = OpenTK.Matrix4d;
#elif OPENTK4
using OpenTK.Mathematics;
using DVec2 = OpenTK.Mathematics.Vector2d;
using DVec3 = OpenTK.Mathematics.Vector3d;
using DVec4 = OpenTK.Mathematics.Vector4d;
using DMat3 = OpenTK.Mathematics.Matrix3d;
using DMat4 = OpenTK.Mathematics.Matrix4d;
#endif

namespace Demos
{
    /// <summary>
    /// Form1
    /// </summary>
    public partial class Form1 : Form
    {
        private bool initializationFailed;

        private volatile bool cleanupStarted;


        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        /// <summary>
        /// Form constructor
        /// 폼 생성자
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            bool closeAfterCleanup = false;
            this.FormClosing += async (s, e) =>
            {
                if (closeAfterCleanup) return;
                e.Cancel = true;
                if (cleanupStarted) return;
                var dlgResult = initializationFailed ? DialogResult.Yes : System.Windows.Forms.MessageBox.Show(this, $"Do you really want to terminate program ?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dlgResult != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
                cleanupStarted = true;
                timer.Stop();
                timer.Tick -= Timer_Tick;
                var input = siriusEditorControl1.DIExt1;
                if (input != null)
                    input.OnChanged -= DIExt1_OnChanged;
                await System.Threading.Tasks.Task.Yield();
                try
                {
                     // Dispose instances
                    // 인스턴스 해제
                    try { await siriusEditorControl1.DisposeDevices(); }
                    catch (Exception deviceException) { System.Diagnostics.Trace.WriteLine(deviceException); }

                    // Dispose document
                    // 문서 해제
                    var doc = siriusEditorControl1.Document;
                    siriusEditorControl1.Document = null;
                    doc?.Dispose();
                }
                catch (Exception exception)
                {
                    System.Diagnostics.Trace.WriteLine(exception);
                }
                finally
                {
                    closeAfterCleanup = true;
                    Close();
                }
            };

            this.FormClosed += Form1_FormClosed;
        }

        /// <summary>
        /// Form load
        /// 폼 로드
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Create devices
            // 장치 생성
            if (!EditorHelper.CreateDevices(out IRtc rtc, out ILaser laser, out IDInput dInExt1, out IDInput dInLaserPort, out IDOutput dOutExt1, out IDOutput dOutExt2, out IDOutput dOutLaserPort, out IPowerMeter powerMeter, out IMarker marker))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            RenameDIOs(dInExt1, dOutExt1, siriusEditorControl1);

            siriusEditorControl1.RegisterDevices(rtc, laser, powerMeter, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, marker);

            if (!marker.Ready(siriusEditorControl1.Document, siriusEditorControl1.View, rtc, laser, powerMeter))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            CreateSampleData();

            // Enable timer for update D.IO status
            timer.Interval = 100; //10hz
            timer.Tick += Timer_Tick;
            timer.Enabled = true;

            dInExt1.OnChanged += DIExt1_OnChanged;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer.Stop();
            timer.Dispose();
        }

        void RenameDIOs(IDInput dInExt1, IDOutput dOutExt1, SiriusEditorControl siriusEditorControl)
        {
            dInExt1.ChannelNames = new string[1][] {
                new string[16] {
                    "Start1",
                    "Start2",
                    "Stop",
                    "Reset",
                    "D04",
                    "D05",
                    "D06",
                    "D07",
                    "D08",
                    "D09",
                    "D10",
                    "D11",
                    "D12",
                    "D13",
                    "D14",
                    "ExternalFile",
                }};

            dOutExt1.ChannelNames = new string[1][] {
                new string[16] {
                    "Ready",
                    "Busy",
                    "Error",
                    "D03",
                    "D04",
                    "D05",
                    "D06",
                    "D07",
                    "D08",
                    "D09",
                    "D10",
                    "D11",
                    "D12",
                    "D13",
                    "D14",
                    "D15",
                }};

            //siriusEditorControl.DIRtcCtrl.AnalogNames[0] = ""
            //siriusEditorControl.DIRtcCtrl.AnalogNames[1] = "";

            siriusEditorControl.DORtcCtrl.AnalogNames[0] = "AO1";
            siriusEditorControl.DORtcCtrl.AnalogNames[1] = "AO2";
        }

        void CreateSampleData()
        {
            var document = siriusEditorControl1.Document;

            var entity = EntityFactory.CreateText("Tahoma", FontStyle.Regular, $"Hello{Environment.NewLine}你好{Environment.NewLine}안녕{Environment.NewLine}こんにちは{Environment.NewLine}Hola{Environment.NewLine}Xin chào{Environment.NewLine}Здравствуйте", 2);
            entity.FontHorizontalAlignment = StringAlignment.Center;
            entity.FontVerticalAlignment = StringAlignment.Center;

            var hatch = HatchFactory.CreateLine(90, 0.02);
            entity.AddHatch(hatch);

            document.ActAdd(entity);
            siriusEditorControl1.View?.DoRender();
        }

        void Timer_Tick(object sender, EventArgs e)
        {
            if (cleanupStarted || Disposing || IsDisposed || !IsHandleCreated)
                return;
            UpdateDIOStatus();
        }

        void UpdateDIOStatus()
        {
            var dInExt1 = siriusEditorControl1.DIExt1;
            var dOutExt1 = siriusEditorControl1.DOExt1;
            var marker = siriusEditorControl1.Marker;

            dInExt1?.Update();

            if (!cleanupStarted && marker != null && dOutExt1 != null)
            {
                //D.Out
                if (marker.IsReady)
                    dOutExt1.OutOn(0);
                else
                    dOutExt1.OutOff(0);

                if (marker.IsBusy)
                    dOutExt1.OutOn(1);
                else
                    dOutExt1.OutOff(1);
                if (marker.IsError)
                    dOutExt1.OutOn(2);
                else
                    dOutExt1.OutOff(2);

                dOutExt1.Update();
            }
        }
        private async void DIExt1_OnChanged(SpiralLab.Sirius3.IO.IDInput dInput, int bitNo, SignalEdges edge)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (null == marker || cleanupStarted || IsDisposed || Disposing || dInput != siriusEditorControl1.DIExt1)
                return;
            if (bitNo != 2 && bitNo != 3 && (document == null || marker.IsBusy || document.IsSimulationWorking))
                return;
         
            try
            {
                switch (bitNo)
                {
                    case 0: //start page1
                        if (edge == SignalEdges.High)
                        {
                            Logger.Log(LogLevel.Information , "trying to start mark for page1 by external dio");
                            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                                marker == siriusEditorControl1.Marker && dInput == siriusEditorControl1.DIExt1)
                                await marker.Start(DocumentPages.Page1);
                        }
                        break;
                    case 1: //start page2
                        if (edge == SignalEdges.High)
                        {
                            Logger.Log(LogLevel.Information, "trying to start mark for page2 by external dio");
                            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                                marker == siriusEditorControl1.Marker && dInput == siriusEditorControl1.DIExt1)
                                await marker.Start(DocumentPages.Page2);
                        }
                        break;
                    case 2: //stop
                        if (edge == SignalEdges.High)
                        {
                            Logger.Log(LogLevel.Information, "trying to stop marker by external dio");
                            if (!await marker.Stop())
                                Logger.Log(LogLevel.Error, "External DIO marker stop failed.");
                        }
                        break;
                    case 3: //reset
                        if (edge == SignalEdges.High)
                        {
                            Logger.Log(LogLevel.Information, "trying to reset marker by external dio");
                            if (!marker.Reset())
                                Logger.Log(LogLevel.Error, "External DIO marker reset failed.");
                        }
                        break;
                    case 15: // open external file and try to mark
                        if (edge == SignalEdges.High)
                        {
                            Logger.Log(LogLevel.Information, "trying to mark field corretion by external dio");
                            string fileName = Path.Combine(SpiralLab.Sirius3.Config.RecipePath, "cal_100mm_5x5.sirius3");
                            if (!File.Exists(fileName))
                            {
                                Logger.Log(LogLevel.Error, $"file not found: {fileName}");
                                break;
                            }
                            if (!document.ActOpen(fileName))
                            {
                                Logger.Log(LogLevel.Error, $"fail to open external file: {fileName}");
                                break;
                            }

                            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                                marker == siriusEditorControl1.Marker && dInput == siriusEditorControl1.DIExt1)
                                await marker.Start(DocumentPages.Page1);
                        }
                        break;
                }
            }
            catch (Exception exception)
            {
                Logger.Log(LogLevel.Error, $"External DIO bit {bitNo} failed. {exception}");
            }
        }
    }
}
