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
察觉街道异常 -> 判断巡逻可信度 -> 分配有限撤离时间 -> 利用或失去社会掩护 -> 承受经过结果 -> 恢复经营并保留后果
```

## Mechanics And State

| Mechanic ID | Player verb or state | Inputs | Transition | Immediate feedback | Persistent effect | Story meaning |
| --- | --- | --- | --- | --- | --- | --- |
| MECH-01 | 局部巡逻阶段 | 章节触发、巡逻路径、玩家位置 | Routine -> Telegraph -> Passing -> Recovery | 人群、邻摊和空间声景按同一阶段变化 | 记录玩家是否亲历各阶段 | 压力来自街道共同感知，而非敌人刷新 |
| MECH-02 | 撤离资源分配 | 当前订单、收摊进度、邻摊求助、摊车位置 | 玩家在有限时间内推进一项或切换行动 | 货物逐件收起、顾客反应、邻摊动作、时间通过世界变化显现 | 改变收入、货损、社会支持与暴露 | 每一次自保都可能挤占帮助别人的时间 |
| MECH-03 | 社会掩护结算 | 此前帮助记录、当前求助、火锅摊表演状态 | CoverAvailable -> Explained / Obscured / Guarded / Refused | 老板调整座位与说辞、邻摊接手物品或刻意避开目光 | 消耗或强化一次社会支持关系 | 黑色幽默来自所有人共同完成一场明知虚假的表演 |
| MECH-04 | 低烈度经过结算 | 可见性、摊车状态、玩家行为、社会掩护、巡逻视线 | Passing -> Ignored / Warned / Disrupted | 目光、停步、简短交涉或物品被迫移动 | 保存一次被看见或警告记录；本切片不触发追逐 | 制度压力可以伤害生活而不必成为战斗 |
| MECH-05 | 经营恢复 | 撤离结果、物品位置、邻里记录 | Recovery -> Routine | 声音和摊位逐层恢复，缺失物品保持缺失 | 后果进入日结算和后续关系 | 躲过去不等于场景重置 |

## Choices And Tradeoffs

| Choice | Protects | Immediate benefit | Immediate cost | Long-term residue |
| --- | --- | --- | --- | --- |
| 完成当前订单 | 顾客承诺与收入 | 获得订单收入和顾客信任 | 减少收摊时间并提高暴露 | 熟客倾向增加，但警告概率上升 |
| 优先收拾自己 | 库存与摊车 | 降低货损和被看见概率 | 无法帮助邻摊或完成订单 | 安全记录改善，社会支持可能下降 |
| 帮助邻摊 | 共同体关系 | 邻摊更可能在未来预警或看守物品 | 自己的收摊进度落后 | 社会支持提高并解锁后续协助 |
| 提前转移 | 当下安全 | 最大化撤离距离 | 放弃当前客流和部分展开物品 | 暴露降低，但顾客与邻摊评价取决于现场情况 |

## Failure And Recovery

本切片没有传统失败画面。最坏结果是口头警告、订单流失、少量货物损坏或关系受损。玩家仍然继续当天经营，并在后续章节承担这些状态。

## Tuning Hypotheses

| Value or threshold | Real-world meaning | Hypothesis | Evidence needed |
| --- | --- | --- | --- |
| Telegraph window 8-14 秒 | 老摊贩从察觉到巡逻抵达的反应时间 | 足够完成一项行动，但不足以同时保护所有事物 | 四条选择分支的无 HUD 试玩录像 |
| Exposure 0-1 | 摊位在视线内的展开程度与可识别性 | 连续量比二元隐藏更能表现收摊不彻底的风险 | 不同展开程度下的经过结果日志 |
| Social support -2 至 +2 | 当地摊主愿意承担风险帮助玩家的程度 | 小范围离散值便于让单次行为产生可感知变化 | 后续预警与协助场景的分支检查 |

## Accessibility And Comprehension

巡逻预兆至少同时使用一种视觉变化和一种空间声音，不以颜色为唯一信息。关键警告对白提供字幕与方位提示选项，但默认不显示敌人轮廓、倒计时或全屏警报。
