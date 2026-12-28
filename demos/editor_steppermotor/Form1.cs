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
using SpiralLab.Sirius3.Mathematics;
using SpiralLab.Sirius3.Scanner.Rtc.SyncAxis;
using System.Diagnostics;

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
        private bool cleanupStarted;
        private bool stopRequested;
        private Task<bool> homeTask;

        /// <summary>
        /// Form constructor
        /// 폼 생성자
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            bool closeAfterCleanup = false;
            btnMove.Enabled = false;
            this.FormClosing += async (s, e) =>
            {
                if (closeAfterCleanup) return;
                e.Cancel = true;
                if (cleanupStarted) return;
                var dlgResult = initializationFailed ? DialogResult.Yes : MessageBox.Show(this, $"Do you really want to terminate program ?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dlgResult != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
                cleanupStarted = true;
                btnHome.Enabled = btnMove.Enabled = btnPrepare.Enabled = false;
                await System.Threading.Tasks.Task.Yield();
                try
                {
                    // Dispose instances
                    // 인스턴스 해제
                    if (homeTask != null)
                    {
                        try { await homeTask; }
                        catch (Exception error) { Trace.WriteLine(error); }
                    }
                    btnStop.Enabled = false;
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

            btnHome.Click += BtnHome_Click;
            btnMove.Click += BtnMove_Click;
            btnStop.Click += BtnStop_Click;
            btnPrepare.Click += BtnPrepare_Click;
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

            if (!(rtc is IRtcStepper))
            {
                EditorHelper.DisposeUnregisteredDevices(marker, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, powerMeter, laser, rtc);
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "The configured scanner does not support the stepper port.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
            ConfigStepperMotor(rtc);

            siriusEditorControl1.RegisterDevices(rtc, laser, powerMeter, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, marker);

            if (!marker.Ready(siriusEditorControl1.Document, siriusEditorControl1.View, rtc, laser, powerMeter))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
        }

        private void ConfigStepperMotor(IRtc rtc)
        {
            // Must be support STEPPER PORT at RTC card
            // RTC5, RTC6 only
            var rtcStepper = rtc as IRtcStepper;
            Debug.Assert(rtcStepper != null);

            rtcStepper.StepperScaleUnits = new StepperUnits[2]
            {
                StepperUnits.MilliMeter,
                StepperUnits.MilliMeter,
            };

            //// for Rotary motor

            rtcStepper.StepperScaleFactors = new double[2]
            {
                4000, // 4000 steps/mm
                4000, // 4000 steps/mm
            };
        }

        private async void BtnHome_Click(object sender, EventArgs e)
        {
            var rtcStepper = siriusEditorControl1.Scanner as IRtcStepper;
            if (siriusEditorControl1.Marker.IsBusy)
                return;

            btnHome.Enabled = btnMove.Enabled = btnPrepare.Enabled = false;
            stopRequested = false;

            double vel1 = 10;
            double vel2 = 1;
            double tol1 = 10;
            double tol2 = 1;
            double pos1 = 0; // mm or deg

            var timeOutSec = SpiralLab.Sirius3.UI.Config.StepperReferenceRunTimeOut; // default: 30s
            try
            {
                homeTask = rtcStepper.CtlStepperReferenceRun(StepperAxes.Axis1, StepperDirections.Negativity, vel1, tol1, vel2, tol2, pos1, timeOutSec);
                bool initialized = await homeTask;
                if (cleanupStarted || stopRequested || IsDisposed || Disposing)
                    return;

                btnMove.Enabled = initialized;
                if (initialized)
                    MessageBox.Show(this, "Complete to Search Home", "Stepper", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(this, "Fail to Search Home", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception error)
            {
                Trace.WriteLine(error);
            }
            finally
            {
                homeTask = null;
                btnHome.Enabled = btnPrepare.Enabled = !cleanupStarted;
            }
        }

        private void BtnMove_Click(object sender, EventArgs e)
        {
            var rtcStepper = siriusEditorControl1.Scanner as IRtcStepper;

            double vel = 10;
            StepperMoveTypes moveType = StepperMoveTypes.Absolute;
            double pos = 10; //mm or deg

            if (siriusEditorControl1.Marker.IsBusy || !rtcStepper.CtlStepperVelocity(vel, -1))
                return;
            rtcStepper.CtlStepperMove(StepperAxes.Axis1, moveType, pos, 0);
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            var rtcStepper = siriusEditorControl1.Scanner as IRtcStepper;
            stopRequested = true;
            btnMove.Enabled = false;
            rtcStepper.CtlStepperMoveStop(StepperCombinedAxes.Axis1);
        }

        private void BtnPrepare_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            var rtcStepper = siriusEditorControl1.Scanner as IRtcStepper;

            //siriusEditorControl1.Document.ActNew();

            {
                double pos = 10; //mm or deg
                double vel = 5; // mm/s or deg/s
                var stepperMove = EntityFactory.CreateStepperMove(StepperAxes.Axis1, StepperMoveTypes.Absolute, pos, vel);
                document.ActAdd(stepperMove);

                var stepperWait = EntityFactory.CreateStepperWait(StepperCombinedAxes.Axis1, 2_000);
                document.ActAdd(stepperWait);

                var rect = EntityFactory.CreateRectangle(0, 0, 10, 10);
                document.ActAdd(rect);
            }

            {
                double pos = 20; //mm or deg
                double vel = 5; // mm/s or deg/s
                var stepperMove = EntityFactory.CreateStepperMove(StepperAxes.Axis1, StepperMoveTypes.Absolute, pos, vel);
                document.ActAdd(stepperMove);

                var stepperWait = EntityFactory.CreateStepperWait(StepperCombinedAxes.Axis1, 2_000);
                document.ActAdd(stepperWait);

                var circle = EntityFactory.CreateArc(0, 0, 5, 0, 360);
                document.ActAdd(circle);
            }

            siriusEditorControl1.View?.DoRender();

            //marker.Ready(siriusEditorControl1.Document);
            //marker.Start();
        }
    }
}
