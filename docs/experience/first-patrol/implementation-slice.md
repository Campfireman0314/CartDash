---
slice_id: "first-patrol"
title: "第一次巡逻"
storyboard_ref: "第一章详细故事板：07-09"
status: "ready"
---

# Implementation Slice

## Repository Evidence Inspected

- `project.godot`: Godot 4.6、C#、Jolt 与 FMOD 自动加载；`interact` 当前映射到 E 键。
- `scene/EscapeDemoCopy_01.tscn`: 当前启动原型包含 `OfficerSpawner` 和测试 HUD，不适合作为低烈度巡逻宿主。
- `scripts/gameplay/pawns/Player3D.cs`: `interact` 当前直接调用 `DoKnockdownPulse()`，必须在章节交互中明确隔离。
- `prefabs/pawns/Player.tscn`: 当前没有摊车实体，只有角色、相机、碰撞体和攻击区域。
- `scripts/gameplay/pawns/Officer3D.cs`: 当前角色持续追踪玩家，不能直接用于无追逐巡逻。
- `scripts/gameplay/pawns/OfficerSpawner.cs`: 默认生成三名追逐者并持续增援，必须与本切片宿主场景隔离。
- `scripts/gameplay/camera/CameraDirector.cs`: 已有跟随、FOV 与挤压区混合，可复用镜头过渡能力。
- `addons/fmod/`: FMOD 集成能够初始化，但仓库中没有本切片所需的已创作事件或参数证据。

## Existing Behavior To Reuse

- 复用 `Player3D` 的基础移动惯性作为临时玩家移动层。
- 复用 `CameraDirector` 的平滑臂长、FOV 与高度混合，不让巡逻触发独立战斗相机。
- 复用 FMOD Godot 插件作为事件与参数桥接基础，但所有事件名保持“拟新增”状态。
- 不复用 `OfficerSpawner` 或 `Officer3D` 的追逐行为；本切片使用独立的低烈度巡逻角色与宿主场景。
- `FirstPatrol.tscn` 使用夜间街道配置，遭遇开始时四组邻摊均在场且火锅摊已经营业；本切片不实现或回放火锅摊的进场搭建。
- 昼夜标题转场由章节宿主中的拟新增 `DayToNightTitleTransition` 负责；它完成镜头回落并归还控制权后，才能激活 `FirstPatrol.tscn`。两者之间保留正常夜市 Routine，不共享标题音乐与巡逻预兆状态。

## Proposed State Ownership

| State | Authoritative owner | Consumers | Persistence boundary |
| --- | --- | --- | --- |
| Local patrol stage | 拟新增 `PatrolEncounter3D` | 摊位表演、人群、巡逻路径、经营状态、相机、音频桥；唯一合法顺序包含 ConfirmedEvacuation | 当前遭遇 |
| Contextual player action | 拟新增 `PlayerActionRouter` | 订单、收摊、协助、摊车交互；压制本章击倒动作 | 当前交互上下文 |
| Cart load, pack progress, and damage | 拟新增 `VendorCart3D` | 玩家移动、暴露、视听提示、日结算 | 跨当前工作日 |
| Exposure | `PatrolEncounter3D` 从摊车展开、视线和行为计算 | 经过结算、视听提示 | 遭遇后写入日记录 |
| Crowd tension | `PatrolEncounter3D` 依据巡逻阶段、可见人群反应和 Recovery 进度计算 | 人群表演、`StreetAudioBridge`、FMOD 参数 | 当前遭遇；不跨日保存 |
| Concrete relationship events and material residue | 拟新增章节 `DayState` | 火锅摊读取与本摊相关的帮助对象、行为、见证者和风险记录；库存和警告分支 | 跨可玩日 |
| Waiting customer state and trust | 拟新增 `WaitingCustomer3D`，结果写入 `DayState` | 订单交互、顾客视听提示、日结算 | 当前订单；结果跨可玩日 |
| Patrol cue literacy | 玩家本人通过重复声纹学习 | 不设游戏状态消费者 | 不保存数值；由重复遭遇设计验证 |

## Godot / FMOD Mapping

| ID | Existing or proposed | Scene / script / resource / event | Responsibility |
| --- | --- | --- | --- |
| MECH-01 | Proposed | `scripts/gameplay/directors/PatrolEncounter3D.cs` | 管理 Routine、Telegraph、ConfirmedEvacuation、Passing、Recovery 与分支结果；身份确认要求醒目标识车辆和制式工装进入可辨范围 |
| MECH-02 | Proposed | `scripts/gameplay/interactions/PlayerActionRouter.cs`, `scripts/gameplay/interactions/VendorWorkState.cs` | 表示订单、收摊、协助和转移的可中断进度；ConfirmedEvacuation 强制退出 Serving 并隔离继续制作与击倒输入 |
| MECH-03 | Proposed | `prefabs/stalls/HotpotCoverPerformance.tscn`, `scripts/gameplay/stalls/HotpotCoverPerformance.cs` | 表演假顾客策略，并根据火锅老板亲历或可信得知的具体互助事件提供解释、遮挡或看守 |
| MECH-04 | Proposed | `prefabs/pawns/PatrolOfficer.tscn`, `scripts/gameplay/pawns/PatrolOfficer3D.cs` | 沿 authored path 经过、观察和口头警告，不进入追逐 |
| MECH-05 | Proposed | `scripts/gameplay/story/DayState.cs` | 保存收入、货损、带对象与见证来源的互助事件、暴露与警告记录 |
| VIS-01 | Proposed | `prefabs/encounters/FirstPatrol.tscn/CrowdCues` | 用可控占位角色验证人流方向变化 |
| VIS-02 | Proposed | `prefabs/encounters/FirstPatrol.tscn/StallCues` | 驱动邻摊错峰收拾与恢复表演 |
| VIS-03 | Proposed | `prefabs/stalls/HotpotCoverPerformance.tscn` | 呈现火锅车撤离、老板假装顾客与社会掩护 |
| VIS-04 | Proposed | `prefabs/pawns/PatrolOfficer.tscn` | 经过并执行可见性检查，不复用追逐 AI |
| VIS-05 | Proposed | `prefabs/encounters/FirstPatrol.tscn/RecoveryCues` | 根据实际损耗恢复街道而非重置 |
| AUD-01 | Proposed | FMOD `event:/Street/Enforcement/DistantPatrol` | 空间化远端巡逻预兆 |
| AUD-02 | Proposed | FMOD `event:/Street/Stalls/PackDown` | 邻摊和街道反应层 |
| AUD-03 | Proposed | FMOD `event:/Street/Stalls/HotpotCover` | 火锅摊表演、寒暄和帮助分支 |
| AUD-04 | Proposed | FMOD `event:/Street/Enforcement/PassBy` | 近场经过、脚步、对讲机和简短用语 |
| AUD-05 | Proposed | FMOD snapshot `snapshot:/Street/PostPatrolGap` | 控制短暂空档与不完全恢复 |
| VIS-06 | Proposed | `prefabs/customers/WaitingCustomer.tscn`, `scripts/gameplay/customers/WaitingCustomer3D.cs` | 呈现等待、催促、留下或离开的顾客反馈 |
| AUD-06 | Proposed | FMOD `event:/Street/Customers/WaitingResponse` | 顾客等待与订单结果的近场语音和脚步 |

## Ordered Tasks

| Implementation ID | Dependencies | Affected paths | Work | Observable completion | Evidence IDs |
| --- | --- | --- | --- | --- | --- |
| IMPL-01 | None | `scripts/gameplay/directors/PatrolEncounter3D.cs`, `prefabs/encounters/FirstPatrol.tscn`, `tests/scenes/FirstPatrolStateTests.tscn` | 建立夜间街道配置、巡逻阶段、路径与低烈度结果数据契约 | 测试场景只在标题转场完成、越肩镜头归位并恢复控制后进入 Routine；四组邻摊齐聚且火锅摊已营业，随后按 Routine -> Telegraph -> ConfirmedEvacuation -> Passing -> Recovery 发出信号，ConfirmedEvacuation 的画面证据同时包含醒目标识车辆与制式工装，且没有追逐信号 | EVID-01, EVID-02 |
| IMPL-02 | IMPL-01 | `scripts/gameplay/interactions/PlayerActionRouter.cs`, `scripts/gameplay/pawns/Player3D.cs`, `prefabs/pawns/Player.tscn` | 增加上下文动作路由；经营章节中 E 键优先交互并禁用 `DoKnockdownPulse()`；ConfirmedEvacuation 后禁用继续制作和收款，只保留关火、收拢、弃物、协助与移动 | 状态进入 ConfirmedEvacuation 的同帧中断 Serving；之后订单交互不能继续推进，撤离交互与移动仍可用，巡逻角色进入攻击区域时按 E 不会击倒 | EVID-01, EVID-02, EVID-03 |
| IMPL-03 | IMPL-02 | `scripts/gameplay/props/VendorCart3D.cs`, `prefabs/props/VendorCart.tscn`, `scripts/gameplay/interactions/VendorWorkState.cs`, `tests/scenes/VendorCartWorkStateTests.tscn` | 建立可见摊车、装载、收摊、损耗和暴露贡献的最小运行时实体 | 越肩镜头中摊车持续可见，四项行为竞争同一撤离窗口 | EVID-01, EVID-02, EVID-03 |
| IMPL-05 | IMPL-02, IMPL-03 | `scripts/gameplay/story/DayState.cs`, `tests/scenes/DayStatePatrolOutcomeTests.tscn` | 保存订单、损耗、具体互助事件、暴露与警告结果；互助事件包含对象、行为、见证来源与风险，不汇总成支持度；明确不保存巡逻识别技能值 | 重新加载测试章节后结果仍可逐项查询，同一远端声纹仍由玩家自行识别 | EVID-02, EVID-03 |
| IMPL-07 | IMPL-02, IMPL-05 | `scripts/gameplay/customers/WaitingCustomer3D.cs`, `prefabs/customers/WaitingCustomer.tscn`, `tests/scenes/WaitingCustomerPatrolTests.tscn` | 建立等待顾客实体、订单反馈、退款债务和顾客信任结果 | Telegraph 阶段顾客可等待或离开；ConfirmedEvacuation 后不能等待继续制作，只能离场或留下事后退款结果，并写入 `DayState` | EVID-02, EVID-03, EVID-05 |
| IMPL-04 | IMPL-01, IMPL-03, IMPL-05, IMPL-07 | `scripts/gameplay/stalls/HotpotCoverPerformance.cs`, `prefabs/stalls/HotpotCoverPerformance.tscn`, `scripts/gameplay/audio/StreetAudioBridge.cs` | 绑定 VIS-01 至 VIS-06 与 AUD-01 至 AUD-06，并实现火锅表演、顾客反馈和社会掩护分支 | 表演在巡逻抵达前完成；与火锅摊相关的具体互助事件推导 NoCover、ObjectWatch 或 PhysicalCover，并改变遮挡、对白和物品看守；`crowd_tension` 转换可追踪 | EVID-03, EVID-04, EVID-05 |
| IMPL-06 | IMPL-01, IMPL-02, IMPL-03, IMPL-04, IMPL-05, IMPL-07 | `scene/chapters/Chapter01Day.tscn`, `prefabs/transitions/DayToNightTitleTransition.tscn`, `prefabs/encounters/FirstPatrol.tscn`, `project.godot` | 在独立章节宿主中衔接昼夜标题转场与故事板 07-09；镜头归位和控制恢复前不得激活巡逻，不实例化 `OfficerSpawner`、追逐型 `Officer3D` 或测试 HUD | 标题转场直接进入完整夜市，正常经营基线清晰存在后才出现首个预兆；四条核心选择均完成遭遇且产生不同余波，章节运行中不存在自动追逐和增援 | EVID-02, EVID-03, EVID-04, EVID-05 |

## Evidence Plan

| Evidence ID | Method | Proves | Artifact or command |
| --- | --- | --- | --- |
| EVID-01 | C# 构建与静态检查 | 新状态契约与现有 Godot 4.6 项目兼容 | `dotnet build CartDash.csproj`; `docs/experience/first-patrol/evidence/build.txt` |
| EVID-02 | 聚焦场景测试与状态日志 | 阶段顺序、身份确认、经营强制中断、输入隔离、摊车、顾客、掩护分支和持久记录正确 | 依次执行 `& 'C:\Godot_v4.6.1-stable_mono_win64\Godot_v4.6.1-stable_mono_win64.exe' --headless --path . --scene res://tests/scenes/FirstPatrolStateTests.tscn --quit-after 300`<br>`& 'C:\Godot_v4.6.1-stable_mono_win64\Godot_v4.6.1-stable_mono_win64.exe' --headless --path . --scene res://tests/scenes/VendorCartWorkStateTests.tscn --quit-after 300`<br>`& 'C:\Godot_v4.6.1-stable_mono_win64\Godot_v4.6.1-stable_mono_win64.exe' --headless --path . --scene res://tests/scenes/DayStatePatrolOutcomeTests.tscn --quit-after 300`<br>`& 'C:\Godot_v4.6.1-stable_mono_win64\Godot_v4.6.1-stable_mono_win64.exe' --headless --path . --scene res://tests/scenes/WaitingCustomerPatrolTests.tscn --quit-after 300`；输出汇总到 `docs/experience/first-patrol/evidence/state-tests.txt` |
| EVID-03 | 四分支连续游戏录像与帧图 | 无 HUD 预兆可读、摊车与顾客可见、选择竞争时间且后果不重置 | `capture-standard-1920x1080.mp4`; `capture-wide-2560x1080.mp4`; `capture-narrow-1024x768.mp4`; 文件保存到 `docs/experience/first-patrol/evidence/` |
| EVID-04 | FMOD 参数/事件日志和监听检查 | 五个声音提示由同一巡逻状态驱动，遮蔽与恢复符合提示表 | `docs/experience/first-patrol/evidence/fmod-profiler-session.zip`; `audio-review.md` |
| EVID-05 | 叙事与黑色幽默复核 | 火锅摊表演、社会帮助和日常化压力没有退化成战斗教程 | `docs/experience/first-patrol/evidence/narrative-review.md` |

## Risks And Rollback Boundary

最大风险是为一个切片过早建立完整全局系统。第一实现只允许局部巡逻状态、最小摊车与工作进度、上下文输入路由和章节级后果记录。若模型不能复用，回滚范围限制在新章节、遭遇 prefab、摊车占位实体、拟新增组件和 `DayState`；现有 `EscapeDemoCopy_01.tscn` 的追逐原型保持独立。
