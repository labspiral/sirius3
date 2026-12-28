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
        private bool cleanupStarted;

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
                    finally { DetachHandlers(); }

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

            btnCreateBarcode.Enabled = false;
            SetConversionButtons(false);
            this.btnCreateBarcode.Click += BtnCreateBarcode_Click;
            this.btnEventHandler.Click += BtnEventHandler_Click;
            this.btnSimpleScript.Click += BtnSimpleScript_Click;
            this.btnExternalFile.Click += BtnExternalFile_Click;
            this.btnOffset.Click += BtnOffset_Click;
            this.btnLink.Click += BtnLink_Click;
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

            // Register devices to SiriusEditorControl
            // 장치들을 SiriusEditorControl에 등록
            siriusEditorControl1.RegisterDevices(rtc, laser, powerMeter, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, marker);

            if (!marker.Ready(siriusEditorControl1.Document, siriusEditorControl1.View, rtc, laser, powerMeter))
            {
                initializationFailed = true;
                System.Windows.Forms.MessageBox.Show(this, "Device or marker initialization failed. Check the configuration and log.",
                    "Sirius3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            demoDocument = siriusEditorControl1.Document;
            demoMarker = marker;
            demoDocument.OnNew += ResetConversion;
            demoDocument.OnBeforeOpen += ResetConversion;
            demoDocument.OnAfterOpen += Document_OnAfterOpen;
            btnCreateBarcode.Enabled = true;
        }

        private IDocument demoDocument;
        private IMarker demoMarker;
        private Offset[] originalOffsets;
        private Offset[] sampleOffsets;

        private bool CanEdit()
        {
            var doc = siriusEditorControl1.Document;
            var marker = siriusEditorControl1.Marker;
            return !cleanupStarted && !IsDisposed && !Disposing && marker != null && marker == demoMarker
                && doc == demoDocument && doc == marker.Document && doc?.ActivePage?.ActiveLayer != null
                && doc.IsReady && !doc.IsSimulationWorking && !marker.IsBusy && siriusEditorControl1.View?.IsAllowEdit == true;
        }

        private void ResetConversion(IDocument document) => SetConversionButtons(false);

        private void Document_OnAfterOpen(IDocument document, string fileName) => SetConversionButtons(true);

        private void SetConversionButtons(bool enabled)
        {
            if (cleanupStarted)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetConversionButtons(enabled)));
                return;
            }

            if (enabled)
                enabled = TryGetTargets(out _, out _);
            else if (demoMarker != null)
                ClearMarkerSettings();

            btnEventHandler.Enabled = btnSimpleScript.Enabled = btnExternalFile.Enabled =
                btnOffset.Enabled = btnLink.Enabled = enabled;
        }

        private void ClearMarkerSettings()
        {
            demoMarker.OnTextConvert -= Marker_OnTextConvert;
            if (sampleOffsets != null && ReferenceEquals(demoMarker.Offsets, sampleOffsets))
                demoMarker.Offsets = originalOffsets;
            sampleOffsets = originalOffsets = null;
        }

        private void DetachHandlers()
        {
            if (demoDocument != null)
            {
                demoDocument.OnNew -= ResetConversion;
                demoDocument.OnBeforeOpen -= ResetConversion;
                demoDocument.OnAfterOpen -= Document_OnAfterOpen;
            }
            if (demoMarker != null)
                demoMarker.OnTextConvert -= Marker_OnTextConvert;
        }

        private void BtnCreateBarcode_Click(object sender, EventArgs e)
        {
            // Create sample entities with barcode and text 
            CreateEntities();
        }

        /// <summary>
        /// Create sample entities with barcode and text 
        /// 엔티티 생성
        /// </summary>
        void CreateEntities()
        {
            // New document
            var document = siriusEditorControl1.Document;
            if (!CanEdit() || !document.ActNew() || !CanEdit())
                return;

            var entities = new IEntity[2];

            // Create datamatrix barcode entity
            {
                var entity = EntityFactory.CreateDataMatrix("0123456789", EntityBarcode2DBase.Barcode2DCells.Dots, 10, 10);
                entity.CellDot.DotFactor = 2;
                entity.IsReversed = true;
                entity.Name = "MyBarcode";
                entity.Translate(0, 10);
                entities[0] = entity;
            }

            // Create text entity
            {
                var entity = EntityFactory.CreateText("Arial",  FontStyle.Regular, "0123456789", 5);
                entity.Name = "MyText";
                //entity.Translate(0, 0);
                entities[1] = entity;
            }

            if (document.ActAdd(entities) && CanEdit() && document.ActRegen() && CanEdit())
            {
                SetConversionButtons(true);
                siriusEditorControl1.View?.DoRender();
            }
        }

        private bool TryGetTargets(out EntityDataMatrix barcode, out EntityText text, bool requireBarcodeFirst = false)
        {
            barcode = null;
            text = null;
            if (!CanEdit())
                return false;

            var layer = demoDocument.ActivePage.ActiveLayer;
            var targets = layer.Children.Where(e => e?.Name == "MyBarcode" || e?.Name == "MyText").ToArray();
            if (targets.Length != 2 || requireBarcodeFirst && targets[0].Name != "MyBarcode")
                return false;

            barcode = targets.FirstOrDefault(e => e.Name == "MyBarcode") as EntityDataMatrix;
            text = targets.FirstOrDefault(e => e.Name == "MyText") as EntityText;
            return ReferenceEquals(barcode?.Owner, layer) && ReferenceEquals(text?.Owner, layer);
        }

        private void BtnEventHandler_Click(object sender, EventArgs e)
        {
            if (!TryGetTargets(out var textConvertibleBarcode, out var textConvertibleText))
                return;
            ClearMarkerSettings();
            var marker = siriusEditorControl1.Marker;

            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = false;
            // set text converter as event handler
            textConvertibleBarcode.TextConverter = TextConverters.Event;

            // set text converter as event handler
            textConvertibleText.TextConverter = TextConverters.Event;

            // attach IMarker.OnTextConvert event
            marker.OnTextConvert += Marker_OnTextConvert;

            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = true;
            if (demoDocument.ActRegen())
                siriusEditorControl1.View?.DoRender();
            siriusEditorControl1.PropertyGridCtrl.Refresh();
        }

        private string Marker_OnTextConvert(IMarker marker, ITextConvertible textConvertible)
        {
            var entity = textConvertible as IEntity;
            switch (entity?.Name)
            {
                case "MyBarcode" when entity is EntityDataMatrix:
                case "MyText" when entity is EntityText:
                    return DateTime.Now.ToString("HH:mm:ss");
                default:
                    // Not modified
                    return textConvertible?.SourceText;
            }
        }

        private void BtnSimpleScript_Click(object sender, EventArgs e)
        {
            if (!TryGetTargets(out var textConvertibleBarcode, out var textConvertibleText))
                return;
            ClearMarkerSettings();

            // set text converter as simple script
            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = false;
            textConvertibleBarcode.TextConverter = TextConverters.SimpleScript;
            // Script code examples: https://github.com/labspiral/sirius3/blob/main/doc/ScriptUserManual.md

            var expr1 = @"NextSerialNo(1)";
            // or 
            /*
            var expr2 = @"string prf = LotCode.Substring(0, Math.Min(LotCode.Length, 3)); 
string dt = Date(""yyMMdd"");
string tm = Time(""HHmm"");
string sn = NextSerialNo(""D5"");
string sh = Shift(""A"", ""B"", ""C"");
return $""{prf}-{dt}-{tm}-{sn}-{sh}"";
            ";
            */
            textConvertibleBarcode.SourceText = expr1;

            // set text converter as simple script
            textConvertibleText.TextConverter = TextConverters.SimpleScript;
            // Script code examples: https://github.com/labspiral/sirius3/blob/main/doc/ScriptUserManual.md

            var expr2 = @"Time(""HH:mm:ss"")";
            
            textConvertibleText.SourceText = expr2;

            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = true;
            if (demoDocument.ActRegen())
                siriusEditorControl1.View?.DoRender();
            siriusEditorControl1.PropertyGridCtrl.Refresh();
        }

        private void BtnExternalFile_Click(object sender, EventArgs e)
        {
            if (!TryGetTargets(out var textConvertibleBarcode, out var textConvertibleText))
                return;
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test.txt");
            if (!File.Exists(filePath))
            {
                MessageBox.Show(this, $"Input file not found: {filePath}", "Text conversion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ClearMarkerSettings();

            // set text converter as external file
            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = false;
            textConvertibleBarcode.TextConverter = TextConverters.File;
            textConvertibleBarcode.ExternalFile = filePath;

            // set text converter as external file
            textConvertibleText.TextConverter = TextConverters.File;
            textConvertibleText.ExternalFile = filePath;

            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = true;
            if (demoDocument.ActRegen())
                siriusEditorControl1.View?.DoRender();
            siriusEditorControl1.PropertyGridCtrl.Refresh();
        }

        private void BtnOffset_Click(object sender, EventArgs e)
        {
            if (!TryGetTargets(out var textConvertibleBarcode, out var textConvertibleText))
                return;
            var separator = SpiralLab.Sirius3.UI.Config.RemoteSeparator;
            if (string.IsNullOrEmpty(separator))
                return;
            ClearMarkerSettings();
            var marker = siriusEditorControl1.Marker;
            originalOffsets = marker.Offsets;
            var offsets = new List<Offset>();
            offsets.Add(new Offset(-10, 0) { ExtensionData = string.Join(separator, "MyBarcode", "OFFSET 11", "MyText", "OFFSET 12") });
            offsets.Add(new Offset(10, 0) { ExtensionData = string.Join(separator, "MyBarcode", "OFFSET 21", "MyText", "OFFSET 22") });
            sampleOffsets = offsets.ToArray();
            marker.Offsets = sampleOffsets;
            if (!TryGetTargets(out var barcode, out var text) || !ReferenceEquals(barcode, textConvertibleBarcode)
                || !ReferenceEquals(text, textConvertibleText))
            {
                if (!marker.IsBusy)
                    ClearMarkerSettings();
                return;
            }

            // set text converter as offset
            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = false;
            textConvertibleBarcode.TextConverter = TextConverters.Offset;

            // set text converter as offset
            textConvertibleText.TextConverter = TextConverters.Offset;

            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = true;
            if (demoDocument.ActRegen())
                siriusEditorControl1.View?.DoRender();
            siriusEditorControl1.PropertyGridCtrl.Refresh();
        }


        private void BtnLink_Click(object sender, EventArgs e)
        {
            if (!TryGetTargets(out var textConvertibleBarcode, out var textConvertibleText, requireBarcodeFirst: true))
                return;
            ClearMarkerSettings();
            var marker = siriusEditorControl1.Marker;

            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = false;
            // set text converter as event handler
            textConvertibleBarcode.TextConverter = TextConverters.Event;

            // attach IMarker.OnTextConvert event
            marker.OnTextConvert += Marker_OnTextConvert;

            // set text converter as link
            textConvertibleText.TextConverter = TextConverters.Link;
            textConvertibleText.LinkEntity = "MyBarcode";

            textConvertibleBarcode.IsAllowConvert = textConvertibleText.IsAllowConvert = true;
            if (demoDocument.ActRegen())
                siriusEditorControl1.View?.DoRender();
            siriusEditorControl1.PropertyGridCtrl.Refresh();
        }

    }
}
