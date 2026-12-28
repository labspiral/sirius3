# 演示程序列表

## beginner

Sirius3 库初始化
各类设备（扫描仪、激光设备等）的初始化及与用户界面的连接

## console_document

在控制台环境中初始化各种设备（扫描仪、激光设备等）以及使用文档（Document）的标记（Marker）示例

## console_syncaxis_setup

这是一个使用 syncAXIS 对基于 RTC6 的 XL-SCAN 系统进行底层设置和诊断的控制台示例。
它会加载 `syncAXISConfig.xml`，切换仿真/硬件模式及 Follow/Unfollow 运动模式，控制扫描头和平台移动，并执行方形、圆形、扫描仪校正、激光延迟和系统延迟测试任务。

## editor_automatic_laser_control

这是一个利用自动激光控制（ALC）功能自动调节激光输出的演示程序。
- 基于定义向量（Defined Vector）的ALC功能，可在图层（Layer）笔中进行设置；通过加工开始和结束时的起始斜坡、结束斜坡比例值，可设置输出值呈线性变化。
- 基于速度（或加速度）依赖（Speed(or Velocity) Dependent）的ALC功能，可在图层（Layer）笔中进行设置；可选择最小值、最大值、输出信号及模式。
- 基于 SDC（点距控制）的 ALC 功能，可在图层（Layer）笔中进行启用设置，并通过实体（Entity）笔设置点距值    
- 此外，还包含通过测量功能对输出数据进行采样并以可视化方式显示结果的功能。

## editor_barcode

可生成多种形式的2D条码对象，并确定其单元格（Cell）组合。
此外，还可生成与条码具有相同数据的文本对象。
条码和文本对象的处理通过“实体（Entity）”笔进行设置。

## editor_barcode_textconvert

这是一个演示程序，展示了如何生成2D条码对象并修改其数据。
- 基于事件：用户可通过标记（Marker）的事件处理程序在处理前修改文本，并在处理时动态更新后应用至处理过程。
- 脚本：用户编写并指定C#脚本代码，处理时标记会利用脚本在处理前动态修改该条码的文本，并将其应用至处理过程。
- 外部文件：用户指定外部文件，在每次加工前读取文本文件的第一行，动态修改数据后应用于加工。此外，已使用的文本文件的第一行将被自动删除。
- 偏移量：用户指定包含多个位置（偏移量）信息的文本内容，加工时，标记器会在每个偏移量位置动态修改条形码的加工前文本内容，并将其应用于加工。

## editor_clip

演示 `IClippable` 和文档撤销/重做。加载几何示例后，打开 Clipping dialog 预览世界坐标 XY 区域，并设置路径或闭合区域裁剪、包含填充路径、填充规则与方向及源对象移除选项后应用。

## editor_dio

这是一个利用RTC卡扩展端口数字输入/输出（Digital Input/Output）功能的演示程序。
用户可以为DIO的引脚编号指定名称，并通过输出显示系统状态（就绪、加工中、错误），
并实现了接收来自外部的加工开始信号（Start）以启动加工等功能。

## editor_document

加工数据（即配方）由名为 Document 的对象进行管理，并会生成各种实体（Entity）并将其存储在此 Document 中。
此时，编辑器（Editor）将渲染指定的文档。本文将展示在外部创建多个文档并进行替换的方法，以及通过查看器（Viewer）将单个文档输出（渲染）到各种编辑器和查看器的示例。

## editor_entity

这是一个利用Sirius3生成的各种加工数据和矢量数据，并将其添加到文档（Document）和页面（Page）中的示例。
该示例展示了如何通过“块（Block）”和“插入块（Insert）”功能复用对象（Entity），同时也展示了如何通过“组（Group）”将多个对象（Entity）进行分组管理。	

## editor_entity_custom

此示例展示如何向 Sirius3 添加应用程序专用的自定义实体类型。
它实现了菱形、基准标记和钻孔实体，并演示属性编辑、几何重建、渲染、克隆、填充、加工以及添加到文档的完整过程。

## editor_fieldcorrection_2d

这是一个利用扫描仪二维场校正功能的演示程序。
在加工区域内以一定间隔标记图案，随后利用测量设备（例如：机器视觉）进行测量，将误差值传输至系统，从而基于当前的校正文件生成新的校正文件。
从而补偿二维空间中的非线性畸变。此外，还演示了如何将新生成校正文件加载（Load）到表格中并进行选择。

## editor_fieldcorrection_3d

这是一个演示扫描仪三维场校准功能的程序。
该程序利用 RtcCalibrationLibrary 调用扫描仪的三维场校准功能，展示了基于流程的校准方法。
- 根据 Z 轴移动校正光束倾斜（Tilt）误差
- 在 Z = 0 处寻找最佳焦点的校正
- 在 Z 空间中寻找不同位置的最佳焦点，并求解方程 Zout = A + Bl + Cl² 的系数（A, B, C）的校正
- 补偿 Z 轴上下空间中 Stretch 尺寸误差的校正

## editor_fieldcorrection_3d_pointscloud

这是一个利用扫描仪三维场校正功能的演示程序。
通过输入3D点云（构成3D网格表面的点集合），生成包含Z高度值的3D校正文件。
随后，若利用2D加工数据开始加工，激光焦点将自动移动至对应X、Y位置的3D网格表面，从而实现精准加工。
在应用程序层面，只需提供X、Y数据，即可将其投影到3D表面上，从而实现3D表面上的激光加工。

## editor_hardjump

扫描仪的所有跳跃、标记（Jump、Mark）命令均以指定速度（mm/s）进行微向量处理，并以10微秒为周期执行。
本演示程序将跳跃区段设置为在单个周期（10微秒）内执行硬跳跃（Hard Jump），而非进行微向量处理。
虽然可以极大地缩短跳转所需的时间，但这可能会给扫描仪带来相当大的负担，因此应根据扫描仪的规格和加工数据的特性加以适当利用。

## editor_hatch

这是一个用于针对各种闭合曲线形状的对象生成填充（Hatching）图案的演示程序。
填充图案可以生成线（Line）和多边形（Polygon）形式，并可设置填充的间距、角度和起始位置等。
使用路径优化（Sort）功能，可优化填充路径，从而缩短加工时间；
还可以为每个填充区域设置不同的实体笔（Entity Pen），以调整加工条件。

## editor_hatch_clip

演示将带孔区域与 FOV 矩形求交，并对生成的闭合轮廓进行填充。

## editor_interrupt

RTC卡顾名思义是实时控制器（Real Time Controller）卡，它会预先将加工数据提供给列表缓冲区，
并进行实时处理，因此具有在加工过程中难以插入各种用户功能的特性。
本演示介绍了在列表缓冲区加工过程中发生中断（Interrupt），由用户应用程序处理后继续加工的中断功能。
该机制并非中断列表的执行，而是即使在处理过程中发生中断，列表缓冲区仍会保持执行待机状态。

## editor_laser_ui

在Sirius3中，只要继承并实现ILaser接口，即可扩展实现并使用任何激光设备。
此外，用户还可以直接设计并实现适合所实现激光设备的UI，并将其插入其中。
本示例演示了如何通过OnCreateLaserUI事件生成并插入用户设计的专用UI。

## editor_marker

这是Sirius3库中提供的MarkerRtc、MarkerRtcFast和MarkerSyncAxis的开源代码。
通过修改此开源代码并将其直接连接到Sirius3，用户可以按照自己的需求自定义处理方式。

## editor_measurement_skywriting_wobbel

这是一个通过图层笔（Layer Pen）选择多种天空书写（Skywriting）模式（1、2、3、4）并将其应用于加工的演示。
此外，这也是一个通过实体笔（Entity Pen）利用各种抖动（Wobbel）形状的演示程序。
此外，还包含通过测量功能对输出数据进行采样并以可视化方式显示结果的功能。

## editor_mof_interrupt

MoF（Marking on the fly）功能是将外部移动物体产生的编码器信号输入到RTC卡中，使扫描仪实时追踪并进行加工的功能。
本演示是利用editor_interrupt的中断功能与MoF功能相结合的复合型演示。

开始MoF加工时，在加工该物体之前会触发中断，此时将工作台（或传送带等）移动至中心位置。
随后，系统将等待编码器到达该位置，此时启动MoF（扫描仪开始追踪），并在加工完成后终止MoF。

## editor_mof_offsets

MoF（飞行标记）功能是将外部移动物体产生的编码器信号输入到RTC卡中，使扫描仪能够实时跟踪并进行加工。
为了在非常大的大面积区域上对单一加工形状进行MoF加工，会使用虚拟图像场（Virtual image field）。
- 该方式需等待编码器值达到1000个偏移（Offset）位置，一旦满足条件即刻进行加工。
- 此处假设偏移量的X坐标位于-200至0的空间范围内，且工作台（或传送带）向右侧移动， 
- 即扫描仪的X值增加的方向移动。 
- 通过“实体笔”（Entity Pen），不仅展示了速度、功率等加工条件，还演示了如何使用RTC6与excelliSCAN组合的SCANAhead选项功能。

## editor_mof_trigger

MoF（Marking on the fly）功能是将外部移动物体产生的编码器信号输入到RTC卡中，使扫描仪实时追踪并进行加工的功能。
此处是一个示例，通过RTC的扩展D.IN输入端口等待外部触发信号，一旦接收到触发信号，立即开始MoF加工。
此外，在每次条码加工开始前，用户可生成所需的条码数据并预先插入RTC缓冲区，从而实现动态数据加工。
本文还演示了如何利用自由变量（Free Variable），在触发信号输入后，每当实际条码对象加工完成时累积其次数。

## editor_mof_xy

MoF（飞行标记）功能是指将外部移动物体产生的编码器信号输入到RTC卡中，使扫描仪能够实时跟踪并进行加工的功能。
本演示展示了如何创建编码器等待条件，并针对每个单独的物体分别进行设置。

## editor_mof_xy_raster

MoF（Marking on the fly）功能是将外部移动物体产生的编码器信号输入到RTC卡中，使扫描仪能够实时跟踪并进行加工的功能。
- 在此，对于图像、1D、2D条码、ImageText等可进行光栅（Raster）加工的情况，系统会在每行（Line）加工开始前检测编码器的位置。
- 当退出等待状态时，该功能可确保在扫描仪（或镜头）的中心位置进行光栅加工。 
- 该功能特别适用于将圆柱形工件平放并旋转，在圆柱侧面进行MoF + 光栅加工，例如刻印徽标等。

## editor_multibeam

这是一个利用多光束（Multibeam）功能——即将一个激光源通过2个扫描头+2个AOM的组合进行分割加工——的演示程序。
- 当一侧扫描头在加工过程中开始跳跃（Jump）时，激光输出将关闭， 
- 此时另一侧扫描头将解除待机状态并接管加工任务，当遇到跳跃（Jump）区间时再将控制权交还，以此循环往复。 
- 该控制方式旨在最大限度地提高激光光源的利用率，从而提升生产效率。

## editor_multibeam2

这是一个用于操作共享同一激光源的一对 RTC MultiBeam 实例的界面示例。
它可以检查两个扫描头之间的信号连接，选择 Head 1、Head 2 或 Both 模式及准备侧，并控制单个或两个扫描头的 Ready、Start、Stop 和 Reset。

## editor_multiple

这是一个演示程序，通过分别创建2个系统（扫描仪、激光装置等）+ 2个编辑器及数据（文档），利用多头系统对不同的数据进行加工。

## editor_multiple2

这是一个演示程序，通过创建2个系统（扫描仪、激光装置等）+ 1个编辑器及数据（文档），利用多头系统对相同的数据进行加工。

## editor_offset

这是一个将加工数据在多个位置（偏移）上进行重复加工的演示程序。
偏移量可分别设置不同的 dx、dy、dz 移动距离、z 轴旋转角度以及缩放比例（scale）等参数。

## editor_pen

这是一个演示如何通过图层笔（Layer Pen）和实体笔（Entity Pen）更改加工条件的演示程序。
此外，它还展示了如何覆盖图层笔和实体笔所应用的功能（通过标记事件）。

## editor_pen_multiple

本节演示了如何通过覆盖设置来设定图层笔（Layer Pen）和实体笔（Entity Pen）的初始值。
此外，还演示了如何为不同对象设置不同的实体笔（Entity Pen），从而改变加工条件。

## editor_points_sync_pulses_count

在进行点（点阵或像素）加工时，通常采用激光在指定时间内保持激活（LASER ON）的加工方式。
- 将激光源输出的SYNC OUT信号输入RTC卡作为同步信号，
- 通过SYNC OUT信号的输入脉冲，将激光针对该点（或圆点）的激活（LASER ON）时间与输出脉冲进行同步。
- 这是一个演示程序，展示了其他可用同步信号的使用方法。
 
## editor_powermap

本演示程序展示了如何创建补偿映射（或称补偿表）以弥补激光源输出与用户期望的实际输出之间的差异，并演示了其使用方法。
此外，my_powermap.cs 是关于实际映射、验证和补偿流程的开源代码，用户可通过修改该代码，按自身需求灵活运用补偿映射。

## editor_remote

SpiralLab.Sirius3.UI 1.18.0+ · MQTT 5 · Remote

MQTT 5 示例在 `config.ini` 中选择 `PROTOCOL=MQTT`，WebSocket 示例使用 `PROTOCOL=WEB`。每个编辑器选择以下一种设置。四个明确指定的主题名优先于前缀。

需要 Sirius3 的 Remote 选项。在编辑器中设置 `TOPIC_PREFIX=equipment/laser01`，让 HMI 和编辑器连接到同一台代理服务器。每个编辑器使用不同的前缀。

```ini
[REMOTE0]
PROTOCOL=MQTT
BROKER_ADDRESS=127.0.0.1
BROKER_PORT=1883
TOPIC_PREFIX=equipment/laser01
```

```ini
TOPIC_COMMAND=equipment/laser01/command
TOPIC_RESULT=equipment/laser01/result
TOPIC_STATE=equipment/laser01/state
TOPIC_EVENT=equipment/laser01/event
```

```csharp
var remote = RemoteFactory.CreateMqtt(0, "Laser01", marker,
    "127.0.0.1", 1883, "equipment/laser01");
editor.Remote = remote;
if (!await remote.Start()) return;
```

```csharp
var remote = RemoteFactory.CreateMqtt(0, "Laser01", marker,
    "127.0.0.1", 1883,
    commandTopic: "equipment/laser01/command",
    resultTopic:  "equipment/laser01/result",
    stateTopic:   "equipment/laser01/state",
    eventTopic:   "equipment/laser01/event");
editor.Remote = remote;
if (!await remote.Start()) return;
```

`equipment/laser01/result` · `equipment/laser01/state` · `equipment/laser01/event`

先订阅以下主题。State 表示最近的模式和状态，Result 按请求 ID 返回结果，Event 报告打标的开始和结束。 关闭保留选项，向以下主题发布查询。确认 online 为 true。每次请求请使用新 ID。

```text
equipment/laser01/command   {"id":"q1","command":"Status"}
equipment/laser01/result    {"id":"q1","command":"Status","outcome":"Snapshot","reason":""}
```

确认设备条件后才能允许命令。启动需要 Remote 和 Ready。指定第 1 至 4 页中的一页，每次发送一条命令。

```text
command → {"id":"run-1","command":"Start","page":1}
result  ← {"id":"run-1","command":"Start","outcome":"Accepted","reason":""}
event   ← {"id":"run-1","name":"Started"}
event   ← {"id":"run-1","name":"Ended","success":true,"elapsedSeconds":1.23}
```

`Open` 仅打开已编号的配方。`Start` 的页码为 1 到 4。`Stop` 使用新 ID。`Ended` 保留 `Start` 的 ID。加工期间拒绝 `Reset` 和 `Open`。

> 仅允许可信客户端连接。发送命令时关闭保留功能。急停和联锁必须独立于软件 Stop 命令。

[RealLink2](https://github.com/labspiral/reallink2)

## editor_remote_mcp

此演示将一个内置 MCP 服务器连接到一个 WinForms `SiriusEditorControl`。它支持通过环境变量配置的已认证 HTTP 传输、文档与实体编辑以及允许的设备控制。每个编辑器应使用独立服务器和 HTTP 端口。MCP 设备命令可能操作已连接的硬件，使用前请检查演示 README 和访问模式。

## editor_scanahead

这是一个利用 RTC6 支持的 SCANAhead 功能的演示程序。
启用“自动延迟”（Auto delays）功能后，扫描器跳转、多边形、标记延迟时间以及激光开关延迟时间将自动计算并应用。
此外，实体笔（Entity Pen）的属性列表会根据“自动延迟”功能自动显示或隐藏。

## editor_scanahead_sdc

这是一个利用 RTC6 支持的 SCANAhead 功能的演示程序。
它展示了如何通过图层笔 (Layer Pen) 组合并启用 SCANAhead 功能与 ALC 功能，
以及如何通过实体笔 (Entity Pen) 设置 SDC（点距控制）距离值。

## editor_script

此示例展示如何使用标记器脚本在加工前即时更新实体数据。
它创建使用 `TextConverters.SimpleScript` 的 SiriusText，通过脚本表达式生成序列号，并演示查看、保存、恢复、加载及编译来自 `.script`、C# 源文件或 DLL 的脚本实例。

## editor_slicer

这是一个演示程序，用于加载3D网格模型，将其沿指定的Z平面进行切片（Slicing）以提取轮廓（Contours），
并在该区域插入填充图案等增材制造（AM）功能。

## editor_steppermotor

这是一个利用RTC卡提供的步进电机（Stepper Motor）扩展端口进行控制功能的演示程序。

## editor_stitchedimage

此示例根据相机网格、图像分辨率和视场参数创建 `EntityStitchedImage`。
它模拟扫描头移动到各个图块位置并从文件获取相机图像，通过 `View.StitchedImage` 显示拼接结果，同时演示清除和重新构建拼接图像。

## editor_syncaxis

这是一个用于操作 XL-SCAN 系统（而非普通 RTC 卡）的演示程序。
专为 ACS 运动控制器 + excelliSCAN（或 intelliSCAN iV）+ RTC6 组合的大面积扫描系统设计，
通过 syncAXIS 库展示如何实现扫描仪与运动控制器的同步控制以及运动分解功能。

## editor_ui

提供的控件与 `EditorControlSupport.cs` 共享 DPI 感知的工具栏处理。现有 Font 宿主可按照 README 的 EXE DPI 设置启用缩放；应用拥有的 ImageList 和自定义固定像素布局也应与监视器 DPI 一致。

这是 Sirius3 库内部提供的 SiriusEditorControl、SiriusMultiEditorControl 用户控件的开源代码。
用户可利用此开源代码设计并定制所需的 UI。

## editor_viewer

处理后的数据（即 Recipe）由名为 Document 的对象进行管理，并会生成各种实体（Entity）并将其存储在此 Document 中。
本示例展示了如何将该 Document 与编辑器和查看器关联以进行渲染。即提供了一个“一个 Document，多个视图”的示例。

## editor_zpl

此示例使用离线 BinaryKits 渲染器，根据多个 ZPL 标签样例创建 `EntityImageZPL`。
它演示标签尺寸和打印密度设置、Unicode ZPL 数据、`^CW` 字体映射，以及用于本地预览和激光加工的后备字体配置。

## wpf_editor_entity

此原生 WPF 演示使用 `SpiralLab.Sirius3.UI.WPF.SiriusEditorControl` 复用 `editor_entity` 示例。它展示受支持目标框架中的 PropertyGrid 编辑与多选、撤销/重做、右键编辑窗口，以及网格显示命令。默认配置使用虚拟设备。

## wpf_editor_multiple

这是 `editor_multiple` 的原生 WPF 对应演示，在选项卡中承载两个相互独立的 `SiriusEditorControl`。每个编辑器注册自己的设备系统并拥有独立的 Document，因此可以分别编辑和加工两组不同的数据。共享的 `config.ini` 默认使用虚拟设备。

## wpf_editor_multiple2

这是 `editor_multiple2` 的原生 WPF 对应演示，在一个 `SiriusMultiEditorControl` 中注册两个设备系统。编辑器在保留同一个 Document 的同时切换当前设备系统，使相同的数据可以由任一系统进行加工。共享的 `config.ini` 默认使用虚拟设备。

## wpf_editor_ui

提供原生 WPF `SiriusEditorControl`、`SiriusMultiEditorControl` 及其支持文件的公开源码，用于自定义编辑器界面。宿主默认使用虚拟设备。
