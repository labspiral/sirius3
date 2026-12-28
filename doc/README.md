# Sirius3 developer documentation

> Sirius3 Core/UI 1.18.0 API reference

[English](README.md) · [한국어](README.koKR.md)

## Download the developer manual

[English](Sirius3_developer_manual.docx) · [한국어](Sirius3_developer_manual.koKR.docx) · [简体中文](Sirius3_developer_manual.zhCN.docx) · [日本語](Sirius3_developer_manual.jaJP.docx) · [Deutsch](Sirius3_developer_manual.deDE.docx) · [Tiếng Việt](Sirius3_developer_manual.viVN.docx) · [Español](Sirius3_developer_manual.esES.docx)

## Set up your first editor

1. Follow the [WinForms](WinForms.md) or [WPF](WPF.md) guide to install compatible Core, UI and Dependencies packages. The public demos support net481, net8.0-windows and net9.0-windows. Restore all targets before building the one you need.
2. For practice without hardware, verify that both the scanner and laser are virtual. Add an [entity](EntityUserManual.md) to a [document](DocumentUserManual.md), edit it in [PropertyGrid](PropertyGridUserManual.md) and check its path in the [display-only simulation](SimulationUserManual.md).
3. Check [marker readiness](MarkerUserManual.md) and the selected job. [syncAXIS simulation](MarkerSyncaxisUserManual.md) involves a separate controller planning step and review in Viewer.

## Start and integrate

- [Sirius3 WinForms integration guide](WinForms.md)

- [Sirius3 WPF integration guide](WPF.md)

- [SiriusEditorControl User Manual](SiriusEditorUserManual.md)

- [SiriusMultiEditorControl User Manual](SiriusMultiEditorUserManual.md)

## Create and edit

- [EditorControl User Manual](EditorUserManual.md)

- [IDocument & Recipe Management User Manual](DocumentUserManual.md)

- [EntityFactory & Entity User Manual](EntityUserManual.md)

- [TreeView Page Control User Manual](TreeviewUserManual.md)

- [PropertyGrid User Manual](PropertyGridUserManual.md)

- [ViewerControl User Manual](ViewerUserManual.md)

- [View and camera guide](ViewUserManual.md)

## Fonts, text and geometry

- [Font Editor User Manual](FontEditorUserManual.md)

- [Text Entities User Manual](TextUserManual.md)

- [TextConverters & ITextConvertible Developer Manual](TextConvert.md)

- [Barcode Entities User Manual](BarcodeUserManual.md)

- [IHatch and Hatchable Entities User Manual](HatchUserManual.md)

- [Document Clipping User Manual](ClippingUserManual.md)

- [Marker Offset user manual](OffsetUserManual.md)

- [Coordinate Transformation & Matrix Stack User Manual](MatrixStackUserManual.md)

## Processing and configuration

- [EntityPen User Guide](PenUserManual.md)

- [EntityLayerPen User Guide](LayerPenUserManual.md)

- [RTC Laser Marker Control User Manual](MarkerUserManual.md)

- [Processing Route Simulation](SimulationUserManual.md)

- [SpiralLab.Sirius3.Config Settings Guide](Sirius3ConfigUserManual.md)

- [SpiralLab.Sirius3.UI.Config Settings Guide](Sirius3UIConfigUserManual.md)

- [System Log Monitoring & Logger Events User Manual](LogUserManual.md)

## Controllers and devices

- [SCANLAB RTC4 Controller User Manual](Rtc4UserManual.md)

- [SCANLAB RTC5 Controller User Manual](Rtc5UserManual.md)

- [SCANLAB RTC6 Controller User Manual](Rtc6UserManual.md)

- [RTC6 syncAXIS (XL-SCAN) Setup and Usage Guide](Rtc6SyncaxisUserManual.md)

- [SyncAXIS Integrated Marker Control User Manual](MarkerSyncaxisUserManual.md)

- [ILaser and Custom Laser UI User Manual](LaserUsermanual.md)

- [Laser Power Control & RTC Integration User Manual](LaserVirtualUserManual.md)

- [Digital Input, Output and Controller Trigger User Manual](DigitalIOUserManual.md)

- [RTC RS-232 Serial Communication User Manual](SerialCommUserManual.md)

- [RTC Stepper Motor Control User Manual](StepperMotorUserManual.md)

- [ULTRA SHORT PULSE LASER with PULSE PICKING AND SYNCHRONIZATION](UltraShotPulseLaserRtc6.md)

## Calibration and advanced processing

- [RTC Field Correction & 3D Calibration User Manual](CalibrationUserManual.md)

- [2D Scanner Field Correction User Manual](Correction2dUserManual.md)

- [Integrated 3D Calibration User Manual](Correction3dUserManual.md)

- [RTC real-time measurement and data analysis (Measurement & Plot)](MeasurementUserManual.md)

- [Laser Power Mapping & Compensation User Manual](PowermapUserManual.md)

- [SpiralLab.Sirius3 MoF (Marking on the Fly) Integrated User Guide](MarkingOnTheFlyUserManual.md)

- [SIRIUS3 Multi-Beam Laser Control System User Manual](MultibeamSystemManual.md)

- [IRtcMultiBeam Developer Manual](MultibeamDeveloperManual.md)

## Automation and communication

- [Sirius3 MCP Editor Demo: AI client setup](MCP.md)

- [Remote Control Protocol Manual](RemoteProtocolManual.md)

- [Sirius3 IScript Developer Manual (C# Scripting Integration)](ScriptUserManual.md)

---
2026 Copyright (c) SpiralLAB. All rights reserved.
