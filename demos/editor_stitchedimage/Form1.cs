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
    /// Stitched image demo
    /// 스티치 이미지 데모
    /// </summary>
    public partial class Form1 : Form
    {
        private bool initializationFailed;



        readonly MyCamera myCamera = new MyCamera(0, "TestCamera");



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

            btnGrabImage.Enabled = false;
            btnClear.Enabled = false;
            this.btnCreateStitchedImage.Click += BtnCreateStitchedImage_Click;
            this.btnGrabImage.Click += BtnGrabImage_Click;
            this.btnClear.Click += BtnClear_Click;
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

            // Register devices to control
            // 컨트롤에 장치 등록
            siriusEditorControl1.RegisterDevices(rtc, laser, powerMeter, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, marker);

            // Ready marker
            // 마커 준비
            if (!marker.Ready(siriusEditorControl1.Document, siriusEditorControl1.View, rtc, laser, powerMeter))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
        }


        private void UpdateCaptureButtons(bool loading = false)
        {
            bool ready = !loading && ReferenceEquals(siriusEditorControl1.View?.StitchedImage?.Source, myCamera);
            btnCreateStitchedImage.Enabled = !loading;
            btnGrabImage.Enabled = ready;
            btnClear.Enabled = ready;
        }

        private void BtnCreateStitchedImage_Click(object sender, EventArgs e)
        {
            var view = siriusEditorControl1.View;
            if (view == null || !btnCreateStitchedImage.Enabled)
                return;

            // Create stitched image entity
            // 스티치 이미지 개체 생성
            var stitched = new EntityStitchedImage(
                myCamera,
                MyCamera.Rows, MyCamera.Cols,
                MyCamera.WidthPixels, MyCamera.HeightPixels,
                MyCamera.FovWidth, MyCamera.FovHeight);

            view.StitchedImage = stitched;
            UpdateCaptureButtons();
        }

        private async void BtnGrabImage_Click(object sender, EventArgs e)
        {
            var view = siriusEditorControl1.View;
            var stitched = view?.StitchedImage;
            if (!btnGrabImage.Enabled || !ReferenceEquals(stitched?.Source, myCamera))
                return;

            UpdateCaptureButtons(loading: true);
            try
            {
                // Simulate grabbing images from a camera by opening image files.
                // 카메라 이미지 취득을 외부 파일 로딩으로 시뮬레이션해서 테스트
                string[] files;
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = $"Open {MyCamera.Rows * MyCamera.Cols} images of {MyCamera.WidthPixels}x{MyCamera.HeightPixels} pixels";
                    dialog.Multiselect = true;
                    dialog.Filter = "Image files (jpg, jpeg, bmp, png, gif, tif, tiff)|*.jpg;*.jpeg;*.bmp;*.png;*.gif;*.tif;*.tiff|All files (*.*)|*.*";
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;
                    files = dialog.FileNames;
                }

                var scanner = siriusEditorControl1.Scanner;
                await System.Threading.Tasks.Task.Run(() => myCamera.MoveAndGrabs(stitched, scanner, files));
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex);
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, ex.Message, "Image capture", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    UpdateCaptureButtons();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            var view = siriusEditorControl1.View;
            var stitched = view?.StitchedImage;
            // Clear stitched image
            // 스티치 이미지 초기화
            if (btnClear.Enabled && ReferenceEquals(stitched?.Source, myCamera))
                stitched.ClearImages();
        }
    }
}
