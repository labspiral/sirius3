# SyncAXIS Integrated Marker Control User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](MarkerSyncaxisUserManual.md) | [한국어](MarkerSyncaxisUserManual.koKR.md) | [전체 안내서](README.koKR.md)


## 1. 개요 (Overview)

본 매뉴얼은 SCANLAB SyncAXIS 하드웨어를 제어하여 스캐너(Scanner)와 모션 스테이지(Stage)를 초정밀 동기화하여 가공하는 Sirius3 MarkerSyncAxis 및 MarkerSyncAxisControl의 사용 방법을 설명합니다. SyncAXIS는 대면적 가공이나 연속 이송 가공 시 스캐너와 스테이지를 하나의 가상 축으로 묶어 제어하는 시스템입니다.

## 2. 동작 상태

Ready, Busy, Error와 함께 `Rtc6SyncAxis.OpStatus`를 확인합니다. Unknown이면 초기화와 연결을 점검하고 Stop과 Warning은 원인을 진단해야 합니다. Green 상태에서도 이동 한계, 보정과 인터록을 확인하십시오.

## 3. 대상과 순서

**All**과 **Selected**는 요청한 페이지에 적용됩니다. **LayerFirst**는 각 오프셋에서 레이어를 처리합니다. **OffsetFirst**는 각 레이어를 모든 오프셋에서 처리합니다. 스캐너와 스테이지의 동작 범위는 레이어의 모션 유형에 따라 달라집니다.

## 4. 실행과 중지

대화상자를 닫은 뒤 모드와 대상을 다시 확인하고 `Ready(document)` 성공 후 `Start(page)`를 기다립니다. 시작이 거부되면 완료 이벤트가 발생하지 않을 수 있습니다. 취소할 때는 `Stop()`을 기다린 뒤 컨트롤러와 각 축의 상태를 확인합니다. 원인을 해결하고 시스템이 대기 상태일 때만 리셋하고 `Reset()`의 결과를 확인하십시오.

## 5. 미리보기와 시뮬레이션

내장 `MarkerSyncAxis.Preview()`는 스캐너 단독 모션으로 선택 영역의 경계를 가이드 표시합니다. 스테이지 이동 범위나 충돌 여부는 확인할 수 없습니다. syncAXIS 시뮬레이션에서 전체 경로의 위치, 속도와 한계 초과 여부를 검토하십시오.

## 6. 셋업

x64 [editor_syncaxis](../demos/editor_syncaxis/Form1.cs)에서 장비에 맞는 `config_syncaxis.ini`와 XML을 사용합니다. USB 동글, 라이선스 및 설정 경로를 확인합니다. 하드웨어 연결을 시도하기 전에 시뮬레이션 모드로 초기화하십시오.

## 7. 장비 요구 사항

RTC6, syncAXIS 소프트웨어, 스캔헤드, 스테이지 컨트롤러, 모션 설정과 보정표가 서로 맞는지 확인합니다. 모드 전환 전 [syncAXIS 설정](Rtc6SyncaxisUserManual.koKR.md)을 참조하십시오.

## 8. 마커 선택

`MarkerFactory.CreateSyncAxis(index)`로 syncAXIS 마커를 생성합니다. `CreateAuto(rtc)`는 `IRtcSyncAxis`에서 이 구현을 선택합니다. [editor_marker](../demos/editor_marker/Form1.cs)는 syncAXIS에 `MyMarkerSyncAxis`를 사용합니다. 사용자 마커를 초기화하고 편집기의 스캐너와 레이저에 연결합니다. [마커 예제](MarkerUserManual.koKR.md)와 [오프셋](OffsetUserManual.koKR.md)을 참조하십시오.

## 9. 오류·소요 시간과 셋업 실행

WinForms `MarkerSyncAxisControl` 하단의 **Errors** 링크는 ScannerControl 셋업 화면과 같은 방식으로 할당된 syncAXIS 스캐너의 내부 오류 목록을 엽니다. `Rtc6SyncAxis.OpStatus`, Ready·Busy·Error와 함께 확인합니다. 동작 상태가 초록색이라고 보정 품질이나 장비 안전이 보증되지는 않습니다. 경로 계획 오류가 발생하면 목록을 읽고 설정·패턴의 원인을 수정한 뒤 유휴 마커를 리셋합니다. 작업 중에는 Stop을 사용합니다.

셋업 화면의 소요 시간은 마커 작업을 따릅니다. 단계별 Run은 현재 모드로 실행하며 성공한 시뮬레이션이 완료되고 출력이 준비된 뒤 Viewer를 자동으로 엽니다. 일반 마커 화면의 Measurement Plot 옵션과는 별도 동작입니다. 중지·실패한 셋업 실행에서는 Viewer를 열지 않습니다. [여섯 셋업 단계와 반복 절차](Rtc6SyncaxisUserManual.koKR.md#syncaxis-setup)를 참고합니다.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
