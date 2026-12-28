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

            this.btnZPL1.Click += BtnZPL1_Click;
            this.btnZPL2.Click += BtnZPL2_Click;
            this.btnZPL3.Click += BtnZPL3_Click;

            this.btnFontLoader.Click += BtnFontLoader_Click;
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
      
        private void BtnZPL1_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            document.ActNew();

            var zplText = @"^XA
^MNN         
^LL800       
^PW576       

^CI28        
^CW1,E:SIMSUN.FNT 

       
^FO180,40^A1N,40,40^FD销售结账单^FS

       
^FO30,100^GB516,2,2^FS

^FO30,120^A1N,24,24^FD订单编号: TXN20260701001^FS
^FO30,150^A1N,24,24^FD交易时间: 2026-07-01 15:30:22^FS
^FO30,180^A1N,24,24^FD收银员: 张三^FS

^FO30,220^GB516,2,2^FS

^FO30,240^A1N,24,24^FD商品名称^FS
^FO320,240^A1N,24,24^FD数量^FS
^FO440,240^A1N,24,24^FD金额^FS

^FO30,280^A1N,24,24^FD冰美式咖啡 (L)^FS
^FO330,280^A1N,24,24^FD1^FS
^FO440,280^A1N,24,24^FD28.00^FS

^FO30,315^A1N,24,24^FD芝士蛋糕^FS
^FO330,315^A1N,24,24^FD2^FS
^FO440,315^A1N,24,24^FD76.00^FS

^FO30,360^GB516,2,2^FS

^FO30,390^A1N,26,26^FD合计数量:^FS
^FO150,390^A1N,26,26^FD3^FS
^FO320,390^A1N,30,30^FD应付金额:^FS
^FO440,390^A1N,30,30^FD¥104.00^FS

^FO320,430^A1N,26,26^FD微信支付:^FS
^FO440,430^A1N,26,26^FD¥104.00^FS

^FO30,480^GB516,1,1^FS

^FO150,510^A1N,24,24^FD谢谢惠顾，欢迎下次光临！^FS

^FO138,560^BY2,3,60^BCN,60,Y,N,N^FDTXN20260701001^FS

^XZ
";

            var entity = EntityFactory.CreateImageZPL(3 * 25.4, 3.5 * 25.4, zplText, EntityImageZPL.DotsPerMMs.Dots8_203DPI);
            entity.AlignmentXY = AlignmentXYs.MiddleCenter;
            document.ActAdd(entity);

            siriusEditorControl1.View?.DoRender();
        }

        private void BtnZPL2_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            document.ActNew();

            string zplText = @"^XA
^CI28
^PW576
^LL640
^LH0,0

^CWZ,E:KFONT.TTF

^FO35,35
^AZN,32,32
^FD[대기번호]^FS

^FO0,80
^A0N,110,95
^FB576,1,0,C,0
^FD006^FS

^FO0,205
^AZN,34,34
^FB576,1,0,C,0
^FD[주 문 서]^FS

^FO35,285
^GB506,1,1^FS

^FO90,305
^AZN,31,31
^FD상 품 명^FS

^FO405,305
^AZN,31,31
^FD수량^FS

^FO35,350
^AZN,30,30
^FD[포장](아이스)아메리카노^FS

^FO410,350
^AZN,30,30
^FD1 개^FS

^FO55,385
^AZN,28,28
^FD└▶[포장]600ml^FS

^FO55,420
^AZN,28,28
^FD└▶[포장]시그니처원두^FS

^FO55,455
^AZN,28,28
^FD└▶[포장]기본(2샷)^FS

^FO35,505
^GB506,1,1^FS

^FO125,530
^AZN,32,32
^FD총주문금액 :^FS

^FO380,530
^AZN,32,32
^FD2,000 원^FS

^FO35,575
^AZN,30,30
^FD2026/06/28 09:37^FS

^XZ";

            var entity = EntityFactory.CreateImageZPL(3 * 25.4, 3.2 * 25.4, zplText, EntityImageZPL.DotsPerMMs.Dots8_203DPI);
            entity.AlignmentXY = AlignmentXYs.MiddleCenter;
            document.ActAdd(entity);

            siriusEditorControl1.View?.DoRender();
        }

        private void BtnZPL3_Click(object sender, EventArgs e)
        {
            var document = siriusEditorControl1.Document;
            document.ActNew();

            string zplText = @"^XA

d^CI28
^PW400
^LL600
^LH0,0

Horizontal Rule
^FO20,100^GB360,1,1^FS

Header
^FO20,30^A0N,30,30^FB360,1,C,0^FDSTORE RECEIPT^FS
^FO20,70^A0N,20,20^FB360,1,C,0^FD123 Shopping St, New York^FS

Info
^FO20,120^A0N,20,20^FDDate: 2026-06-30^FS
^FO20,145^A0N,20,20^FDTime: 10:54 AM^FS
^FO20,170^A0N,20,20^FDReceipt #: 987654321^FS

Horizontal Rule
^FO20,205^GB360,1,1^FS

Items Header
^FO20,220^A0N,20,20^FDItem^FS
^FO320,220^A0N,20,20^FDPrice^FS

Item 1
^FO20,250^A0N,20,20^FDWireless Mouse^FS
^FO320,250^A0N,20,20^FD$25.00^FS

Item 2
^FO20,285^A0N,20,20^FDKeyboard^FS
^FO320,285^A0N,20,20^FD$45.00^FS

Horizontal Rule
^FO20,320^GB360,1,1^FS

Totals
^FO20,335^A0N,20,20^FDSubtotal:^FS
^FO320,335^A0N,20,20^FD$70.00^FS

^FO20,365^A0N,20,20^FDTax (8.25%):^FS
^FO320,365^A0N,20,20^FD$5.78^FS

^FO20,395^A0N,25,25^FB150,1,L,0^FDTOTAL:^FS
^FO250,395^A0N,25,25^FB130,1,R,0^FD$75.78^FS

Horizontal Rule
^FO20,435^GB360,1,1^FS

Barcode
^FO60,455^BY2,3^BCN,60,Y,N,N^FD987654321^FS

Footer
^FO20,550^A0N,20,20^FB360,1,C,0^FDTHANK YOU FOR SHOPPING!^FS

^XZ
";

            var entity = EntityFactory.CreateImageZPL(2 * 25.4, 3 * 25.4, zplText, EntityImageZPL.DotsPerMMs.Dots8_203DPI);
            entity.AlignmentXY = AlignmentXYs.MiddleCenter;
            document.ActAdd(entity);

            siriusEditorControl1.View?.DoRender();
        }

        private void BtnFontLoader_Click(object sender, EventArgs e)
        {
            // BinaryKits: offline library (BinaryKits 라이브러리: 오프라인 지원)
            //SpiralLab.Sirius3.UI.Config.ZPLService = SpiralLab.Sirius3.UI.Config.ZPLServices.BinaryKits;

            // Used when the ZPL font identifier is '0'. Multiple candidates can be separated with ';', '|', or ','. 
            // ZPL 폰트 식별자가 '0'일 때 사용됩니다. 여러 후보는 ';', '|', ','로 구분할 수 있습니다.
            SpiralLab.Sirius3.UI.Config.ZPLBinaryKitsDefaultFont = "Arial Narrow;Arial;Helvetica";

            //SpiralLab.Sirius3.UI.Config.ZPLBinaryKitsFonts.Clear();
            //SpiralLab.Sirius3.UI.Config.ZPLBinaryKitsFonts["K"] = ;
            //SpiralLab.Sirius3.UI.Config.ZPLBinaryKitsFonts["A"] = ;
            //SpiralLab.Sirius3.UI.Config.ZPLBinaryKitsFonts["1"] = ;
        }

    }
}
