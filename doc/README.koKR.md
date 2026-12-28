# Sirius3 개발자 문서

> Sirius3 Core/UI 1.18.0 API 기준

[English](README.md) · [한국어](README.koKR.md)

## 개발자 매뉴얼 다운로드

[English](Sirius3_developer_manual.docx) · [한국어](Sirius3_developer_manual.koKR.docx) · [简体中文](Sirius3_developer_manual.zhCN.docx) · [日本語](Sirius3_developer_manual.jaJP.docx) · [Deutsch](Sirius3_developer_manual.deDE.docx) · [Tiếng Việt](Sirius3_developer_manual.viVN.docx) · [Español](Sirius3_developer_manual.esES.docx)

## 처음 연동할 때

1. [WinForms](WinForms.koKR.md) 또는 [WPF](WPF.koKR.md)에서 호환되는 Core, UI, Dependencies 패키지를 설치합니다. 공개 데모는 net481, net8.0-windows, net9.0-windows를 지원합니다. 전체 대상을 복원하고 필요한 대상을 빌드합니다.
2. 장비 없이 연습할 때는 스캐너와 레이저가 모두 가상 장치인지 확인합니다. [문서](DocumentUserManual.koKR.md)에 [개체](EntityUserManual.koKR.md)를 만들고 [속성 창](PropertyGridUserManual.koKR.md)에서 변경한 결과를 [화면 시뮬레이션](SimulationUserManual.koKR.md)으로 확인합니다.
3. [마커](MarkerUserManual.koKR.md)의 준비 결과와 작업 대상을 확인합니다. [syncAXIS 작업 시뮬레이션](MarkerSyncaxisUserManual.koKR.md)은 컨트롤러 작업을 계획한 뒤 Viewer에서 검토하는 별도 절차입니다.

## 시작과 프로그램 연동

- [Sirius3 WinForms 통합 가이드](WinForms.koKR.md)

- [Sirius3 WPF 통합 가이드](WPF.koKR.md)

- [SiriusEditorControl User Manual](SiriusEditorUserManual.koKR.md)

- [SiriusMultiEditorControl User Manual](SiriusMultiEditorUserManual.koKR.md)

## 생성·선택·편집

- [EditorControl 사용 설명서](EditorUserManual.koKR.md)

- [IDocument & Recipe Management User Manual](DocumentUserManual.koKR.md)

- [EntityFactory & Entity User Manual](EntityUserManual.koKR.md)

- [TreeView Page Control User Manual](TreeviewUserManual.koKR.md)

- [PropertyGrid 사용 설명서](PropertyGridUserManual.koKR.md)

- [ViewerControl 사용 설명서](ViewerUserManual.koKR.md)

- [화면 표시와 카메라 사용 안내](ViewUserManual.koKR.md)

## 폰트·문자·형상

- [Font Editor 사용 설명서](FontEditorUserManual.koKR.md)

- [텍스트 개체 사용자 매뉴얼](TextUserManual.koKR.md)

- [TextConverters & ITextConvertible Developer Manual](TextConvert.koKR.md)

- [바코드 개체 사용자 매뉴얼](BarcodeUserManual.koKR.md)

- [IHatch 해치 기능 사용자 매뉴얼](HatchUserManual.koKR.md)

- [문서 클리핑 사용자 매뉴얼](ClippingUserManual.koKR.md)

- [Marker Offset 사용자 매뉴얼](OffsetUserManual.koKR.md)

- [Coordinate Transformation & Matrix Stack User Manual](MatrixStackUserManual.koKR.md)

## 가공과 설정

- [EntityPen 사용자 설명서](PenUserManual.koKR.md)

- [EntityLayerPen 사용자 설명서](LayerPenUserManual.koKR.md)

- [RTC Laser Marker Control User Manual](MarkerUserManual.koKR.md)

- [[사용자 메뉴얼] 가공 경로 시뮬레이션 (Simulation)](SimulationUserManual.koKR.md)

- [SpiralLab.Sirius3.Config 설정 가이드](Sirius3ConfigUserManual.koKR.md)

- [SpiralLab.Sirius3.UI.Config 설정 가이드](Sirius3UIConfigUserManual.koKR.md)

- [System Log Monitoring & Logger Events User Manual](LogUserManual.koKR.md)

## 컨트롤러와 장치

- [SCANLAB RTC4 Controller User Manual](Rtc4UserManual.koKR.md)

- [SCANLAB RTC5 Controller User Manual](Rtc5UserManual.koKR.md)

- [SCANLAB RTC6 Controller User Manual](Rtc6UserManual.koKR.md)

- [RTC6 syncAXIS(XL-SCAN) 설정 및 사용 가이드](Rtc6SyncaxisUserManual.koKR.md)

- [SyncAXIS Integrated Marker Control User Manual](MarkerSyncaxisUserManual.koKR.md)

- [ILaser와 사용자 Laser UI 매뉴얼](LaserUsermanual.koKR.md)

- [Laser Power Control & RTC Integration User Manual](LaserVirtualUserManual.koKR.md)

- [디지털 입력·출력과 컨트롤러 트리거 사용자 매뉴얼](DigitalIOUserManual.koKR.md)

- [RTC RS-232 Serial Communication User Manual](SerialCommUserManual.koKR.md)

- [RTC Stepper Motor Control User Manual](StepperMotorUserManual.koKR.md)

- [ULTRA SHORT PULSE LASER with PULSE PICKING AND SYNCHRONIZATION](UltraShotPulseLaserRtc6.koKR.md)

## 교정과 고급 가공

- [RTC Field Correction & 3D Calibration User Manual](CalibrationUserManual.koKR.md)

- [2D Scanner Field Correction User Manual](Correction2dUserManual.koKR.md)

- [Integrated 3D Calibration User Manual](Correction3dUserManual.koKR.md)

- [[사용자 메뉴얼] RTC 실시간 계측 및 데이터 분석 (Measurement & Plot)](MeasurementUserManual.koKR.md)

- [레이저 파워 매핑 및 보정 사용자 매뉴얼](PowermapUserManual.koKR.md)

- [SpiralLab.Sirius3 MoF (Marking on the Fly) 통합 사용자 매뉴얼](MarkingOnTheFlyUserManual.koKR.md)

- [SIRIUS3 Multi-Beam Laser Control System User Manual](MultibeamSystemManual.koKR.md)

- [IRtcMultiBeam Developer Manual](MultibeamDeveloperManual.koKR.md)

## 자동화와 통신

- [Sirius3 MCP Editor 데모: AI 클라이언트 연결 방법](MCP.koKR.md)

- [Sirius3 원격 제어 프로토콜 사용자 매뉴얼 (Remote Control Protocol Manual)](RemoteProtocolManual.koKR.md)

- [Sirius3 IScript 개발자 매뉴얼 (C# Scripting Integration)](ScriptUserManual.koKR.md)

---
2026 Copyright (c) SpiralLAB. All rights reserved.
