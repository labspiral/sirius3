# Coordinate Transformation & Matrix Stack User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](MatrixStackUserManual.md) | [한국어](MatrixStackUserManual.koKR.md) | [All guides](README.md)


## 1. Overview

Sirius3 uses a hierarchical coordinate-transformation system to manage complex marking paths efficiently and predictably.
It is essential to separate and manage the flexible drawing placement at user (UI/Recipe) level and the physical adjustment at hardware (RTC/Scanner) level.

## 2. Compose and copy a MatrixStack4

`IRtc.MatrixStack` applies software transforms without changing the recipe geometry. `MatrixStack4.ToResult` multiplies from the top of the stack down to its base. With row vectors, the most recently pushed transform acts first.

```csharp
using SpiralLab.Sirius3.Mathematics;

var stack = new MatrixStack4();
stack.Push(new Offset(10, 0).ToMatrix);
stack.Push(new Offset(0, 0) { AngleZ = 90 }.ToMatrix);
var copy = new MatrixStack4(stack);
var combined = copy.ToResult;
copy.Pop();
```

In this example, the point (1, 0) rotates 90° about Z and then moves 10 mm along X, giving (10, 1). In Sirius3 1.18.0 both `new MatrixStack4(stack)` and `Clone()` retain the original order. Popping the copy leaves the original unchanged. With only the translation left, the copy maps (1, 0) to (11, 0).

Pair every successful `Push` with `Pop`, using `finally` for temporary transforms. `Pop` returns `false` at the base. `Identity()` clears the stack and resets the base to the identity matrix, even if you supplied a different base at construction.

## 3. Apply an Offset

`Offset.ToMatrix` applies `Scale`, then `AngleZ` in degrees, then `Translate` in millimeters. If workpiece alignment is already supplied through marker offsets, applying the same transform to the entity or stack a second time displaces the path.

## 4. RTC internal matrices

`MatrixPrimaryInternal` and `MatrixSecondaryInternal` configure the controller-side transforms for the respective supported heads. Verify controller support and the machine's coordinate convention before changing them.

## 5. Choose where to apply a transform

Use the software stack for group placement and repeated layouts. Keep physical head alignment in the machine configuration. Verify axis directions and the origin independently for each head, including the encoder direction for marking on the fly.

## Read the final position in order

Sirius3 uses row-vector notation. For one entity before ancestor transforms,
`M = A × S × Rz × Ry × Rx × T`, where A is ModelAlign, S is ModelScale,
Rz/Ry/Rx are model rotations and T is ModelTranslate.

During marking, `v_mark = v_original × M_entity × M_ancestors × M_offset`.
Thus an original X=10 scaled by 2 and translated by 5 becomes X=25; an additional
X=100 Marker offset places it at X=125. Parent groups/layers contribute their
own matrices before the marker offset.

The RTC internal matrix and correction table belong to the later controller
output stage. Do not apply the same camera/workpiece correction both to the
entity matrix and to the Marker offset. [Offset](OffsetUserManual.md) explains
LayerFirst/OffsetFirst repetition; [Document](DocumentUserManual.md) explains
original, model and real coordinates.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
