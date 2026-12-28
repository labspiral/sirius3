/*
 * 
 *                                                            ,--,      ,--,                              
 *             ,-.----.                                     ,---.'|   ,---.'|                              
 *   .--.--.   \    /  \     ,---,,-.----.      ,---,       |   | :   |   | :      ,---,           ,---,.  
 *  /  /    '. |   :    \ ,`--.' |\    /  \    '  .' \      :   : |   :   : |     '  .' \        ,'  .'  \ 
 * |  :  /`. / |   |  .\ :|   :  :;   :    \  /  ;    '.    |   ' :   |   ' :    /  ;    '.    ,---.' .' | 
 * ;  |  |--`  .   :  |: |:   |  '|   | .\ : :  :       \   ;   ; '   ;   ; '   :  :       \   |   |  |: | 
 * |  :  ;_    |   |   \ :|   :  |.   : |: | :  |   /\   \  '   | |__ '   | |__ :  |   /\   \  :   :  :  / 
 *  \  \    `. |   : .   /'   '  ;|   |  \ : |  :  ' ;.   : |   | :.'||   | :.'||  :  ' ;.   : :   |    ;  
 *   `----.   \;   | |`-' |   |  ||   : .  / |  |  ;/  \   \'   :    ;'   :    ;|  |  ;/  \   \|   :     \ 
 *   __ \  \  ||   | ;    '   :  ;;   | |  \ '  :  | \  \ ,'|   |  ./ |   |  ./ '  :  | \  \ ,'|   |   . | 
 *  /  /`--'  /:   ' |    |   |  '|   | ;\  \|  |  '  '--'  ;   : ;   ;   : ;   |  |  '  '--'  '   :  '; | 
 * '--'.     / :   : :    '   :  |:   ' | \.'|  :  :        |   ,/    |   ,/    |  :  :        |   |  | ;  
 *   `--'---'  |   | :    ;   |.' :   : :-'  |  | ,'        '---'     '---'     |  | ,'        |   :   /   
 *             `---'.|    '---'   |   |.'    `--''                              `--''          |   | ,'    
 *               `---`            `---'                                                        `----'   
 * 
 * 2026 Copyright to (c)SpiralLAB. All rights reserved.
 * Description : Configuration helper by ini file for Demo editor projects
 * Author : hong chan, choi / hcchoi@spirallab.co.kr (http://spirallab.co.kr)
 * 
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SpiralLab.Sirius3.IO;
using SpiralLab.Sirius3.Scanner.Rtc;
using SpiralLab.Sirius3.Marker;
using SpiralLab.Sirius3.PowerMeter;
using SpiralLab.Sirius3.Laser;
using SpiralLab.Sirius3.Scanner;
using SpiralLab.Sirius3.Scanner.Rtc.SyncAxis;
using SpiralLab.Sirius3.PowerMap;
using SpiralLab.Sirius3.Entity;
using SpiralLab.Sirius3.Entity.Hatch;
using SpiralLab.Sirius3.Scripting;
using SpiralLab.Sirius3.Remote;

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

// Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS8625 

namespace Demos
{
    /// <summary>
    /// Demo editor helper
    /// </summary>
    public static class EditorHelper
    {
        /// <summary>
        /// Your config ini file
        /// </summary>
        public static string ConfigFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");

        /// <summary>
        /// Create devices (like as <c>IScanner</c>, <c>ILaser</c>, <c>IMarker</c>, <c>IPowerMeter</c>, ...)
        /// </summary>
        /// <param name="rtc"><c>IScanner</c></param>
        /// <param name="laser"><c>ILaser</c></param>
        /// <param name="dInExt1">RTC D.Input EXTENSION1 port</param>
        /// <param name="dInLaserPort">RTC D.Input LASER port</param>
        /// <param name="dOutExt1">RTC D.Output EXTENSION1 port</param>
        /// <param name="dOutExt2">RTC D.Output EXTENSION2 port</param>
        /// <param name="dOutLaserPort">RTC D.Output LASER port</param>
        /// <param name="powerMeter"><c>IPowerMeter</c></param>
        /// <param name="marker"><c>IMarker</c></param>
        /// <param name="index">Index (assign value if using multiple devices) (0,1,2,...)</param>
        /// <returns>
        /// On success the caller owns the returned devices. On failure the helper disposes its devices and clears all outputs.
        /// <para>성공하면 호출자가 반환된 장치를 관리합니다. 실패하면 헬퍼가 만든 장치를 해제하고 모든 출력값을 null로 설정합니다.</para>
        /// </returns>
        public static bool CreateDevices(out IRtc rtc, out ILaser laser, out IDInput dInExt1, out IDInput dInLaserPort, out IDOutput dOutExt1, out IDOutput dOutExt2, out IDOutput dOutLaserPort, out IPowerMeter powerMeter, out IMarker marker, int index = 0)
        {
            rtc = null;
            dInExt1 = null;
            dInLaserPort = null;
            dOutExt1 = null;
            dOutExt2 = null;
            dOutLaserPort = null;
            laser = null;
            powerMeter = null;
            marker = null;

            bool initialized = false;
            try
            {
                #region Initialize RTC controller
                string rtcType = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "TYPE", "Rtc6").Trim().ToLowerInvariant();
                int rtcId = NativeMethods.ReadIni<int>(ConfigFileName, $"RTC{index}", "ID", index);

                // FOV size (mm)
                var fov = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "FOV", 100.0);
                if (fov <= 0 || double.IsNaN(fov) || double.IsInfinity(fov))
                {
                    Trace.TraceError($"Invalid FOV in [RTC{index}]. Expected a positive finite value.");
                    return false;
                }

                // RTC4 and RTC4 Ethernet use 16-bit coordinates and CTB correction tables.
                bool isRtc4 = rtcType == "rtc4" || rtcType == "rtc4e";
                var kfactor = isRtc4 ? Math.Pow(2, 16) / fov : Math.Ceiling(Math.Pow(2, 20) / fov);

                // Field size limit
                var fovLimitXy = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "FOV_LIMIT_XY", 0);
                var fovLimitZ = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "FOV_LIMIT_Z", 0);

                string correctionFile = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "CORRECTION",
                    isRtc4 ? "cor_1to1.ctb" : "cor_1to1.ct5");
                string correctionPath = Path.Combine(SpiralLab.Sirius3.Config.CorrectionPath, correctionFile);
                RtcSignalLevels signalLevelLaser12 = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "SIGNALLEVEL_LASER12", "High") == "High" ? RtcSignalLevels.ActiveHigh : RtcSignalLevels.ActiveLow;
                RtcSignalLevels signalLevelLaserOn = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "SIGNALLEVEL_LASERON", "High") == "High" ? RtcSignalLevels.ActiveHigh : RtcSignalLevels.ActiveLow;
                string sLaserMode = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "LASERMODE", "Yag1");
                LaserModes laserMode = (LaserModes)Enum.Parse(typeof(LaserModes), sLaserMode);

                string ipAddress, subnetMask;
                switch (rtcType)
                {
                    default:
                    case "virtual":
                        rtc = ScannerFactory.CreateVirtual(rtcId, kfactor, laserMode, signalLevelLaser12, signalLevelLaserOn, correctionPath);
                        break;
                    case "rtc4":
                        rtc = ScannerFactory.CreateRtc4(rtcId, kfactor, laserMode, correctionPath);
                        break;
                    case "rtc4e":
                        ipAddress = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "IP_ADDRESS", "192.168.0.100");
                        subnetMask = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "SUBNET_MASK", "255.255.255.0");
                        rtc = ScannerFactory.CreateRtc4Ethernet(rtcId, ipAddress, subnetMask, kfactor, laserMode, correctionPath);
                        break;
                    case "rtc5":
                        rtc = ScannerFactory.CreateRtc5(rtcId, kfactor, laserMode, signalLevelLaser12, signalLevelLaserOn, correctionPath);
                        break;
                    case "rtc6":
                        rtc = ScannerFactory.CreateRtc6(rtcId, kfactor, laserMode, signalLevelLaser12, signalLevelLaserOn, correctionPath);
                        break;
                    case "rtc6e":
                        ipAddress = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "IP_ADDRESS", "192.168.0.100");
                        subnetMask = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "SUBNET_MASK", "255.255.255.0");
                        rtc = ScannerFactory.CreateRtc6Ethernet(rtcId, ipAddress, subnetMask, kfactor, laserMode, signalLevelLaser12, signalLevelLaserOn, correctionPath);
                        break;
                    case "syncaxis":
                    case "rtc6syncaxis":
                        string configXmlFileName = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "CONFIG_XML", string.Empty);
                        string configXmlFilePath = Path.Combine(SpiralLab.Sirius3.Config.SyncAxisPath, configXmlFileName);
                        rtc = ScannerFactory.CreateRtc6SyncAxis(rtcId, configXmlFilePath);
                        break;
                }
                if (fovLimitXy > 0)
                    rtc.FieldSizeLimit = new DVec3(fovLimitXy, fovLimitXy, fovLimitZ);

                // Initialize RTC controller
                if (!rtc.Initialize())
                    return false;

                // Load 2nd correction file into TABLE2 if assigned
                string correction2File = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "CORRECTION2", string.Empty);
                string correction2Path = Path.Combine(SpiralLab.Sirius3.Config.CorrectionPath, correction2File);
                if (File.Exists(correction2Path))
                {
                    // Load another correction file on Table2
                    if (!rtc.CtlLoadCorrectionFile(CorrectionTables.Table2, correction2Path))
                        return false;
                    // Select Table1 on Primary(1st) head
                    // Select Table2 on Secondary(2nd) head
                    if (!rtc.CtlSelectCorrection(CorrectionTables.Table1, CorrectionTables.Table2))
                        return false;
                }

                double fpk = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "FPK", 0.0);
                double qSwitchDelay = NativeMethods.ReadIni(ConfigFileName, $"RTC{index}", "QSWITCH_DELAY", 0.0);

                // syncAXIS reads the first pulse killer setting from its XML configuration.
                if (!(rtc is IRtcSyncAxis) && !rtc.CtlFirstPulseKiller(fpk))
                    return false;

                if (rtc is IRtcExtension rtcExtension && !rtcExtension.CtlQSwitchDelay(qSwitchDelay))
                    return false;

                // Create GPIO at RTC
                // 16 bits input at extension 1 port
                dInExt1 = IOFactory.CreateInputExtension1(rtc);
                // 16 bits output at extension 1 port
                dOutExt1 = IOFactory.CreateOutputExtension1(rtc);
                if (!dInExt1.Initialize())
                    return false;
                if (!dOutExt1.Initialize())
                    return false;

                if (rtc is Rtc6SyncAxis)
                {
                    // syncAXIS is not supported

                }
                else
                {
                    // 8 bits output at extension 2 port
                    dOutExt2 = IOFactory.CreateOutputExtension2(rtc);
                    // 2 bits input at laser port
                    dInLaserPort = IOFactory.CreateInputLaserPort(rtc);
                    // 2 bits output at laser port
                    dOutLaserPort = IOFactory.CreateOutputLaserPort(rtc);

                    if (!dInLaserPort.Initialize())
                        return false;
                    if (!dOutExt2.Initialize())
                        return false;
                    if (!dOutLaserPort.Initialize())
                        return false;
                }

                // Set FOV area: WxH, it will be drawn as red square
                //siriusEditorControl1.EditorCtrl.View.FovArea = new DVec3(200, 200, 0);
                //SpiralLab.Sirius3.Winforms.Config.ViewFovSize = new SizeF(fov, fov);

                // To check out of range for jump and mark x,y locations
                //rtc.FieldSizeLimit = new SizeF(fov, fov);

                // 2nd Head
                var rtc2ndHead = rtc as IRtc2ndHead;
                if (null != rtc2ndHead)
                {
                    // Primary head base offset
                    var dx1 = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "PRIMARY_BASE_OFFSET_X");
                    var dy1 = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "PRIMARY_BASE_OFFSET_Y");
                    var angle1 = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "PRIMARY_BASE_OFFSET_ANGLE");
                    rtc2ndHead.PrimaryHeadBaseOffset = new SpiralLab.Sirius3.Mathematics.Offset(dx1, dy1, 0, angle1, "");

                    int enable2ndHead = NativeMethods.ReadIni<int>(ConfigFileName, $"RTC{index}", $"SECONDARY_HEAD_ENABLE");
                    if (0 != enable2ndHead)
                    {
                        var secondaryCorrectionFileName = NativeMethods.ReadIni<string>(ConfigFileName, $"RTC{index}", "SECONDARY_CORRECTION");
                        var secondaryCorrectionFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "correction", secondaryCorrectionFileName);
                        if (!rtc.CtlLoadCorrectionFile(CorrectionTables.Table2, secondaryCorrectionFullPath))
                            return false;
                        if (!rtc.CtlSelectCorrection(rtc.PrimaryHeadTable, CorrectionTables.Table2))
                            return false;

                        var distX = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "PRIMARY_TO_SECONDARY_DISTANCE_X");
                        var distY = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "PRIMARY_TO_SECONDARY_DISTANCE_Y");

                        // Distance from primary to secondary head
                        rtc2ndHead.DistanceToSecondaryHead = new DVec2(distX, distY);

                        // Secondary head base offset
                        var dx2 = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "SECONDARY_BASE_OFFSET_X");
                        var dy2 = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "SECONDARY_BASE_OFFSET_Y");
                        var angle2 = NativeMethods.ReadIni<double>(ConfigFileName, $"RTC{index}", "SECONDARY_BASE_OFFSET_ANGLE");
                        rtc2ndHead.SecondaryHeadBaseOffset = new SpiralLab.Sirius3.Mathematics.Offset(dx2, dy2, 0, angle2, "");
                    }
                }

                // MoF
                var rtcMoF = rtc as IRtcMoF;
                if (null != rtcMoF)
                {
                    rtcMoF.EncXCountsPerMm = NativeMethods.ReadIni<int>(ConfigFileName, $"RTC{index}", "MOF_X_ENC_COUNTS_PER_MM", 0);
                    rtcMoF.EncYCountsPerMm = NativeMethods.ReadIni<int>(ConfigFileName, $"RTC{index}", "MOF_Y_ENC_COUNTS_PER_MM", 0);
                    rtcMoF.EncCountsPerRevolution = NativeMethods.ReadIni<int>(ConfigFileName, $"RTC{index}", "MOF_ANGULAR_ENC_COUNTS_PER_REVOLUTION", 0);
                    var trackingError = NativeMethods.ReadIni<int>(ConfigFileName, $"RTC{index}", "MOF_TRACKING_ERROR", 250);
                    rtcMoF.CtlMoFTrackingError(trackingError, trackingError);
                }

                // Default frequency and pulse width: 50KHz, 2 usec
                if (!rtc.CtlFrequency(50 * 1000, 2))
                    return false;
                // Default jump and mark speed: 500 mm/s
                if (!rtc.CtlSpeed(500, 500))
                    return false;

                rtc.OnCorrectionTable += Rtc_OnCorrectionTable;
                #endregion

                #region Initialize Powermeter
                var enablePowerMeter = NativeMethods.ReadIni<int>(ConfigFileName, $"POWERMETER{index}", "ENABLE", 0);
                if (0 != enablePowerMeter)
                {
                    var powerMeterType = NativeMethods.ReadIni(ConfigFileName, $"POWERMETER{index}", "TYPE", "Virtual");
                    var powerMeterSerialNo = NativeMethods.ReadIni(ConfigFileName, $"POWERMETER{index}", "SERIAL_NO", string.Empty);
                    var powerMeterCOMPort = NativeMethods.ReadIni<int>(ConfigFileName, $"POWERMETER{index}", "SERIAL_PORT", 0);
                    switch (powerMeterType.Trim().ToLowerInvariant())
                    {
                        default:
                        case "virtual":
                            var laserVirtualMaxPower = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "MAXPOWER", 10);
                            powerMeter = PowerMeterFactory.CreateVirtual(index, laserVirtualMaxPower);
                            break;
                        case "ophirphotonics":
                            powerMeter = PowerMeterFactory.CreateOphirPhotonics(index, powerMeterSerialNo);
                            break;
                        case "coherentpowermax":
                            powerMeter = PowerMeterFactory.CreateCoherentPowerMax(index, powerMeterCOMPort);
                            break;
                        case "thorlabs":
                            if (powerMeterCOMPort > 0)
                            {
                                // by COM port communication
                                powerMeter = PowerMeterFactory.CreateThorlabs(index, powerMeterCOMPort);
                            }
                            else
                            {
                                // by USB communication
                                powerMeter = PowerMeterFactory.CreateThorlabs(index, powerMeterSerialNo);
                            }
                            break;
                        case "gentec-eo":
                            powerMeter = PowerMeterFactory.CreateGentecEO(index, powerMeterCOMPort);
                            break;
                    }
                    if (!powerMeter.Initialize())
                        return false;
                    // uncomment to auto start
                    //powerMeter.CtlStart();
                }
                #endregion

                #region Initialize Laser source
                var laserType = NativeMethods.ReadIni(ConfigFileName, $"LASER{index}", "TYPE", "Virtual");
                var laserMaxPower = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "MAXPOWER", 10);
                var laserCOMPort = NativeMethods.ReadIni<int>(ConfigFileName, $"LASER{index}", "COM_PORT", 1);
                var laserIPaddress = NativeMethods.ReadIni<string>(ConfigFileName, $"LASER{index}", "IP_ADDRESS", string.Empty);
                var virtuaLaserPowerControl = NativeMethods.ReadIni(ConfigFileName, $"LASER{index}", "POWERCONTROL", "Unknown");
                switch (laserType.Trim().ToLowerInvariant())
                {
                    default:
                    case "virtual":
                        switch (virtuaLaserPowerControl.Trim().ToLowerInvariant())
                        {
                            default:
                            case "unknown":
                                laser = LaserFactory.CreateVirtual(index, laserMaxPower, PowerControlMethods.Unknown);
                                break;
                            case "analog1":
                                {
                                    var voltageMin = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_VOLTAGE_MIN", 0);
                                    var voltageMax = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_VOLTAGE_MAX", 10);
                                    laser = LaserFactory.CreateVirtualAnalog(index, laserMaxPower, 1, voltageMin, voltageMax);
                                }
                                break;
                            case "analog2":
                                {
                                    var voltageMin = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_VOLTAGE_MIN", 0);
                                    var voltageMax = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_VOLTAGE_MAX", 10);
                                    laser = LaserFactory.CreateVirtualAnalog(index, laserMaxPower, 2, voltageMin, voltageMax);
                                }
                                break;
                            case "frequency":
                                var freqMin = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_FREQUENCY_MIN", 40000);
                                var freqMax = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_FREQUENCY_MAX", 50000);
                                laser = LaserFactory.CreateVirtualFrequency(index, laserMaxPower, freqMin, freqMax);
                                break;
                            case "dutycycle":
                                var dutyCycleMin = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_DUTYCYCLE_MIN", 0);
                                var dutyCycleMax = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_DUTYCYCLE_MAX", 99);
                                laser = LaserFactory.CreateVirtualDutyCycle(index, laserMaxPower, dutyCycleMin, dutyCycleMax);
                                break;
                            case "digitalbits16":
                                var dOut16Min = NativeMethods.ReadIni<ushort>(ConfigFileName, $"LASER{index}", "POWERCONTROL_DO16_MIN", 0);
                                var dOut16Max = NativeMethods.ReadIni<ushort>(ConfigFileName, $"LASER{index}", "POWERCONTROL_DO16_MAX", 65535);
                                laser = LaserFactory.CreateVirtualDO16Bits(index, laserMaxPower, dOut16Min, dOut16Max);
                                break;
                            case "digitalbits8":
                                var dOut8Min = NativeMethods.ReadIni<ushort>(ConfigFileName, $"LASER{index}", "POWERCONTROL_DO8_MIN", 0);
                                var dOut8Max = NativeMethods.ReadIni<ushort>(ConfigFileName, $"LASER{index}", "POWERCONTROL_DO8_MAX", 255);
                                laser = LaserFactory.CreateVirtualDO8Bits(index, laserMaxPower, dOut8Min, dOut8Max);
                                break;
                        }
                        break;
                    case "advancedoptowaveaopico":
                        laser = LaserFactory.CreateAdvancedOptoWaveAOPico(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "advancedoptowaveaopicoprecision":
                        laser = LaserFactory.CreateAdvancedOptoWaveAOPicoPrecision(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "advancedoptowavefotia":
                        laser = LaserFactory.CreateAdvancedOptoWaveFotia(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "coherentavialx":
                        laser = LaserFactory.CreateCoherentAviaLX(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "coherentdiamondcseries":
                        laser = LaserFactory.CreateCoherentDiamondCSeries(index, $"LASER{index}", laserMaxPower);
                        break;
                    case "ipgylptyped":
                        laser = LaserFactory.CreateIPGYLPTypeD(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "ipgylptypee":
                        laser = LaserFactory.CreateIPGYLPTypeE(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "ipgylpulpn":
                        laser = LaserFactory.CreateIPGYLPULPN(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "ipgylpn":
                        var rtcAnalogPort = NativeMethods.ReadIni<int>(ConfigFileName, $"LASER{index}", "ANALOG_PORT", 1);
                        laser = LaserFactory.CreateIPGYLPN(index, $"LASER{index}", laserCOMPort, laserMaxPower, rtcAnalogPort);
                        break;
                    case "jpttypee":
                        laser = LaserFactory.CreateJPTTypeE(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "photonicsindustrydx":
                        laser = LaserFactory.CreatePhotonicsIndustryDX(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "photonicsindustryrghaio":
                        laser = LaserFactory.CreatePhotonicsIndustryRGHAIO(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "spectraphysicshippo":
                        laser = LaserFactory.CreateSpectraPhysicsHippo(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "spectraphysicstalon":
                        laser = LaserFactory.CreateSpectraPhysicsTalon(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                    case "spig4":
                        laser = LaserFactory.CreateSPIG4(index, $"LASER{index}", laserCOMPort, laserMaxPower);
                        break;
                }

                var laserPowerControlDelay = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "POWERCONTROL_DELAY", 0);
                laser.PowerControlDelayTime = laserPowerControlDelay;

                // Initialize PowerMap
                var powerControl = laser as ILaserPowerControl;
                var enablePowerMap = NativeMethods.ReadIni<int>(ConfigFileName, $"LASER{index}", "POWERMAP_ENABLE", 0);
                if (0 != enablePowerMap)
                {
                    var powerMap = PowerMapFactory.CreateDefault(index, $"MAP{index}");

                    powerMap.OnOpened += PowerMap_OnMappingOpened;
                    powerMap.OnSaved += PowerMap_OnMappingSaved;
                    var powerMapFile = NativeMethods.ReadIni<string>(ConfigFileName, $"LASER{index}", "POWERMAP_FILE", string.Empty);
                    var powerMapFullPath = Path.Combine(SpiralLab.Sirius3.Config.PowerMapPath, powerMapFile);
                    if (File.Exists(powerMapFullPath))
                    {
                        if (!PowerMapSerializer.Open(powerMapFullPath, powerMap))
                            return false;
                    }
                    else
                    {
                        //reset as 1 to 1 if you want
                        //powerMap.Reset1to1("10000", laser.MaxPowerWatt);
                        //powerMap.Reset1to1("50000", laser.MaxPowerWatt);
                    }
                    if (null != powerControl)
                    {
                        powerControl.PowerMap = powerMap;
                        // Enable lookup powermap table
                        powerMap.IsLookUpEnable = true;
                    }
                }
                // Assign RTC into laser source
                laser.Scanner = rtc;
                // Initialize laser source
                if (!laser.Initialize())
                    return false;

                // Set Default Power
                var laserDefaultPower = NativeMethods.ReadIni<double>(ConfigFileName, $"LASER{index}", "DEFAULT_POWER", laserMaxPower * 0.05);
                if (powerControl != null && !powerControl.CtlPower(laserDefaultPower))
                    return false;
                #endregion

                #region Marker
                if (rtc is RtcVirtual)
                    marker = MarkerFactory.CreateVirtual(index);
                else if (rtc is IRtcSyncAxis)
                    marker = MarkerFactory.CreateSyncAxis(index);
                else
                    marker = MarkerFactory.CreateRtc(index);
                initialized = marker.Initialize();
                return initialized;
                #endregion
            }
            catch (Exception error)
            {
                Trace.TraceError($"Device initialization failed for index {index}. {error}");
                return false;
            }
            finally
            {
                if (!initialized)
                {
                    DisposeUnregisteredDevices(marker, dInExt1, dInLaserPort, dOutExt1, dOutExt2, dOutLaserPort, powerMeter, laser, rtc);
                    marker = null;
                    dInExt1 = dInLaserPort = null;
                    dOutExt1 = dOutExt2 = dOutLaserPort = null;
                    powerMeter = null;
                    laser = null;
                    rtc = null;
                }
            }
        }

        // Until registration the caller owns these devices. Release the scanner last.
        internal static void DisposeUnregisteredDevices(params IDisposable[] devices)
        {
            foreach (var device in devices)
            {
                try
                {
                    device?.Dispose();
                }
                catch (Exception error)
                {
                    Trace.TraceError($"Could not release {device.GetType().Name} during initialization. {error}");
                }
            }
        }

        /// <summary>
        /// Creates the configured endpoint. Assign it to the editor before awaiting Start().
        /// <para>설정에 따라 원격 통신 객체를 만듭니다. 편집기에 등록한 뒤 Start()를 호출하고 완료를 기다립니다.</para>
        /// </summary>
        /// <param name="marker">Editor marker.<br/>편집기의 마커입니다.</param>
        /// <param name="remote">Disconnected endpoint, or null on failure.<br/>연결 전 상태의 객체입니다. 실패하면 null입니다.</param>
        /// <param name="index">Zero-based REMOTE section index.<br/>0부터 시작하는 REMOTE 설정 번호입니다.</param>
        /// <returns>True if the endpoint was created.<br/>객체를 생성하면 true입니다.</returns>
        public static bool CreateRemote(IMarker marker, out IRemote remote, int index = 0)
        {
            remote = null;
            string section = $"REMOTE{index}";
            string protocol = NativeMethods.ReadIni(ConfigFileName, section, "PROTOCOL", "tcpip");

            try
            {
                switch (protocol.Trim().ToLowerInvariant())
                {
                    case "virtual":
                        remote = RemoteFactory.CreateVirtual(index, "Virtual", marker);
                        break;

                    case "tcp":
                    case "tcpip":
                        int tcpPort = NativeMethods.ReadIni(ConfigFileName, section, "TCP_PORT", 5001);
                        remote = RemoteFactory.CreateTcpServer(index, "TCP/IP", marker, tcpPort);
                        break;

                    case "rs232":
                    case "rs232c":
                    case "serial":
                        int serialPort = NativeMethods.ReadIni(ConfigFileName, section, "SERIAL_PORT", 1);
                        int serialBaudRate = NativeMethods.ReadIni(ConfigFileName, section, "SERIAL_BAUDRATE", 57600);
                        remote = RemoteFactory.CreateSerial(index, "Serial", marker, serialPort, serialBaudRate);
                        break;

                    case "web":
                    case "websocket":
                        string prefix = NativeMethods.ReadIni(ConfigFileName, section, "WEB_PREFIX", "http://localhost:8080/");
                        remote = RemoteFactory.CreateWebSocket(index, "Web", marker, new[] { prefix });
                        break;

                    case "mqtt":
                    case "iot":
                        string brokerAddress = NativeMethods.ReadIni(ConfigFileName, section, "BROKER_ADDRESS", "127.0.0.1");
                        string portText = NativeMethods.ReadIni(ConfigFileName, section, "BROKER_PORT", "1883");
                        if (!int.TryParse(portText, out int brokerPort) || brokerPort < 1 || brokerPort > 65535)
                        {
                            System.Diagnostics.Trace.TraceError($"[{section}] BROKER_PORT={portText} (1–65535)");
                            return false;
                        }

                        string commandTopic = NativeMethods.ReadIni(ConfigFileName, section, "TOPIC_COMMAND", "");
                        string resultTopic = NativeMethods.ReadIni(ConfigFileName, section, "TOPIC_RESULT", "");
                        string stateTopic = NativeMethods.ReadIni(ConfigFileName, section, "TOPIC_STATE", "");
                        string eventTopic = NativeMethods.ReadIni(ConfigFileName, section, "TOPIC_EVENT", "");

                        // Use the prefix unless custom topics are specified. The factory validates all four together.
                        // 개별 토픽을 지정하지 않으면 접두사를 사용합니다. 직접 지정한 네 토픽은 팩터리에서 함께 검증합니다.
                        if (commandTopic == "" && resultTopic == "" && stateTopic == "" && eventTopic == "")
                        {
                            string topicPrefix = NativeMethods.ReadIni(ConfigFileName, section, "TOPIC_PREFIX", $"equipment/laser{index + 1:00}");
                            remote = RemoteFactory.CreateMqtt(index, "MQTT", marker, brokerAddress, brokerPort, topicPrefix);
                        }
                        else
                        {
                            remote = RemoteFactory.CreateMqtt(index, "MQTT", marker, brokerAddress, brokerPort,
                                commandTopic, resultTopic, stateTopic, eventTopic);
                        }
                        break;
                    default:
                        System.Diagnostics.Trace.TraceError($"[{section}] PROTOCOL={protocol}");
                        return false;
                }

                return remote != null;
            }
            catch (ArgumentException error)
            {
                System.Diagnostics.Trace.TraceError($"[{section}] {error.Message}");
                return false;
            }
        }

        private static void Rtc_OnCorrectionTable(IRtc rtc, CorrectionTables correctionTable, string fileName)
        {
            //if (correctionTable == CorrectionTables.Table1)
            //{
            //    var index = rtc.Index;
            //    var relativeFileName = Path.GetFileName(fileName);
            //    NativeMethods.WriteIni<string>(ConfigFileName, $"RTC{index}", "CORRECTION", relativeFileName);
            //}
        }

        internal static void PowerMap_OnMappingOpened(IPowerMap powerMap, string fileName)
        {
            //var index = powerMap.Index;
            //var name = Path.GetFileName(fileName);
            //NativeMethods.WriteIni<string>(ConfigFileName, $"LASER{index}", "POWERMAP_FILE", name);
            // ...
        }

        internal static void PowerMap_OnMappingSaved(IPowerMap powerMap, string fileName)
        {
            var index = powerMap.Index;
            // File path should be in "powermap\"
            var fileNameOnly = Path.GetFileName(fileName);
            NativeMethods.WriteIni<string>(ConfigFileName, $"LASER{index}", "POWERMAP_FILE", fileNameOnly);
        }
    }
}
