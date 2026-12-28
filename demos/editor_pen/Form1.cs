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

        private volatile bool cleanupStarted;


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
                var dlgResult = initializationFailed ? DialogResult.Yes : MessageBox.Show(this, $"Do you really want to terminate program ?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dlgResult != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
                cleanupStarted = true;
                SpiralLab.Sirius3.UI.Config.OnCreateEntityPen -= Config_OnCreateEntityPen;
                SpiralLab.Sirius3.UI.Config.OnCreateLayerPen -= Config_OnCreateLayerPen;
                await System.Threading.Tasks.Task.Yield();
                try
                {
                    // Dispose instances
                    // 인스턴스 해제
                    var marker = siriusEditorControl1.Marker;
                    try { await siriusEditorControl1.DisposeDevices(); }
                    catch (Exception deviceException) { System.Diagnostics.Trace.WriteLine(deviceException); }

                    if (marker != null)
                    {
                        marker.OnMarkLayerPen -= Marker_OnMarkLayerPen;
                        marker.OnMarkEntityPen -= Marker_OnMarkEntityPen;
                    }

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

            btnPrepare.Click += BtnPrepare_Click;
            btnEventHandler.Click += BtnEventHandler_Click;
            btnMarkPage1.Click += BtnMarkPage1_Click;
            btnMarkPage2.Click += BtnMarkPage2_Click;

            // Override default entity pen values
            SpiralLab.Sirius3.UI.Config.OnCreateEntityPen += Config_OnCreateEntityPen;
            // Override default layer pen values
            SpiralLab.Sirius3.UI.Config.OnCreateLayerPen += Config_OnCreateLayerPen;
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

        private EntityLayerPen Config_OnCreateLayerPen(IDocument document, System.Drawing.Color color)
        {
            EntityLayerPen pen = new EntityLayerPen();

            pen.Name = color.ToKnownColor().ToString();
            pen.PenColor = color; //Config.EntityPenColors[0]; //default 'white'
            pen.Description = color.ToString();

            pen.IsALC = false;
            pen.AlcSignal = AutoLaserControlSignals.Disabled;
            pen.AlcMode = AutoLaserControlModes.Disabled;
            pen.AlcModeExtension = AutoLaserControlModeExtensions.Empty;
            pen.AlcPercentage100 = 0;
            pen.AlcMinValue = 0;
            pen.AlcMaxValue = 0;
            pen.AlcByPositionTable.Clear();

            pen.IsSkyWritingEnabled = false;
            pen.SkyWritingMode = SkyWritingModes.Mode3;
            pen.TimeLag = 250;
            pen.LaserOnShift = 0;
            pen.Prev = 2000 * 0.15;
            pen.Post = 2000 * 0.1;
            pen.AngularLimit = 90;

            pen.MotionType = MotionTypes.StageAndScanner;
            pen.BandWidth = 2;

            pen.IsVariablePolygonDelay = true;
            pen.VariablePolygonDelayEdgeLevel = 150; // < PolygonDelay * 2(or 1.5)

            pen.IsVariableJumpDelay = false;
            pen.VariableJumpDelayMin = 50;
            pen.VariableJumpDelayLimitLength = 0.1;

            return pen;
        }

        private EntityPen Config_OnCreateEntityPen(IDocument document, System.Drawing.Color color)
        {
            EntityPen pen = new EntityPen();

            pen.Name = color.ToKnownColor().ToString();
            pen.PenColor = color; //Config.EntityPenColors[0]; //default 'white'
            pen.Description = color.ToString();

            pen.Power = 1;
            pen.Frequency = 50 * 1000;
            pen.PulseWidth = 2;

            pen.LaserOnDelay = 0;
            pen.LaserOffDelay = 0;
            pen.ScannerJumpDelay = 250;
            pen.ScannerMarkDelay = 150;
            pen.ScannerPolygonDelay = 100;

            pen.JumpSpeed = 500; //syncAXIS?
            pen.MarkSpeed = 500;
            pen.IsHardJump = false;

            pen.RasterMode = RasterModes.JumpAndShoot;
            pen.RasterDirection = EntityPen.RasterDirections.Horizontal;
            pen.IsRasterZigZag = true;
            pen.PixelTime = 100;
            pen.PixelPulses = 0;
            pen.IsPixelPulsesExit = true;
            pen.PixelPeriod = 200;
            pen.PixelChannel = ExtensionChannels.ExtAO2;

            pen.LaserOnShiftSCANa = 0;
            pen.LaserOffShiftSCANa = 0;
            pen.CornerScaleSCANa = 100;
            pen.EndScaleSCANa = 100;
            pen.AccScaleSCANa = 100;
            pen.SpotDistanceSCANa = 0.02;

            pen.IsWobbelEnabled = false;
            pen.WobbelFrequency = 100;
            pen.WobbelPerpendicular = 0.5;
            pen.WobbelParallel = 0.5;
            pen.WobbelShape = WobbelShapes.Ellipse;

            pen.MinMarkSpeed = 0;
            pen.ApproxBlendLimit = 0;

            return pen;
        }

        private void BtnPrepare_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            if (cleanupStarted || siriusEditorControl1.Marker?.IsBusy != false
                || document == null || !document.ActNew())
                return;
            var oldPage = document.ActivePage;

            {
                document.ActivePage = document.DocumentData.Pages[0];
                var text = EntityFactory.CreateText("Arial",
                    FontStyle.Regular,
                    $"AaBbCcDdEeFfGg{Environment.NewLine}HhIiJjKkLlMmNn{Environment.NewLine}OoPpQqRrSsTt{Environment.NewLine}UuVvWwXxYyZz{Environment.NewLine}0123456789{Environment.NewLine}!@#$%^&*()-+<>",
                    10);
                text.FontHorizontalAlignment = StringAlignment.Center;
                text.FontVerticalAlignment = StringAlignment.Center;

                var index = 0; //0 means Color.White
                text.PenColor = SpiralLab.Sirius3.UI.Config.EntityPenColors[index];

                document.ActAdd(text);
            }
            {
                document.ActivePage = document.DocumentData.Pages[1];
                var text = EntityFactory.CreateText("Arial",
                    FontStyle.Regular,
                    $"AaBbCcDdEeFfGg{Environment.NewLine}HhIiJjKkLlMmNn{Environment.NewLine}OoPpQqRrSsTt{Environment.NewLine}UuVvWwXxYyZz{Environment.NewLine}0123456789{Environment.NewLine}!@#$%^&*()-+<>",
                    10);
                text.FontHorizontalAlignment = StringAlignment.Center;
                text.FontVerticalAlignment = StringAlignment.Center;

                var index = 1; //1 means Color.Yellow
                text.PenColor = SpiralLab.Sirius3.UI.Config.EntityPenColors[index];

                document.ActAdd(text);
            }

            document.ActivePage = oldPage;
            siriusEditorControl1.View?.DoRender();
        }

        private void BtnEventHandler_Click(object sender, EventArgs e)
        {
            var marker = siriusEditorControl1.Marker;
            if (cleanupStarted || marker == null || marker.IsBusy)
                return;

            marker.OnMarkLayerPen -= Marker_OnMarkLayerPen;
            marker.OnMarkLayerPen += Marker_OnMarkLayerPen;

            marker.OnMarkEntityPen -= Marker_OnMarkEntityPen;
            marker.OnMarkEntityPen += Marker_OnMarkEntityPen;
        }

        private async void BtnMarkPage1_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;

            if (cleanupStarted || marker == null || marker.IsBusy || document == null || document.IsSimulationWorking)
                return;

            if (!marker.Reset() || !marker.Ready(document))
                return;
            if (cleanupStarted || Disposing || IsDisposed || marker != siriusEditorControl1.Marker)
                return;

            await marker.Start(DocumentPages.Page1);
        }

        private async void BtnMarkPage2_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;

            if (cleanupStarted || marker == null || marker.IsBusy || document == null || document.IsSimulationWorking)
                return;

            if (!marker.Reset() || !marker.Ready(document))
                return;
            if (cleanupStarted || Disposing || IsDisposed || marker != siriusEditorControl1.Marker)
                return;

            await marker.Start(DocumentPages.Page2);
        }

        private bool Marker_OnMarkLayerPen(IMarker marker, EntityLayerPen pen)
        {
            // mark for each layer pen
            var rtc = marker.Scanner as IRtc;
            Debug.Assert(null != rtc);
            var laser = marker.Laser;
            Debug.Assert(null != laser);

            var rtc2ndHead = rtc as IRtc2ndHead;
            var rtcExtension = rtc as IRtcExtension;
            var rtcSkywriting = rtc as IRtcSkyWriting;
            var rtcWobbel = rtc as IRtcWobbel;
            var rtcAlc = rtc as IRtcAutoLaserControl;
            var rtcVariableDelay = rtc as IRtcVariableDelay;
            var rtcMoF = rtc as IRtcMoF;
            var rtcSyncAxis = rtc as IRtcSyncAxis;

            bool success = true;
            // User defined data can be saved at 'pen.ExtensionData' 

            if (null != rtcSkywriting)
            {
                if (pen.IsSkyWritingEnabled)
                {
                    double cosineLimit = Math.Cos(SpiralLab.Sirius3.Mathematics.Helper.DegToRad(pen.AngularLimit));
                    success &= rtcSkywriting.CtlSkyWriting(pen.SkyWritingMode, pen.LaserOnShift, pen.TimeLag, pen.Prev, pen.Post, cosineLimit);
                }
                else
                    success &= rtcSkywriting.CtlSkyWriting(SkyWritingModes.Deactivate, 0, 0, 0, 0, 0);
            }

            if (null != rtcAlc)
            {
                if (pen.IsALC)
                {
                    success &= rtcAlc.CtlAlcByPositionTable(pen.AlcByPositionTable?.ToArray());
                    switch (pen.AlcSignal)
                    {
                        case AutoLaserControlSignals.ExtDO16:
                        case AutoLaserControlSignals.ExtDO8:
                            success &= rtcAlc.CtlAlc<uint>(pen.AlcSignal, pen.AlcMode, pen.AlcModeExtension, (uint)pen.AlcPercentage100, (uint)pen.AlcMinValue, (uint)pen.AlcMaxValue);
                            break;
                        default:
                            success &= rtcAlc.CtlAlc<double>(pen.AlcSignal, pen.AlcMode, pen.AlcModeExtension, pen.AlcPercentage100, pen.AlcMinValue, pen.AlcMaxValue);
                            break;
                    }
                }
                else
                    success &= rtcAlc.CtlAlcByPositionTable(null);
            }

            if (null != rtcVariableDelay)
            {
                success &= rtcVariableDelay.CtlDelayVariable(pen.IsVariablePolygonDelay, pen.VariablePolygonDelayEdgeLevel, pen.IsVariableJumpDelay, pen.VariableJumpDelayMin, pen.VariableJumpDelayLimitLength);
            }

            if (rtc.Is3D)
            {
            }
            if (rtc.Is2ndHead)
            {
            }
            if (rtc.IsMoF)
            {
            }
            if (rtc.IsSCANAhead)
            {
            }

            if (null != rtcSyncAxis)
            {

                switch (pen.MotionType)
                {
                    case MotionTypes.StageOnly:
                        success &= rtcSyncAxis.CtlMotionType(MotionTypes.StageOnly);
                        break;
                    case MotionTypes.ScannerOnly:
                        success &= rtcSyncAxis.CtlMotionType(MotionTypes.ScannerOnly);
                        break;
                    case MotionTypes.StageAndScanner:
                        success &= rtcSyncAxis.CtlMotionType(MotionTypes.StageAndScanner);
                        success &= rtcSyncAxis.CtlBandWidth(pen.BandWidth);
                        break;
                }
            }

            return success;
        }

        private bool Marker_OnMarkEntityPen(IMarker marker, EntityPen pen)
        {
            // mark for each scanner pen
            var rtc = marker.Scanner as IRtc;
            Debug.Assert(null != rtc);
            var laser = marker.Laser;
            Debug.Assert(null != laser);

            var rtcExtension = rtc as IRtcExtension;
            var rtcWobbel = rtc as IRtcWobbel;
            var rtcSCANAhead = rtc as IRtcSCANAhead;
            var rtcSyncAxis = rtc as IRtcSyncAxis;
            var rtcAlc = rtc as IRtcAutoLaserControl;

            bool success = true;

            success &= rtc.ListLaserPower(laser, pen.Frequency, pen.PulseWidth, pen.Power, pen.PowerMapCategory);
            success &= rtc.ListDelay(
                 pen.LaserOnDelay,
                 pen.LaserOffDelay,
                 pen.ScannerJumpDelay,
                 pen.ScannerMarkDelay,
                 pen.ScannerPolygonDelay);

            if (rtc.Is3D)
            {
            }
            if (rtc.Is2ndHead)
            {
            }
            if (rtc.IsMoF)
            {
            }
            if (rtc.IsSCANAhead)
            {
                if (null != rtcSCANAhead)
                {
                    success &= rtcSCANAhead.ListDelaySCANAhead(pen.LaserOnShiftSCANa, pen.LaserOffShiftSCANa);
                    success &= rtcSCANAhead.ListLineParams(pen.CornerScaleSCANa, pen.EndScaleSCANa, pen.AccScaleSCANa);
                    if (null != rtcAlc)
                        success &= rtcAlc.ListSpotDistance(pen.SpotDistanceSCANa);
                }
            }

            // Convert jump to hard jump
            // Above rtc5+ only
            if (rtc is IRtcJumpMode rtcJumpMode)
            {
                if (pen.IsHardJump)
                {
                    rtcJumpMode.IsConvertJumpToHardJump = true;
                    rtcJumpMode.HardJumpScannerJumpDelay = pen.ScannerJumpDelay;
                }
                else
                    rtcJumpMode.IsConvertJumpToHardJump = false;
            }

            success &= rtc.ListSpeed(pen.JumpSpeed, pen.MarkSpeed);

            if (null != rtcWobbel)
            {
                if (pen.IsWobbelEnabled)
                    success &= rtcWobbel.ListWobbelBegin(pen.WobbelParallel, pen.WobbelPerpendicular, pen.WobbelFrequency, pen.WobbelShape);
                else
                    success &= rtcWobbel.ListWobbelEnd();
            }

            if (null != rtcSyncAxis)
            {
                if (pen.MinMarkSpeed > 0)
                    success &= rtcSyncAxis.ListSpeedMinMark(pen.MinMarkSpeed);
                if (pen.ApproxBlendLimit > 0)
                    success &= rtcSyncAxis.ListApproxBlendLimit(pen.ApproxBlendLimit);
            }

            return success;
        }
    }
}
