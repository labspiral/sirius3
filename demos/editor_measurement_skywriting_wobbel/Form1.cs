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
using System.Diagnostics;
using SpiralLab.Sirius3.Scanner.Rtc.SyncAxis;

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

            this.btnMark.Click += BtnMark_Click;
            this.btnMarkSw1.Click += BtnMarkSw1_Click;
            this.btnMarkSw2.Click += BtnMarkSw2_Click;
            this.btnMarkSw3.Click += BtnMarkSw3_Click;
            this.btnMarkSw4.Click += BtnMarkSw4_Click;

            this.btnWobbelEllipse.Click += BtnWobbelEllipse_Click;
            this.btnWobbelParallel8.Click += BtnWobbelParallel8_Click;
            this.btnWobbelPerpendicular8.Click += BtnWobbelPerpendicular8_Click;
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

            MarkerOption();

            if (!marker.Ready(siriusEditorControl1.Document, siriusEditorControl1.View, rtc, laser, powerMeter))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
        }
        void MarkerOption()
        {
            var marker = siriusEditorControl1.Marker;
            if (marker is MarkerRtc markerRtc)
            {
                //default is 'True'
                markerRtc.IsMeasurementPlot = true;
            }
        }

        private bool CreateRectangleAndMeasurement(string title, out EntityLayerPen layerPen, out EntityPen entityPen)
        {
            layerPen = null;
            entityPen = null;
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (cleanupStarted || marker == null || marker.IsBusy || document == null || document.IsSimulationWorking)
                return false;

            // The four-channel example requires a measurement scanner. RTC4 supports only two channels.
            if (marker.Scanner != siriusEditorControl1.Scanner || marker.Scanner is not IRtcMeasurement || marker.Scanner is Rtc4)
            {
                MessageBox.Show(this, "This scanner does not support four-channel measurement.",
                    "Measurement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var layerColors = SpiralLab.Sirius3.UI.Config.LayerPenColors;
            var entityColors = SpiralLab.Sirius3.UI.Config.EntityPenColors;
            if (layerColors == null || layerColors.Length < 2 || entityColors == null || entityColors.Length < 2
                || !document.ActNew() || document.ActivePage?.ActiveLayer == null)
                return false;

            // create measurement begin
            var begin = EntityFactory.CreateMeasurementBegin(
                10 * 1000, //10KHz
                new MeasurementChannels[] {
                    MeasurementChannels.LaserOn,
                    MeasurementChannels.SampleX,
                    MeasurementChannels.SampleY,
                    MeasurementChannels.SampleZ,
                },
                title
                );
            if (!document.ActAdd(begin))
                return false;
            var layerPenColor = layerColors[1]; // Color.Yellow
            document.ActivePage.ActiveLayer.PenColor = layerPenColor;

            var entityPenColor = entityColors[1]; // Color.Yellow
            // create rectangle
            var rectangle = EntityFactory.CreateRectangle(DVec2.Zero, 50, 50);
            rectangle.PenColor = entityPenColor;
            if (!document.ActAdd(rectangle))
                return false;

            // create circle
            var circle = EntityFactory.CreateArc(DVec2.Zero, 25, 0, 360);
            circle.PenColor = entityPenColor;
            if (!document.ActAdd(circle))
                return false;

            siriusEditorControl1.View?.DoRender();

            // create measurement end
            var end = EntityFactory.CreateMeasurementEnd();
            if (!document.ActAdd(end))
                return false;

            if (!document.FindByEntityPenColor(entityPenColor, out entityPen) || entityPen == null
                || !document.FindByLayerPenColor(layerPenColor, out layerPen) || layerPen == null)
                return false;
            entityPen.JumpSpeed = 3_000;
            entityPen.MarkSpeed = 3_000;
            return true;
        }

        private async void BtnMark_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;

            if (!CreateRectangleAndMeasurement("No skywriting", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = false; //disable sky-writing

            entityPen.IsWobbelEnabled = false; //disable wobbel

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }

        private async void BtnMarkSw1_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (marker?.Scanner is not IRtcSkyWriting)
                return;

            if (!CreateRectangleAndMeasurement("skywriting 1", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = true;
            layerPen.SkyWritingMode = SkyWritingModes.Mode1;
            layerPen.TimeLag = 250;
            layerPen.LaserOnShift = 0;
            layerPen.Prev = 1000;
            layerPen.Post = 1000;
            //layerPen.AngularLimit = 89;

            entityPen.IsWobbelEnabled = false;

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }

        private async void BtnMarkSw2_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (marker?.Scanner is not IRtcSkyWriting)
                return;

            if (!CreateRectangleAndMeasurement("skywriting 2", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = true;
            layerPen.SkyWritingMode = SkyWritingModes.Mode2;
            layerPen.TimeLag = 250;
            layerPen.LaserOnShift = 0;
            layerPen.Prev = 1000;
            layerPen.Post = 1000;
            //layerPen.AngularLimit = 89;

            entityPen.IsWobbelEnabled = false;

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }

        private async void BtnMarkSw3_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (marker?.Scanner is not IRtcSkyWriting)
                return;

            if (!CreateRectangleAndMeasurement("skywriting 3", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = true;
            layerPen.SkyWritingMode = SkyWritingModes.Mode3;
            layerPen.TimeLag = 250;
            layerPen.LaserOnShift = 0;
            layerPen.Prev = 2000 * 0.15;
            layerPen.Post = 2000 * 0.1;
            layerPen.AngularLimit = 89;

            entityPen.IsWobbelEnabled = false;

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }

        private async void BtnMarkSw4_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (marker?.Scanner is not IRtcSkyWriting || (marker.Scanner is not Rtc6 && marker.Scanner is not RtcVirtual))
                return;

            if (!CreateRectangleAndMeasurement("skywriting 4", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = true;
            layerPen.SkyWritingMode = SkyWritingModes.Mode4;
            layerPen.TimeLag = 250;
            layerPen.LaserOnShift = 0;
            layerPen.Prev = 2000 * 0.15;
            layerPen.Post = 2000 * 0.1;
            layerPen.AngularLimit = 89;

            entityPen.IsWobbelEnabled = false;

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }

        private async void BtnWobbelEllipse_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (marker?.Scanner is not IRtcWobbel)
                return;

            if (!CreateRectangleAndMeasurement("wobbel (ellipse)", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = false;

            entityPen.WobbelShape = WobbelShapes.Ellipse;
            entityPen.IsWobbelEnabled = true;
            entityPen.WobbelFrequency = 200;
            entityPen.WobbelPerpendicular = 0.5;
            entityPen.WobbelParallel = 0.25;

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }
        private async void BtnWobbelParallel8_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (marker?.Scanner is not IRtcWobbel)
                return;

            if (!CreateRectangleAndMeasurement("wobbel (parallel8)", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = false;

            entityPen.WobbelShape = WobbelShapes.Parallel8;
            entityPen.IsWobbelEnabled = true;
            entityPen.WobbelFrequency = 200;
            entityPen.WobbelPerpendicular = 0.5;
            entityPen.WobbelParallel = 0.25;

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }

        private async void BtnWobbelPerpendicular8_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (marker?.Scanner is not IRtcWobbel)
                return;

            if (!CreateRectangleAndMeasurement("wobbel (perpendicular8)", out var layerPen, out var entityPen))
                return;

            layerPen.IsSkyWritingEnabled = false;

            entityPen.WobbelShape = WobbelShapes.Perpendicular8;
            entityPen.IsWobbelEnabled = true;
            entityPen.WobbelFrequency = 200;
            entityPen.WobbelPerpendicular = 0.5;
            entityPen.WobbelParallel = 0.25;

            var page = document.Page;
            if (marker.Ready(document) && !cleanupStarted && !Disposing && !IsDisposed &&
                marker == siriusEditorControl1.Marker && page == document.Page)
                await marker.Start(page); // current page
        }
    }
}
