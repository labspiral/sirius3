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
    /// How to use multiple <see cref="IDocument"/>s
    /// </summary>
    public partial class Form1 : Form
    {
        private bool initializationFailed;

        
        IDocument docOriginal = null;
        IDocument doc1 = null;
        IDocument doc2 = null;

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
                if (closeAfterCleanup) return;
                e.Cancel = true;
                if (cleanupStarted) return;
                var dlgResult = initializationFailed ? DialogResult.Yes : MessageBox.Show(this, $"Do you really want to terminate program ?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dlgResult != DialogResult.Yes)
                {
                    // is marker need to abort ?
                    // 마킹 중단 여부 확인 ?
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
                    // 문서 해제s
                    viewerControl1.Document = null;
                    siriusEditorControl1.Document = null;
                    docOriginal?.Dispose();
                    doc1?.Dispose();
                    doc2?.Dispose();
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

            this.btnOriginal.Click += (s, e) =>
            {
                // Revert to original document
                if (!ChangeDocument(docOriginal))
                    return;
                viewerControl1.Document = docOriginal;

                // Redraw at Editor 
                siriusEditorControl1.View.DoRender();

                // Zoom to fit
                viewerControl1.View.ActiveCamera?.ZoomFit(viewerControl1.View, docOriginal.ActivePage.ActiveLayer);
                // Redraw at Viewer
                viewerControl1.View.DoRender();
            };

            this.btnDoc1.Click += (s, e) =>
            {
                if (null == doc1)
                {
                    // Create test entity
                    doc1 = DocumentFactory.CreateDefault();
                    var entity = EntityFactory.CreateText("Tahoma", FontStyle.Bold, "DOCUMENT 1", 20);
                    if (!doc1.ActAdd(entity))
                    {
                        doc1.Dispose();
                        doc1 = null;
                        return;
                    }
                }
                // Change to document1 
                if (!ChangeDocument(doc1))
                    return;
                viewerControl1.Document = doc1;

                // Redraw at Editor 
                siriusEditorControl1.View.DoRender();

                // Zoom to fit
                viewerControl1.View.ActiveCamera?.ZoomFit(viewerControl1.View, doc1.ActivePage.ActiveLayer);
                // Redraw at Viewer
                viewerControl1.View.DoRender();
            };

            this.btnDoc2.Click += (s, e) =>
            {
                if (null == doc2)
                {
                    // Create test entity
                    doc2 = DocumentFactory.CreateDefault();
                    var entity = EntityFactory.CreateText("Arial", FontStyle.Bold, "DOCUMENT 2", 20);
                    if (!doc2.ActAdd(entity))
                    {
                        doc2.Dispose();
                        doc2 = null;
                        return;
                    }
                }
                // Change to document2 
                if (!ChangeDocument(doc2))
                    return;
                viewerControl1.Document = doc2;

                // Redraw at Editor 
                siriusEditorControl1.View.DoRender();

                // Zoom to fit
                viewerControl1.View.ActiveCamera?.ZoomFit(viewerControl1.View, doc2.ActivePage.ActiveLayer);
                // Redraw at Viewer
                viewerControl1.View.DoRender();
            };
        }

        private bool ChangeDocument(IDocument document)
        {
            var marker = siriusEditorControl1.Marker;
            if (marker == null || marker.IsBusy || document?.ActivePage?.ActiveLayer == null
                || document.IsSimulationWorking || !document.ActRegen())
                return false;

            var previous = siriusEditorControl1.Document;
            if (previous?.IsSimulationWorking == true)
                return false;
            siriusEditorControl1.Document = document;
            if (!ReferenceEquals(siriusEditorControl1.Document, document))
                return false;

            if (!marker.Ready(document))
            {
                siriusEditorControl1.Document = previous;
                if (previous != null && ReferenceEquals(siriusEditorControl1.Document, previous))
                    marker.Ready(previous);
                viewerControl1.Document = siriusEditorControl1.Document;
                Trace.TraceError("Marker preparation failed during document switch.");
                return false;
            }
            return true;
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
            docOriginal = siriusEditorControl1.Document;
            if (!EditorHelper.CreateDevices(out IRtc rtc, out ILaser laser, out IDInput dInExt1, out IDInput dInLaserPort, out IDOutput dOutExt1, out IDOutput dOutExt2, out IDOutput dOutLaserPort, out IPowerMeter powerMeter, out IMarker marker))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            siriusEditorControl1.RegisterDevices(rtc, laser, powerMeter, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, marker);

            viewerControl1.Document = docOriginal;

            if (!marker.Ready(docOriginal, siriusEditorControl1.View, rtc, laser, powerMeter))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
        }
    }
}
