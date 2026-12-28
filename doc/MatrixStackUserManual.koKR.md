# Coordinate Transformation & Matrix Stack User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](MatrixStackUserManual.md) | [한국어](MatrixStackUserManual.koKR.md) | [전체 안내서](README.koKR.md)


## 1. 개요 (Overview)

Sirius3는 복잡한 가공 경로를 직관적이고 효율적으로 제어하기 위해 '계층적 좌표 변환' 시스템을 사용합니다. 
사용자(UI/Recipe) 레벨에서의 유연한 도면 배치와 하드웨어(RTC/Scanner) 레벨에서의 물리적 보정을 분리하여 관리하는 것이 핵심입니다.

## 2. MatrixStack4 변환 합성과 복사

`IRtc.MatrixStack`을 사용하면 레시피 형상을 변경하지 않고 소프트웨어 변환을 적용할 수 있습니다. `MatrixStack4.ToResult`는 스택 맨 위부터 바닥까지 차례로 행렬을 곱합니다. 행벡터 표기에서는 마지막에 넣은 변환이 먼저 적용됩니다.

```csharp
using SpiralLab.Sirius3.Mathematics;

var stack = new MatrixStack4();
stack.Push(new Offset(10, 0).ToMatrix);
stack.Push(new Offset(0, 0) { AngleZ = 90 }.ToMatrix);
var copy = new MatrixStack4(stack);
var combined = copy.ToResult;
copy.Pop();
```

위 예제에서 점 (1, 0)을 Z축 주위로 90° 회전한 다음 X축으로 10 mm 이동하면 (10, 1)이 됩니다. Sirius3 1.18.0에서는 `new MatrixStack4(stack)`과 `Clone()` 모두 원래 변환 순서를 유지합니다. 복사본에서 `Pop`을 호출해도 원본은 바뀌지 않습니다. 이동만 남은 복사본에서는 (1, 0)이 (11, 0)이 됩니다.

성공한 `Push`마다 `Pop`을 한 번 호출합니다. 임시 변환은 `finally`에서 복원합니다. 기본 행렬만 남으면 `Pop`은 `false`를 반환합니다. 생성할 때 다른 기본 행렬을 지정했더라도 `Identity()`를 호출하면 스택이 비워지고 단위 행렬만 남습니다.

## 3. Offset 적용

`Offset.ToMatrix`는 `Scale`, `AngleZ` 회전(도), `Translate` 이동(mm) 순서로 적용합니다. 작업물 정렬을 이미 마커 오프셋에 반영했다면 개체나 스택에 같은 변환을 다시 적용할 경우 경로가 어긋납니다.

## 4. RTC 내부 행렬

`MatrixPrimaryInternal`과 `MatrixSecondaryInternal`은 지원되는 헤드별로 컨트롤러 측 변환을 설정합니다. 변경 전 컨트롤러 지원 여부와 장비 좌표계를 확인하십시오.

## 5. 변환을 적용할 위치 선택

그룹이나 반복 도형의 배치는 소프트웨어 스택에서 처리합니다. 헤드의 물리적 정렬은 장비 설정에서 관리합니다. 헤드별로 원점과 축 방향을 확인하고 이동 중 가공에서는 엔코더 방향도 확인합니다.

## 최종 위치를 계산하는 순서

Sirius3는 행벡터 표기를 사용합니다. 상위 개체 변환을 적용하기 전 한 개체의 행렬은
`M = A × S × Rz × Ry × Rx × T`입니다. A는 ModelAlign, S는 ModelScale,
Rz/Ry/Rx는 모델 회전, T는 ModelTranslate입니다.

가공 위치는 `v_mark = v_original × M_entity × M_ancestors × M_offset`으로 계산합니다.
예를 들어 원본 X=10에 배율 2와 이동 5를 적용하면 X=25이고, Marker의 X=100 Offset을
추가하면 X=125입니다. 상위 그룹·레이어의 행렬은 Marker Offset 전에 적용합니다.

RTC 내부 행렬과 보정 테이블은 이후 컨트롤러 출력 단계입니다. 카메라·작업물 보정을
개체 행렬과 Marker Offset에 중복으로 적용하지 않습니다. 반복 가공 순서는
[Offset](OffsetUserManual.koKR.md), 원본·모델·실제 좌표는 [문서](DocumentUserManual.koKR.md)를
참고합니다.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
