---
slice_id: "first-patrol"
title: "第一次巡逻"
storyboard_ref: "第一章详细故事板：07-09"
status: "ready"
---

# Mechanic Contract

## Player Goal

在信息不完全的情况下保存最重要的事物，并在巡逻经过后继续当天经营。

## Perception-Action Loop

```text
察觉街道异常 -> 判断巡逻可信度 -> 确认标识与工装 -> 强制中断经营 -> 分配有限撤离时间 -> 利用或失去社会掩护 -> 承受经过结果 -> 恢复经营并保留后果
```

## Mechanics And State

| Mechanic ID | Player verb or state | Inputs | Transition | Immediate feedback | Persistent effect | Story meaning |
| --- | --- | --- | --- | --- | --- | --- |
| MECH-01 | 局部巡逻阶段 | 章节触发、巡逻路径、玩家位置 | Routine -> Telegraph -> ConfirmedEvacuation -> Passing -> Recovery | 人群、邻摊和空间声景按同一阶段变化；ConfirmedEvacuation 必须同时具备醒目标识车辆与可辨认制式工装 | 记录玩家是否亲历各阶段 | 压力来自街道共同感知，而非敌人刷新；身份确认不是猜测 |
| MECH-02 | 撤离资源分配 | 当前订单、收摊进度、邻摊求助、摊车位置、巡逻阶段 | Telegraph 允许误判并继续当前动作；进入 ConfirmedEvacuation 时强制退出 Serving，只允许 Extinguishing / Packing / Helping / Moving / Abandoning | 炉火熄灭、货物逐件收起或遗落、顾客离开、邻摊动作与车辆起步共同显现 | 改变收入、退款债务、货损、对具体对象的帮助或拒绝记录与暴露 | 摊贩会误判预警，但不会在亲眼确认城管到场后继续营业；每一次自保仍会挤占帮助别人的时间 |
| MECH-03 | 社会掩护结算 | 此前帮助对象、行为、见证来源与承担风险，当前求助，火锅摊表演状态 | CoverAvailable -> Explained / Obscured / Guarded / Refused | 老板调整座位与说辞、邻摊接手物品或刻意避开目光 | 写入谁为谁提供了哪种掩护，以及因此承担的物质或暴露后果 | 黑色幽默来自所有人共同完成一场明知虚假的表演 |
| MECH-04 | 低烈度经过结算 | 可见性、摊车状态、撤离路径、社会掩护、巡逻视线 | Passing -> Ignored / Warned / Disrupted | 目光、追着移动车辆喊出的短句或被迫遗落的物品；直接接触只在路线受阻、人车被追上或物品受控后出现 | 保存一次被看见或警告记录；本切片不触发追逐 | 制度压力可以伤害生活而不必成为战斗，也不靠摊主留下受访问表现 |
| MECH-05 | 经营恢复 | 撤离结果、物品位置、邻里记录 | Recovery -> Routine | 声音和摊位逐层恢复，缺失物品保持缺失 | 后果进入日结算和后续关系 | 躲过去不等于场景重置 |

## Choices And Tradeoffs

| Choice | Protects | Immediate benefit | Immediate cost | Long-term residue |
| --- | --- | --- | --- | --- |
| 暂不响应未确认预警 | 眼前订单与营业时间 | Telegraph 阶段继续当前动作 | ConfirmedEvacuation 到来时经营被强制中断，可收拢时间更少 | 订单、退款债务、货损与暴露取决于确认时的展开程度 |
| 优先收拾自己 | 库存与摊车 | 降低货损和被看见概率 | 无法帮助邻摊，当前订单立即中断 | 安全记录改善；发出求助却未获回应的具体邻摊会记住本次事件 |
| 帮助邻摊 | 共同体关系 | 受到帮助且亲眼看见过程的邻摊更可能在未来预警或看守物品 | 自己的收摊进度落后 | 写入帮助对象、行为、见证者与承担风险；后续角色按具体历史回应 |
| 提前转移 | 当下安全 | 最大化撤离距离 | 放弃当前客流和部分展开物品 | 暴露降低，但顾客与邻摊评价取决于现场情况 |

## Failure And Recovery

本切片没有传统失败画面。最坏结果是口头警告、订单流失、少量货物损坏或关系受损。玩家仍然继续当天经营，并在后续章节承担这些状态。

## Tuning Hypotheses

| Value or threshold | Real-world meaning | Hypothesis | Evidence needed |
| --- | --- | --- | --- |
| Telegraph window 8-14 秒 | 老摊贩从察觉异常到车辆标识与人员工装得到确认的反应时间 | 足够提前完成一项收拢或协助动作；不响应者会在 ConfirmedEvacuation 被强制中断经营 | 四条选择分支的无 HUD 试玩录像与状态日志 |
| Exposure 0-1 | 摊位在视线内的展开程度与可识别性 | 连续量比二元隐藏更能表现收摊不彻底的风险 | 不同展开程度下的经过结果日志 |
| 具体互助事件集合 | 谁在何时看见玩家为哪一摊承担了什么损失 | 角色读取与自己相关或可信转述的事件，比统一支持度更能产生可解释的后续帮助 | 逐项删除、添加互助事件后的预警、遮挡与看守分支检查 |

## Accessibility And Comprehension

巡逻预兆至少同时使用一种视觉变化和一种空间声音，不以颜色为唯一信息。关键警告对白提供字幕与方位提示选项，但默认不显示敌人轮廓、倒计时或全屏警报。
