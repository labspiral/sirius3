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
using SpiralLab.Sirius3.Mathematics;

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

            this.btnCreateBarcode.Click += BtnCreateBarcode_Click;
            this.btnMark4Offset.Click += BtnMark4Offset_Click;
            this.btnMark4OffsetWithRotate.Click += BtnMark4OffsetWithRotate_Click;
            this.btnMark4OffsetWithChangeData.Click += BtnMark4OffsetWithChangeData_Click;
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

        private void BtnCreateBarcode_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;

            if (cleanupStarted || marker == null || marker.IsBusy || document == null || !document.ActNew())
                return;

            // create entity
            var entity = EntityFactory.CreateDataMatrix("SIRIUS3", EntityBarcode2DBase.Barcode2DCells.Dots, 10, 10);
            entity.CellDot.DotFactor = 3;
            entity.Name = "MyBarcode";
            entity.IsAllowConvert = true;

            document.ActAdd(entity);
        }
    
        private async void BtnMark4Offset_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;

            if (cleanupStarted || marker == null || marker.IsBusy || document == null || document.IsSimulationWorking)
                return;

            // 4 offsets
            //
            // -20,20            20,20
            //            +
            // -20,-20           20,-20
            //
            var offsets = new List<Offset>(4);
            offsets.Add(new Offset(-20, 20));
            offsets.Add(new Offset(20, 20));
            offsets.Add(new Offset(-20, -20));
            offsets.Add(new Offset(20, -20));

            marker.Offsets = offsets.ToArray();

            var page = document.Page;
            if (!marker.Reset() || !marker.Ready(document))
                return;
            if (cleanupStarted || Disposing || IsDisposed || marker != siriusEditorControl1.Marker || page != document.Page)
                return;

            await marker.Start(page); // current page
        }

        private async void BtnMark4OffsetWithRotate_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;

            if (cleanupStarted || marker == null || marker.IsBusy || document == null || document.IsSimulationWorking)
                return;

            // 4 offsets
            //
            // -20,20 (0)             20,20 (90 angle)
            //                    +
            // -20,-20 (180 angle)   20,-20 (270 angle)
            //
            var offsets = new List<Offset>(4);

            //var offset = Offset.Zero;
            //offset.Scale = new DVec3(1, 1, 1);
            //offset.Translate = new DVec3(-20, 20, 0);
            //offsets.Add(offset)

            // or simply
            offsets.Add(new Offset(-20, 20, 0, ""));
            offsets.Add(new Offset(20, 20, 90, ""));
            offsets.Add(new Offset(-20, -20, 180, ""));
            offsets.Add(new Offset(20, -20, 270, ""));

            // assign offsets to marker
            marker.Offsets = offsets.ToArray();

            var page = document.Page;
            if (!marker.Reset() || !marker.Ready(document))
                return;
            if (cleanupStarted || Disposing || IsDisposed || marker != siriusEditorControl1.Marker || page != document.Page)
                return;

            await marker.Start(page); // current page
        }

        private async void BtnMark4OffsetWithChangeData_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;

            if (cleanupStarted || marker == null || marker.IsBusy || document == null || document.IsSimulationWorking)
                return;

            // add 4 offsets
            //
            // -20,20            20,20
            //            +
            // -20,-20           20,-20
            //
            var offsets = new List<Offset>(4);
            offsets.Add(new Offset(-20, 20));
            offsets.Add(new Offset(20, 20));
            offsets.Add(new Offset(-20, -20));
            offsets.Add(new Offset(20, -20));
            // assign offsets to marker
            marker.Offsets = offsets.ToArray();

            var page = document.Page;
            if (!marker.Reset() || !marker.Ready(document))
                return;
            if (cleanupStarted || Disposing || IsDisposed || marker != siriusEditorControl1.Marker || page != document.Page)
                return;

            // attach event handler for text convert
            marker.OnTextConvert += Marker_OnTextConvert;
            try
            {
                await marker.Start(page); // current page
            }
            finally
            {
                marker.OnTextConvert -= Marker_OnTextConvert;
            }
        }

        private string Marker_OnTextConvert(IMarker marker, ITextConvertible textConvertible)
        {
            var entity = textConvertible as IEntity;
            var currentOffsetIndex = marker.WorkingSet.OffsetIndex;

            switch (entity?.Name)
            {
                case "MyBarcode":
                    return $"SIRIUS3 {DateTime.Now.ToString("HH:mm:ss")} {currentOffsetIndex + 1}";
                default:
                    // Not modified
                    return textConvertible.SourceText;
            }
        }
    }
}
