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
using SpiralLab.Sirius3.UI.WinForms;
using SpiralLab.Sirius3;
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
        private volatile bool cleanupStarted;
        private bool setupFailed;

        const int instanceCount = 2;
        const int multibeamPairIndex = 0;

        readonly RadioButton[] modeRadioButtons;
        readonly RadioButton[] sideRadioButtons;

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
                var dlgResult = setupFailed ? DialogResult.Yes : System.Windows.Forms.MessageBox.Show(this, $"Do you really want to terminate program ?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                    // Only the last registered head owns the shared laser during cleanup.
                    var lasers = siriusMultiEditorControl1.Lasers;
                    if (lasers != null && lasers.Length >= 2 && lasers[0] != null && ReferenceEquals(lasers[0], lasers[1]))
                        lasers[0] = null;
                    try { await siriusMultiEditorControl1.DisposeDevices(); }
                    catch (Exception deviceException) { System.Diagnostics.Trace.WriteLine(deviceException); }

                    // Dispose document
                    // 문서 해제
                    var doc = siriusMultiEditorControl1.Document;
                    try { siriusMultiEditorControl1.Dispose(); }
                    finally { doc?.Dispose(); }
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

            modeRadioButtons = new[] { rbModeNone, rbModeHead1, rbModeHead2, rbModeBoth };
            for (int i = 0; i < modeRadioButtons.Length; i++)
            {
                modeRadioButtons[i].CheckedChanged += RbMode_CheckedChanged;
            }

            sideRadioButtons = new[] { rbHead1Side, rbHead2Side };
            for (int i = 0; i < sideRadioButtons.Length; i++)
            {
                sideRadioButtons[i].CheckedChanged += RbSide_CheckedChanged;
            }

            this.btnCheckPins.Click += BtnCheckPins_Click;
            this.btnReady.Click += BtnReady_Click;
            this.btnStart.Click += BtnStart_Click;
            this.btnStop.Click += BtnStop_Click;
            this.btnReset.Click += BtnReset_Click;
        }

        /// <summary>
        /// Form load
        /// 폼 로드
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Need to equipped with 2instances and multibeam option at library option.
            //Core.License(out var licenseInfo);
            //Debug.Assert(licenseInfo.RtcLicenseMax == instanceCount);
            //Debug.Assert(licenseInfo.IsMultiBeamLicensed);

            // Initialize RTC MultiBeam instances (MultiBeamIndex: 0, 1 for Pair 0)
            // RTC 멀티빔 인스턴스 초기화 (멀티빔 인덱스 0, 1은 페어 0을 형성함) (멀티빔 인덱스 2, 3은 페어 1을 형성함)
            // 初始化 RTC 多光束实例（多光束索引 0、1 组成第 0 对）
            siriusMultiEditorControl1.MaxDeviceCounts = instanceCount;

            // single laser source
            if (!EditorHelper.CreateLaser(0, out var laser) || laser == null)
            {
                setupFailed = true;
                Enabled = false;
                System.Windows.Forms.MessageBox.Show(this, "Could not initialize the shared laser.",
                    "MultiBeam", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(new Action(Close));
                return;
            }

            // two scanheads (with 2 rtc cards)
            {
                int index = 0;
                // Create devices
                // 장치 생성
                if (!EditorHelper.CreateDevices(index, 0, laser, out var rtcMultiBeam, out IDInput dInExt1, out IDInput dInLaserPort, out IDOutput dOutExt1, out IDOutput dOutExt2, out IDOutput dOutLaserPort, out IPowerMeter powerMeter, out IMarker marker))
                {
                    // No editor has taken ownership of the shared laser yet.
                    try { laser.Dispose(); }
                    catch (Exception exception) { Trace.WriteLine(exception); }
                    setupFailed = true;
                    Enabled = false;
                    System.Windows.Forms.MessageBox.Show(this, $"Could not initialize multibeam head {index + 1}.",
                        "MultiBeam", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    BeginInvoke(new Action(Close));
                    return;
                }
                siriusMultiEditorControl1.RegisterDevices(index, rtcMultiBeam, laser, powerMeter, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, marker);
                if (!marker.Ready(siriusMultiEditorControl1.Document, siriusMultiEditorControl1.View, rtcMultiBeam, laser, powerMeter))
                {
                    setupFailed = true;
                    Enabled = false;
                    System.Windows.Forms.MessageBox.Show(this, $"Could not prepare multibeam head {index + 1}.",
                        "MultiBeam", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    BeginInvoke(new Action(Close));
                    return;
                }

                RenameDIOs(dInExt1, dOutExt1, siriusMultiEditorControl1);
            }

            {
                int index = 1;
                // Create devices
                // 장치 생성
                if (!EditorHelper.CreateDevices(index, 1, laser, out var rtcMultiBeam, out IDInput dInExt1, out IDInput dInLaserPort, out IDOutput dOutExt1, out IDOutput dOutExt2, out IDOutput dOutLaserPort, out IPowerMeter powerMeter, out IMarker marker))
                {
                    setupFailed = true;
                    Enabled = false;
                    System.Windows.Forms.MessageBox.Show(this, $"Could not initialize multibeam head {index + 1}.",
                        "MultiBeam", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    BeginInvoke(new Action(Close));
                    return;
                }
                siriusMultiEditorControl1.RegisterDevices(index, rtcMultiBeam, laser, powerMeter, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, marker);
                if (!marker.Ready(siriusMultiEditorControl1.Document, siriusMultiEditorControl1.View, rtcMultiBeam, laser, powerMeter))
                {
                    setupFailed = true;
                    Enabled = false;
                    System.Windows.Forms.MessageBox.Show(this, $"Could not prepare multibeam head {index + 1}.",
                        "MultiBeam", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    BeginInvoke(new Action(Close));
                    return;
                }

                RenameDIOs(dInExt1, dOutExt1, siriusMultiEditorControl1);
            }

        }

        void RenameDIOs(IDInput dInExt1, IDOutput dOutExt1, SiriusMultiEditorControl siriusMultiEditorControl)
        {
            dInExt1.ChannelNames = new string[1][] {
                new string[16] {
                 "MY TOKEN",
                    "D01",
                    "D02",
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

            dOutExt1.ChannelNames = new string[1][] {
                new string[16] {
                    "PEER TOKEN",
                    "AOM",
                    "D02",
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

            //siriusMultiEditorControl.DIRtcCtrl.AnalogNames[0] = 
            //siriusMultiEditorControl.DIRtcCtrl.AnalogNames[1] = 

            siriusMultiEditorControl.DORtcCtrl.AnalogNames[0] = "AOM";
            siriusMultiEditorControl.DORtcCtrl.AnalogNames[1] = "LASER POWER";
        }

        private void RbMode_CheckedChanged(object sender, EventArgs e)
        {
            var rb = sender as RadioButton;
            if (cleanupStarted || setupFailed || rb == null || !rb.Checked) return;

            RtcMultiBeamHelper.MultiBeamModes mode = RtcMultiBeamHelper.MultiBeamModes.None;
            if (rb == rbModeNone)
                // Safety State (Route laser to Beam Dump)
                // 안전 상태 (레이저를 빔 덤프 경로로 설정)
                // 安全状态（将激光引导至光束卸载区路径）
                mode = RtcMultiBeamHelper.MultiBeamModes.None;
            else if (rb == rbModeHead1)
                // Manual Head Selection (Switch AOM to Head 1 path)
                // 수동 헤드 선택 (AOM을 헤드 1 경로로 스위칭)
                // 手动选择头（将 AOM 切换到 1 号头路径）
                mode = RtcMultiBeamHelper.MultiBeamModes.Head1;
            else if (rb == rbModeHead2)
                // Manual Head Selection (Switch AOM to Head 2 path)
                // 수동 헤드 선택 (AOM을 헤드 2 경로로 스위칭)
                // 手动选择头（将 AOM 切换到 2 号头路径）
                mode = RtcMultiBeamHelper.MultiBeamModes.Head2;
            else if (rb == rbModeBoth)
                // Set Multi-Beam Processing Mode (Pair Index: 0, Mode: Both for exclusive sequential marking)
                // 멀티빔 가공 모드 설정 (페어 인덱스: 0, 모드: Both - 배타적 순차 가공)
                // 设置多光束加工模式（对索引：0，模式：Both - 互斥顺序加工）

                // Exclusive Marking Logic (Each RTC board exchanges tokens via 4-Way Handshake)
                // 배타적 가공 로직 (각 RTC 보드는 4-Way Handshake를 통해 토큰을 교환함)
                // 互斥加工逻辑（每个 RTC 板卡通过 4-Way Handshake 交换令牌）

                // Note: RtcMultiBeamHelper.Modes.Both ensures that ListJumpTo internally handles token acquisition/release.
                // 참고: Modes.Both 설정 시 ListJumpTo 내부에서 토큰 획득/해제 핸드셰이크가 자동으로 수행됩니다.
                // 注意：设置 Modes.Both 时，ListJumpTo 内部会自动执行令牌获取/释放握手。
                mode = RtcMultiBeamHelper.MultiBeamModes.Both;

            RtcMultiBeamHelper.MultiBeamPreperSides side = RtcMultiBeamHelper.MultiBeamPreperSides.Head1;
            if (rbHead1Side.Checked) 
                side = RtcMultiBeamHelper.MultiBeamPreperSides.Head1;
            else if (rbHead2Side.Checked) 
                side = RtcMultiBeamHelper.MultiBeamPreperSides.Head2;

            if (!RtcMultiBeamHelper.SetMode(multibeamPairIndex, mode, side))
                Trace.WriteLine($"Could not set multibeam mode {mode} with preferred side {side}.");
        }

        private void RbSide_CheckedChanged(object sender, EventArgs e)
        {
            var rb = sender as RadioButton;
            if (cleanupStarted || setupFailed || rb == null || !rb.Checked) return;

            var mode = RtcMultiBeamHelper.GetMode(multibeamPairIndex);

            RtcMultiBeamHelper.MultiBeamPreperSides side = RtcMultiBeamHelper.MultiBeamPreperSides.Head1;
            if (rbHead1Side.Checked) side = RtcMultiBeamHelper.MultiBeamPreperSides.Head1;
            else if (rbHead2Side.Checked) side = RtcMultiBeamHelper.MultiBeamPreperSides.Head2;

            if (!RtcMultiBeamHelper.SetMode(multibeamPairIndex, mode, side))
                Trace.WriteLine($"Could not set multibeam mode {mode} with preferred side {side}.");
        }

        private void BtnCheckPins_Click(object sender, EventArgs e)
        {
            if (cleanupStarted || setupFailed) return;
            if (RtcMultiBeamHelper.CheckPins(multibeamPairIndex))
                System.Windows.Forms.MessageBox.Show(this, $"PIN CONNECTION ARE OK !", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            else
                System.Windows.Forms.MessageBox.Show(this, $"PIN CONNECTION ARE NOT OK !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BtnReady_Click(object sender, EventArgs e)
        {
            if (cleanupStarted || setupFailed) return;
            if (!RtcMultiBeamHelper.ReadyMode(multibeamPairIndex))
            {
                using var form = new SpiralLab.Sirius3.UI.WinForms.MessageBox(
                          $"Fail to ready multibeam pair",
                          "MultiBeam",
                          MessageBoxButtons.OK);
                form.ShowDialog(this);
            }
        }

        private IMarker GetMarker(int index)
        {
            var markers = siriusMultiEditorControl1.Markers;
            return markers != null && index < markers.Length ? markers[index] : null;
        }

        private async void BtnStart_Click(object sender, EventArgs e)
        {
            if (cleanupStarted || setupFailed)
                return;

            if (!RtcMultiBeamHelper.IsReady(multibeamPairIndex))
            {
                using var form = new SpiralLab.Sirius3.UI.WinForms.MessageBox(
                    "Prepare the multibeam pair before starting.", "MultiBeam", MessageBoxButtons.OK);
                form.ShowDialog(this);
                return;
            }

            var mode = RtcMultiBeamHelper.GetMode(multibeamPairIndex);
            if (mode == RtcMultiBeamHelper.MultiBeamModes.None)
                return;

            var side = RtcMultiBeamHelper.GetPreperSide(multibeamPairIndex);
            using (var form = new SpiralLab.Sirius3.UI.WinForms.MessageBox(
                $"Do you want to start for {mode} ?", "MultiBeam", MessageBoxButtons.YesNo))
            {
                if (form.ShowDialog(this) != DialogResult.Yes)
                    return;
            }

            if (cleanupStarted || Disposing || IsDisposed || !RtcMultiBeamHelper.IsReady(multibeamPairIndex) ||
                mode != RtcMultiBeamHelper.GetMode(multibeamPairIndex) ||
                side != RtcMultiBeamHelper.GetPreperSide(multibeamPairIndex))
                return;

            try
            {
                bool useFirst = mode != RtcMultiBeamHelper.MultiBeamModes.Head2;
                bool useSecond = mode != RtcMultiBeamHelper.MultiBeamModes.Head1;
                var first = GetMarker(0);
                var second = GetMarker(1);
                if (useFirst && first?.Ready(siriusMultiEditorControl1.Document) != true)
                    return;
                if (useSecond && second?.Ready(siriusMultiEditorControl1.Document) != true)
                    return;

                if (cleanupStarted || Disposing || IsDisposed ||
                    (useFirst && first != GetMarker(0)) ||
                    (useSecond && second != GetMarker(1)))
                    return;

                bool success = true;

                switch (mode)
                {
                    case RtcMultiBeamHelper.MultiBeamModes.None:
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Head1:
                        success &= await first.Start();
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Head2:
                        success &= await second.Start();
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Both:
                        if (!first.IsReady || !second.IsReady || first.IsError || second.IsError ||
                            first.Document.IsSimulationWorking || second.Document.IsSimulationWorking)
                            return;

                        var task1 = first.Start();
                        Task<bool> task2;
                        try { task2 = second.Start(); }
                        catch (Exception error)
                        {
                            Trace.WriteLine(error);
                            task2 = Task.FromResult(false);
                        }
                    
                        var results = await Task.WhenAll(task1, task2); // 둘 다 끝날 때까지 대기
                        success = results[0] && results[1];
                        break;
                }
                if (!success)
                    Trace.WriteLine($"Multibeam start failed for {mode}.");
            }
            catch (Exception error)
            {
                Trace.WriteLine(error);
            }
        }

        private async void BtnStop_Click(object sender, EventArgs e)
        {
            if (cleanupStarted || setupFailed) return;
            var mode = RtcMultiBeamHelper.GetMode(multibeamPairIndex);
            var first = GetMarker(0);
            var second = GetMarker(1);

            try
            {
                bool success = true;
                switch (mode)
                {
                    case RtcMultiBeamHelper.MultiBeamModes.None:
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Head1:
                        success &= first != null && await first.Stop();
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Head2:
                        success &= second != null && await second.Stop();
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Both:
                        // Stop both heads even if one marker is missing or throws.
                        var t1 = Task.FromResult(false);
                        var t2 = Task.FromResult(false);
                        try { if (first != null) t1 = first.Stop(); }
                        catch (Exception error) { Trace.WriteLine(error); }
                        try { if (second != null) t2 = second.Stop(); }
                        catch (Exception error) { Trace.WriteLine(error); }

                        var results = await Task.WhenAll(t1, t2);
                        success = results[0] && results[1];
                        break;
                }
                if (!success)
                    Trace.WriteLine($"Multibeam stop failed for {mode}.");
            }
            catch (Exception error)
            {
                Trace.WriteLine(error);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            if (cleanupStarted || setupFailed) return;
            var mode = RtcMultiBeamHelper.GetMode(multibeamPairIndex);
            var first = GetMarker(0);
            var second = GetMarker(1);
            try
            {
                bool success = true;

                switch (mode)
                {
                    case RtcMultiBeamHelper.MultiBeamModes.None:
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Head1:
                        success &= first != null && first.Reset();
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Head2:
                        success &= second != null && second.Reset();
                        break;
                    case RtcMultiBeamHelper.MultiBeamModes.Both:
                        try { success &= first != null && first.Reset(); }
                        catch (Exception error) { Trace.WriteLine(error); success = false; }
                        success &= second != null && second.Reset();
                        break;
                }
                if (!success)
                    Trace.WriteLine($"Multibeam reset failed for {mode}.");
            }
            catch (Exception error)
            {
                Trace.WriteLine(error);
            }
        }
    }
}
