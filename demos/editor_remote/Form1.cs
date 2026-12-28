using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using SpiralLab.Sirius3.Marker;
using SpiralLab.Sirius3.Remote;

namespace Demos
{
    /// <summary>
    /// Start the remote endpoint selected in config.ini and keep it attached to the editor.<br/>
    /// config.ini에서 선택한 원격 통신을 시작하고 편집기에 연결합니다.
    /// </summary>
    public partial class Form1 : Form
    {
        private Task startup = Task.CompletedTask;
        private bool initializationFailed;
        private bool closing;
        private bool cleanedUp;

        /// <summary>
        /// Create the form. Device setup runs when the editor loads.<br/>
        /// 폼을 만듭니다. 편집기를 열 때 장치를 준비합니다.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!EditorHelper.CreateDevices(out var rtc, out var laser,
                out var input, out var laserInput, out var output1, out var output2,
                out var laserOutput, out var meter, out var marker))
            {
                initializationFailed = true;
                ShowError("Device initialization failed.", "장치 초기화에 실패했습니다.");
                Close();
                return;
            }

            siriusEditorControl1.RegisterDevices(rtc, laser, meter, input, laserInput,
                output1, output2, laserOutput, marker);
            if (!marker.Ready(siriusEditorControl1.Document, siriusEditorControl1.View, rtc, laser, meter))
            {
                initializationFailed = true;
                ShowError("Marker preparation failed.", "마커 준비에 실패했습니다.");
                Close();
                return;
            }
            startup = StartRemoteAsync(marker);
        }

        private async Task StartRemoteAsync(IMarker marker)
        {
            try
            {
                // For MQTT the editor connects directly to the broker. Start() does not start marking.
                // MQTT에서는 편집기가 브로커에 직접 연결합니다. Start()는 통신만 시작합니다.
                if (!EditorHelper.CreateRemote(marker, out var remote))
                {
                    ShowError("Check the protocol, port and topic names in [REMOTE0].", "[REMOTE0]의 프로토콜, 포트와 토픽 이름을 확인하세요.");
                    return;
                }
                siriusEditorControl1.Remote = remote;
                if (!await remote.Start())
                {
                    ShowError("Check [REMOTE0] and the editor log.", "[REMOTE0] 설정과 편집기 로그를 확인하세요.");
                    return;
                }
                if (closing) return;

                if (remote is RemoteMqtt mqtt)
                {
                    // From a second client, subscribe first. Send a fresh Status ID with Retain off.
                    // 다른 클라이언트에서 먼저 구독하고, 보존을 끈 채 새 ID로 상태를 조회하세요.
                    Text += $" · MQTT 5 · {mqtt.BrokerIp}:{mqtt.BrokerPort} · {mqtt.CommandTopic}";
                    Trace.WriteLine($"Subscribe: {mqtt.ResultTopic}, {mqtt.StateTopic}, {mqtt.EventTopic}");
                    Trace.WriteLine($"Publish: {mqtt.CommandTopic} (Retain=false)");
                    Trace.WriteLine($"{{\"id\":\"{Guid.NewGuid():N}\",\"command\":\"Status\"}}");
                }
                if (remote is RemoteWebSocketServer)
                {
                    // The HTML client speaks the WebSocket text protocol.
                    // HTML 클라이언트는 WebSocket 텍스트 프로토콜을 사용합니다.
                    string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Remote_WebSocket_Demo.html");
                    Process.Start(new ProcessStartInfo(file) { UseShellExecute = true })?.Dispose();
                }
            }
            catch (Exception error)
            {
                Trace.TraceError(error.ToString());
                ShowError(error.Message, error.Message);
            }
        }

        private void ShowError(string english, string korean)
        {
            if (closing) return;
            string message = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ko"
                ? korean : english;
            MessageBox.Show(this, message + Environment.NewLine + EditorHelper.ConfigFileName,
                "Sirius3 Remote", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cleanedUp) return;
            e.Cancel = true;
            if (closing) return;
            if (!initializationFailed && MessageBox.Show(this, "Do you want to exit?", "Sirius3 Remote",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            closing = true;
            await Task.Yield();
            try
            {
                // Wait for the connection attempt. The editor stops Remote before releasing the marker.
                // 연결 시도가 끝나면 편집기가 원격 통신을 중지하고 마커를 해제합니다.
                await startup;
                await siriusEditorControl1.DisposeDevices();
            }
            catch (Exception error)
            {
                Trace.TraceError(error.ToString());
            }
            finally
            {
                var document = siriusEditorControl1.Document;
                siriusEditorControl1.Document = null;
                document?.Dispose();
                cleanedUp = true;
                Close();
            }
        }
    }
}
