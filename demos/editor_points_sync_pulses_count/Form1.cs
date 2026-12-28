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
using System.Diagnostics;
using SpiralLab.Sirius3;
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
    /// Points marking with synchronization by external pulse counts demo
    /// 외부 펄스 개수 동기화를 이용한 포인트 마킹 데모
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

            this.btnCreateEntities.Click += BtnCreateEntities_Click;
            this.btnStartStop.Click += BtnStartStop_Click;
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

            // Allowed RTC5 or 6 only
            // RTC5, 6 카드만 지원됨
            if (!(rtc is Rtc5 || rtc is Rtc6) || !(rtc is IRtcSignalLevel))
            {
                EditorHelper.DisposeUnregisteredDevices(marker, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, powerMeter, laser, rtc);
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "This example requires an RTC5 or RTC6 with DIGITAL IN1 on the laser port.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // External SYNC signal edge level configuration
            // 외부 동기화 신호의 엣지 레벨 설정
            ConfigLASERPORT_DIN1_Pin_SignalLevel(rtc, true);

            // Additional synchronization options
            // 부가적인 동기화 옵션 설정
            if (rtc is Rtc5 rtc5)
            {
                ConfigOutputSynchronization(rtc5);
            }
            else if (rtc is Rtc6 rtc6)
            {
                // Choose only one of the following:
                // 아래 두 기능 중 하나만 선택하여 사용:
                // ConfigLASER1Synchronization(rtc6);
                // or
                ConfigLASER1Synchronization(rtc6); // RTC6 only / RTC6 전용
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

        /// <summary>
        /// Configure D.IN1 signal edge (falling or rising) for external pulse counting
        /// D.IN1 신호 엣지(상승/하강) 설정 (외부 펄스 개수 카운팅용)
        /// <para>
        /// <see cref="EntityPen.PixelPulses"/> 설정된 펄스 개수만큼, DIGITAL IN1 핀에 입력되는 외부 펄스에 대해 상승 모서리에서 셀지, 하강 모서리에서 셀지를 결정합니다.
        /// 외부 펄스 신호는 RTC 보드의 LASER 커넥터에 있는 DIGITAL IN1 핀에 반드시 연결해야 합니다.
        /// LASER 커넥터의 DIGITAL IN1 핀으로 레이저 소스의 Sync Out 신호를 입력시킵니다.
        /// DIGITAL IN1 핀으로 입력받는 외부 신호는 레이저 소스 자체의 실제 발진(공진) 주기와 일치하는 마스터 클럭(Master Clock) 또는 펄스 동기(Sync) 신호여야 합니다.
        /// </para>        /// </summary>
        /// <param name="rtc"></param>
        /// <param name="isDIGITALIN1FallingEdge"></param>
        void ConfigLASERPORT_DIN1_Pin_SignalLevel(IRtc rtc, bool isDIGITALIN1FallingEdge = true)
        {
            // External SYNC signal must be connected to DIGITAL IN1 pin on LASER connector
            // 외부 펄스 신호는 RTC 보드의 LASER 커넥터에 있는 DIGITAL IN1 핀에 반드시 연결해야 합니다.
            var rtcSignalLevel = rtc as IRtcSignalLevel;
            Debug.Assert(rtcSignalLevel != null);

            if (rtc is Rtc5 rtc5)
            {
                var lcs = rtc5.LaserControlSignal;
                if (isDIGITALIN1FallingEdge)
                    lcs.Remove(Rtc5LaserControlSignal.Bit.ExtSignalPulseRisingEdge);
                else
                    lcs.Add(Rtc5LaserControlSignal.Bit.ExtSignalPulseRisingEdge);
                rtc5.LaserControlSignal = lcs;
            }
            else if (rtc is Rtc6 rtc6)
            {
                var lcs = rtc6.LaserControlSignal;
                if (isDIGITALIN1FallingEdge)
                    lcs.Remove(Rtc6LaserControlSignal.Bit.ExtSignalPulseRisingEdge);
                else
                    lcs.Add(Rtc6LaserControlSignal.Bit.ExtSignalPulseRisingEdge);
                rtc6.LaserControlSignal = lcs;
            }
        }

        /// <summary>
        /// Configure Output Synchronization (Sync scanner motion to external clock via D.IN1)
        /// <para>
        /// 출력 동기화(혹은 스캐너 모션 외부 클럭 동기화) 기능 켜기
        /// DIGITAL IN1 핀으로 입력되는 외부 펄스 신호 타이밍을 사용해 스캐너의 위치를 맞춰주는 역할을 합니다.
        /// 작동 원리:
        /// 이 기능을 켜면 RTC5,6 보드는 DIGITAL IN1 핀으로 입력되는 외부 레이저 펄스 신호(마스터 클럭)를 모니터링합니다.
        /// 마킹 명령어(mark, arc, ellipse 등)가 시작될 때, 명령어의 시작 시점과 실제 첫 번째 레이저 펄스가 나오는 시점 사이의 시간 차이(위상 편이)를 계산하여 스캐너 거울의 출력 위치를 자동으로 보정합니다.
        /// 사용 목적:
        /// 프리 러닝 레이저 사용 시 레이저 펄스의 무작위한 위상 차이로 인해 선을 반복해서 그을 때 시작점이 들쭉날쭉해지는 현상(Jittery line images)을 방지하고,항상 일정한 위치에서 선이 시작되도록(flush line starts) 보장합니다.
        /// <para>
        /// </summary>
        /// <param name="rtc"></param>
        void ConfigOutputSynchronization(IRtc rtc)
        {
            // Sync scanner position based on external laser pulse timing to prevent jitter
            // 외부 레이저 펄스 타이밍에 따라 스캐너 위치를 동기화하여 시작점 떨림(Jitter) 방지
            if (rtc is Rtc5 rtc5)
            {
                var lcs = rtc5.LaserControlSignal;
                lcs.Add(Rtc5LaserControlSignal.Bit.OutputSynchronization);
                rtc5.LaserControlSignal = lcs;
            }
            else if (rtc is Rtc6 rtc6)
            {
                var lcs = rtc6.LaserControlSignal;
                lcs.Add(Rtc6LaserControlSignal.Bit.OutputSynchronization);
                rtc6.LaserControlSignal = lcs;
            }
        }

        /// <summary>
        /// Configure LASER1 Synchronization (Sync LASER1 signal phase to external clock via D.IN1)
        /// LASER1 동기화 설정 (D.IN1을 통한 외부 클럭에 LASER1 신호 위상 동기화)
  		/// <para>
		/// 펄스 동기화 모드(Pulse Synchronization) 기능 켜기 (RTC6 고유기능)
        /// 이 기능 역시 DIGITAL IN1 핀으로 입력되는 외부 펄스 신호를 사용합니다.
        /// 앞선 OutputSynchronization 스캐너의 움직임으로 동기화 하는 것과 달리, RTC6 보드가 내보내는 LASER1 펄스의 출력 타이밍 자체를 외부 클럭에 맞추는 기능입니다.
        /// LASER1 신호가 외부 클럭과 위상(Phase)까지 완벽하게 일치하게 나가도록 만듭니다.
        ///
        /// 내부에서 생성되는 개별 레이저 펄스(LASER1)의 출력 타이밍을 외부에서 들어오는 레이저의 클럭 신호에 정확하게 맞추기 위해 사용되는 기능입니다.
        /// 이 모드가 활성화되면, RTC6 보드는 지정된 LASER1 펄스를 즉시 내보내지 않고 DIGITAL IN1 핀을 통해 새로운 외부 클럭 신호 펄스가 감지될 때까지 출력을 지연(대기)시킵니다.
        /// 외부 신호가 감지되면 그에 맞춰 펄스를 출력하므로 외부 레이저 소스와의 완벽한 위상 동기화가 가능해집니다.
        /// 
        /// 주의사항: OutputSynchronization 와 함께 사용하는것은 금지됩니다. 2개중 하나의 기능만 사용하세요.
        /// </para>        /// </summary>
        /// <param name="rtc6"></param>
        void ConfigLASER1Synchronization(Rtc6 rtc6)
        {
            // Perfect phase synchronization with external laser source (RTC6 only)
            // 외부 레이저 소스와의 완벽한 위상 동기화 (RTC6 전용)
            // Note: Do not use with OutputSynchronization simultaneously
            // 주의: OutputSynchronization과 동시에 사용하는 것은 금지됩니다.
            rtc6.CtlLASER1Synchronization(true, 0);
        }

        /// <summary>
        /// Create test entities and initialize pen values
        /// 테스트 엔티티 생성 및 펜 파라메터 초기화
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCreateEntities_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            if (cleanupStarted || siriusEditorControl1.Marker?.IsBusy != false
                || document == null || !document.ActNew())
                return;

            // Create massive points
            // 대량의 포인트 생성
            CreateEntities();

            // Configure pen for sync pulses
            // 펄스 동기화를 위한 펜 설정
            EditPenValues();
        }

        /// <summary>
        /// Create a large point cloud and optimize its path
        /// 대량의 포인트 클라우드 생성 및 경로 최적화
        /// </summary>
        void CreateEntities()
        {
            var document = siriusEditorControl1.Document;

            var rnd = new Random((int)DateTime.Now.Ticks);
            const int pointCounts = 10_000;
            var tempPoints = new List<DVec3>(pointCounts);
            for (int v = 0; v < pointCounts; v++)
            {
                double x = rnd.NextDouble() * 100.0 - 50.0;
                double y = rnd.NextDouble() * 100.0 - 50.0;
                double z = 0;
                tempPoints.Add(new DVec3(x, y, z));
            }

            // Create Points entity
            // 포인트(Points) 엔티티 생성
            var points = EntityFactory.CreatePoints(tempPoints);

            // Path optimizer for points (using TSP algorithm)
            // 경로 최적화 적용 (TSP 알고리즘 사용)
            points.Sort( EntityPoints.PointSorts.Global);

            var color = SpiralLab.Sirius3.UI.Config.EntityPenColors[0]; // Color.White / 흰색 펜
            points.ColorMode = EntityModelBase.ColorModes.Model;
            points.ModelColor = color.ToDVec3();

            document.ActAdd(points);
        }

        /// <summary>
        /// Configure pen parameters for pulse-count based marking
        /// 펄스 개수 기반 마킹을 위한 펜 파라메터 설정
        /// </summary>
        void EditPenValues()
        {
            var document = siriusEditorControl1.Document;
            var entityPenColor = SpiralLab.Sirius3.UI.Config.EntityPenColors[0]; // Color.White
            document.FindByEntityPenColor(entityPenColor, out var entityPen);

            // Use Jump and Shoot mode
            // 점프 및 가공(Jump and Shoot) 모드 사용
            entityPen.RasterMode = RasterModes.JumpAndShoot;

            // Pixel time: Max wait (timeout) time for each dot (usec)
            // 최대 대기(타임아웃) 시간 설정 (usec)
            entityPen.PixelTime = 100;

            // Configure external pulse counting:
            // 외부 펄스 카운팅 설정:
            // If PixelPulses > 0:
            //   RTC waits for specified number of edges from D.IN1 on LASER connector
            //   Scanner position is fixed during execution to mark precise dots.
            // PixelPulses > 0 인 경우:
            //   LASER 커넥터의 D.IN1 핀으로 들어오는 신호 엣지 개수를 세어 동기화된 펄스 출력
            //   명령 실행 중 스캐너 위치는 고정되어 정밀한 점(Dot) 가공에 사용됨
 			//   이 명령어가 실행되는 동안 스캐너의 위치는 이동하지 않고 제자리에 고정되며, 외부 펄스의 개수를 정확히 세어 점(Dot)을 가공하는 데 사용.
            //   PixelTime 시간 동안 외부 신호(LASER 커넥터의 DIGITAL IN1)의 엣지가 감지되는 순간 LASERON 신호가 켜집니다. 
            //   PixelTime 은 펄스를 대기하는 시간으로 사용되며, 시간내에 외부 펄스가 아예 들어오지 않으면 LASERON 신호는 켜지지 않으며,
            //   지정된 개수보다 더 많은 펄스가 들어오면 초과분은 무시됩니다. 
            //   지정된 펄스 개수가 들어오는 동안 레이저가 켜진 상태로 유지되지만, 최대 유지 시간은 PixelTime 설정 시간에 의해 제한됩니다. 
            //   외부 펄스 신호는 반드시 LASER 커넥터의 DIGITAL IN1 핀에 TTL 레벨로 공급되어야 하고, IRtcSignalLevel.CtlLaserControlSignal 을 이용해 상승(혹은 하강) 에지를 설정할 수 있습니다.             entityPen.PixelPulses = 5;

            // Break waiting immediately if pulse count is reached
            // 목표 펄스 개수 도달 시 즉시 대기 종료 및 다음 명령 수행
            entityPen.IsPixelPulsesExit = true;

            // Optional: Hard Jump configuration
            // 선택 사항: 하드 점프(Hard Jump) 설정
            // Note: Hard Jump moves to target directly without microsteps, bypassing mechanical settling time.
            // 참고: 하드 점프는 마이크로스텝 분할 없이 목표 위치로 직접 이동하며 기계적 진동 대기 시간을 생략함.
            // entityPen.IsHardJump = true;
            // 일반적인 점프(jump)나 마킹(mark) 명령어들이 목표점까지의 궤적을 10µs 단위의 여러 마이크로스텝(Microsteps)으로 쪼개어 부드럽게 이동하는 것과 달리,
            // Hard Jump 기능은 모든 점프를 궤적을 쪼개지 않고 단일 클럭 주기에 목표 위치로 직접 이동시킵니다. 
            // 마이크로스텝 분할 없이 사용자가 직접 위치를 제어하므로, 명령어를 연속 호출할 때 스캔 시스템의 동적 물리 한계(가속도, 속도 등)를 초과하지 않도록 궤적을 설계할 책임이 전적으로 사용자에게 있습니다. 
            // 주의사항: 일반적인 점프는 이동 후 설정된 ScannerJumpDelay 만큼 자동으로 대기하여 거울의 기계적 진동이 멈출 시간을 줍니다.
            // 하지만 IsHardJump 사용시 이전 명령어의 지연 시간은 기다리지만, 명령어 자체적으로는 새로운 스캐너 지연을 절대 발생시키지 않습니다.
            // 따라서 IsHardJump 에 의해 점프 이동 직후 곧바로 가공을 실행하면, 미러가 아직 목표 위치에 도달하지 못했거나 진동(Settling)이
            // 끝나지 않은 상태에서 레이저가 방출되어 위치가 어긋날 수 있습니다. 
            // 해결책: 미러가 완전히 정착할 수 있도록 LaserOnDelay, LaserOffDelay 지연값을 사용해 레이저 켜짐을 늦추는것을 활용해야 합니다.
            //entityPen.LaserOnDelay =
            //entityPen.LaserOffDelay =
        }

        /// <summary>
        /// Start or Stop marking process
        /// 마킹 시작 또는 중지
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void BtnStartStop_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            if (cleanupStarted || marker == null)
                return;

            try
            {
                if (marker.IsBusy)
                {
                    // Stop marking
                    // 마킹 중지
                    if (await marker.Stop() && !cleanupStarted && marker == siriusEditorControl1.Marker && !marker.IsBusy)
                        marker.Reset();
                }
                else
                {
                    if (document == null || document.IsSimulationWorking)
                        return;
                    var page = document.Page;
                    if (!marker.Reset() || !marker.Ready(document))
                        return;
                    if (cleanupStarted || Disposing || IsDisposed || marker != siriusEditorControl1.Marker || page != document.Page)
                        return;

                    // Start marking current page
                    // 현재 페이지 마킹 시작
                    await marker.Start(page);
                }
            }
            catch (Exception error)
            {
                Trace.WriteLine(error);
            }
        }
    }
}
