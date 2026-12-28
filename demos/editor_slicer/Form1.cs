using System;
using System.Text;
using Microsoft.Extensions.Logging;

using SpiralLab.Sirius3.Document;
using SpiralLab.Sirius3.Scanner;
using SpiralLab.Sirius3.IO;
using SpiralLab.Sirius3.Scanner.Rtc;
using SpiralLab.Sirius3.PowerMeter;
using SpiralLab.Sirius3.Laser;
using SpiralLab.Sirius3.Marker;
using SpiralLab.Sirius3.Entity;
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

        /// <summary>
        /// Form constructor
        /// 폼 생성자
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            bool closeAfterCleanup = false;
            bool cleanupStarted = false;
            this.FormClosing += async (s, e) =>
            {
                if (loadingMesh) { e.Cancel = true; return; }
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

            btnLoad3DModel.Click += BtnLoad3DModel_Click;
            btnSliceContours.Click += BtnSliceContours_Click;
            btnHatchGenerate.Click += BtnAddHatch_Click;
            btnSimulationStart.Click += BtnSimulationStart_Click;
            btnSimulationStop.Click += BtnSimulationStop_Click;

            nudSlice.ValueChanged += NudSlice_ValueChanged;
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

        private bool loadingMesh;

        private void BtnLoad3DModel_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sample\\stl\\Nefertiti_face.stl");
            if (!File.Exists(fileName) || loadingMesh || document == null || document.IsSimulationWorking || siriusEditorControl1.Marker?.IsBusy == true)
                return;

            EntityMesh mesh = null;
            bool submitted = false;
            loadingMesh = true;
            try
            {
                if (!EntityFactory.CreateMesh(fileName, out mesh))
                    return;

                mesh.AlignmentXY = AlignmentXYs.MiddleCenter;
                mesh.AlignmentZ = AlignmentZs.Bottom;
                if (!mesh.Regen() || !mesh.CalculateRealMinMax(out var realMin, out var realMax))
                    return;
                decimal min = (decimal)realMin.Z, max = (decimal)realMax.Z;
                if (min > max || document != siriusEditorControl1.Document || !document.ActNew())
                    return;

                submitted = true;
                if (!document.ActAdd(mesh) || !document.ActSelect(mesh))
                    return;

                nudMin.Minimum = nudMax.Minimum = nudSlice.Minimum = min;
                nudMin.Maximum = nudMax.Maximum = nudSlice.Maximum = max;
                nudMin.Value = min;
                nudMax.Value = max;
                nudSlice.Increment = 0.1M; // 0.1 mm step
                var middle = Math.Round(min / 2 + max / 2, 1);
                nudSlice.Value = Math.Max(min, Math.Min(max, middle));
                SlicePreview();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Load 3D model", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!submitted)
                    mesh?.Dispose();
                loadingMesh = false;
            }
        }

        private void SlicePreview()
        {
            var document = siriusEditorControl1.Document;
            var selected = document?.Selected;
            if (selected?.Length != 1 || document.IsSimulationWorking || siriusEditorControl1.Marker?.IsBusy == true)
                return;
            var entity = selected[0];
            var mesh = entity as EntityMesh;
            if (null == mesh) 
                return;

            mesh.IsPreviewSlice = true;

            double sliceZ = (double)nudSlice.Value;
            mesh.SliceZ = sliceZ;

            siriusEditorControl1.View?.DoRender();
        }

        private void NudSlice_ValueChanged(object sender, EventArgs e)
        {
            if (!loadingMesh)
                SlicePreview();
        }

        private void BtnSliceContours_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var selected = document?.Selected;
            if (selected?.Length != 1 || document.IsSimulationWorking || siriusEditorControl1.Marker?.IsBusy == true)
                return;
            var entity = selected[0];
            var mesh = entity as EntityMesh;
            if (null == mesh)
                return;

            if (!mesh.CalculateRealMinMax(out var min, out var max))
                return;
            double height = max.Y - min.Y;
            if (!(height >= 0) || double.IsInfinity(height))
                return;

            if (document.ActSlice(mesh, (double)nudSlice.Value, out var group) && group != null)
            {
                group.Translate(0, height, 0);
                document.ActSelect(group);
                siriusEditorControl1.View?.DoRender();
            }
        }

        private void BtnAddHatch_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var selected = document?.Selected;
            if (selected?.Length != 1 || document.IsSimulationWorking || siriusEditorControl1.Marker?.IsBusy == true)
                return;
            var entity = selected[0];
            var hatchable = entity as IHatchable;
            if (null == hatchable)
                return;

            var rnd = new Random((int)DateTime.Now.Ticks);
            var angle = rnd.NextDouble() * 180 - 90;
            var interval = rnd.NextDouble() / 2.0 + 0.02;

            // line hatch
            var hatch = HatchFactory.CreateLine(angle, interval);
            //or polygon hatch
            //var hatch = HatchFactory.CreatePolygon(interval);
            hatch.Joint = HatchJoints.Miter;
            hatch.Exclude = 0.05;
            hatch.IsZigZag = true;
            hatch.Sort = HatchSorts.None;
            //hatch.Sort = HatchSorts.Near; // nearest. greedy 
            //hatch.Sort = HatchSorts.Global; //slow calculation but mark time optimized

            var colors = SpiralLab.Sirius3.UI.Config.EntityPenColors;
            if (colors == null || colors.Length == 0)
                return;
            hatch.ModelColor = colors[rnd.Next(colors.Length)].ToDVec3();

            hatchable.AddHatch(hatch);
            //or
            //document.ActAddHatch(hatchable, hatch);

            hatchable.HatchMarkOption = HatchMarkOptions.HatchFirst;

            // regenerate hatch within entity
            document.ActRegen();

            siriusEditorControl1.View?.DoRender();
        }

        private async void BtnSimulationStart_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            var selected = document?.Selected;
            if (selected?.Length != 1 || document.IsSimulationWorking || siriusEditorControl1.Marker?.IsBusy == true)
                return;
            var entity = selected[0];
            var markerable = entity as IMarkerable;
            if (null == markerable || marker == null || !document.ActRegen())
                return;
            
            try
            {
                await document.ActSimulateStart(siriusEditorControl1.View, new[] { entity }, marker, IDocument.SimulationSpeeds.Fast);
            }
            catch (Exception exception)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, exception.Message, "Simulation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSimulationStop_Click(object sender, EventArgs e)
        {
            siriusEditorControl1.Document?.ActSimulateStop();
        }
    }
}
