# RBMFireArchersCompatCN 与 RBM 弓系调整 — 会话过程记录

本文档汇总本仓库内 **FireArchers / STP / RBM** 兼容工作与 **高磅弓射程·射速** 审计结论，便于回溯决策与验证。非用户手册；具体玩法以游戏内表现为准。

---

## 一、FireArchers 兼容（RBMFireArchersCompatCN）

### 1. 目标

- 在 **Realistic Battle Mod（RBM）**、**FireArchers**、**Special Troops Plus（STP）** 共存时，补齐火箭/信号箭/烟箭等弹药与数值、避免视觉与装备逻辑冲突。
- 通过 RBM 自带 **config.xml / 游戏内设置** 区分 **StpOnly** 与 **ExtendToRbm**，并支持调试日志。

### 2. 已定位根因（节选）

| 问题 | 说明 |
|------|------|
| 全军「像火箭兵」、人物 quiver/贴图炸裂 | `GRE_*` 涂蜡通用箭被映射为 `fire_arrows_t` / `fire_bolt_t` 等 legacy 桶，导致几乎所有远程兵满足 FireArchers「带火箭弹药」判定；多桶别名同时命中时会叠特效。 |
| 资格 Harmony 过宽 | `HasAnyCompatAmmo` 等曾把 **legacy** 与 **rbm 别名**重复叠加；对 `IsAgentEligibleToBeActiveFireArcher` 打 postfix 会把不满足原模组条件的 agent 拉进整套火箭视觉管线，加剧 mesh 错乱。 |
| Items 未加载 | `SubModule.xml` 中 `<XmlName id="Items" path="ModuleData/...">` 会与引擎默认的 `ModuleData/` 前缀拼接成 **双份 `ModuleData`**，导致 `rbm_*` 弹药 ItemObject 始终不存在。正确写法与 RBM 其它 XML 一致：`path="RBMFireArchersCompat_items"`。 |
| 虚假 Xml 类型 | `<XmlName id="FireArrowDataExtensions">` 非引擎标准管道；FireArchers 自身通过 DLL 读 `fire_arrow_extensions.xml`。假节点可能干扰同段 `<Xmls>` 解析。 |
| 模组互斥 | **PerfectFireArrows** 与 **FireArchers** 同开易导致火箭特效/逻辑冲突；建议二选一。 |

### 3. 已采取的技术措施（摘要）

- **去掉** `GRE_* → legacy` 的隐式映射；ExtendToRbm 下 **仅** 对显式列出的 `rbm_fire_*`、`rbm_signal_*`、`rbm_whistling_*`、`rbm_fire_bolt_*`、`rbm_smoke_bolt_*` 做别名。
- **StpOnly**：不挂载 FireArchers 资格类 Harmony postfix，交由 FireArchers 原生判定。
- **ExtendToRbm**：仅挂载 `HasAnyFireAmmoInEquipment`、`HasWieldedFireAmmo`、`HasSpecificAmmoInEquipment`；**移除** `IsAgentEligibleToBeActiveFireArcher` postfix。
- **compat 检测** 不再把 legacy ID 混入「扩展别名」；装备枚举改用 `MissionWeapon` + `WeaponClass.Arrow/Bolt`，避免弓身等非弹药 ID。
- **`RBMFireArchersCompat_troops.xml`**：STP 火箭兵兵种使用 **legacy** 弹药（`fire_arrows_t`、`fire_bolt_t`、`smoke_bolt_t`），保证 StpOnly 下 FireArchers 仍可识别；经 `SubModule.xml` 注册 **`NPCCharacters`**。
- **`RBMFireArchersCompatCN` 启动**：向 `Documents\...\RBMFireArchersCompatCN\fire_ammo_runtime.log` 写入横幅（mode / runtimeMutation / debugLog）。
- **部署**：纠正 Items path；移除无效 FireArrow Extensions 节点与多余 `ModuleData` 前缀；构建复制 `troops`、`items`、`ammo_config`。

### 4. 用户操作建议

- 修改 **FireArchers 兼容模式** 后务必 **重启游戏**（标志位在 `OnSubModuleLoad` 读取）。
- **勿**同时启用 PerfectFireArrows 与 FireArchers。
- 验证时查看 `fire_ammo_runtime.log`：`startup`、`OK rbm_*` vs `No ItemObject`；老存档部队装备可能需重新编成。

---

## 二、RBM 弓系：高磅弓射程与射速（设计定标与实现）

### 1. 现象与上游期望（用户描述）

- 弓技能满足该弓 **difficulty（与 XML 磅数档位一致）** 时：**射程应更明显**（满拉/能效），**射速不宜**远低于低磅弓 + 低熟练的组合。

### 2. 代码审计结论（实现前）

- **初速**：[`Utilities.calculateMissileSpeed`](RealisticBattleCombatModule/Utilities.cs)（弓/长弓/弩分支）仅用弹药重与 **`drawWeight`（通常为物品 `MissileSpeed` 表示的磅数）** 算物理速度，**未含技能**，故同弓同箭下高/低熟练初速一致 → 体感「射程没边远」。
- **射速**：RBM [`RBMXML/RBMCombat_ranged.xml`](RBMXML/RBMCombat_ranged.xml) 中 **高磅弓 `thrust_speed` 更低**（拉弓动画更慢）；[`Utilities.CalculateVisualSpeeds`（EquipmentElement 重载）](RealisticBattleCombatModule/Utilities.cs) **无 `Bow`/`Crossbow` 分支**，[`RangedRework.Agent.WeaponEquipped`](RealisticBattleCombatModule/CombatModule/RangedRework.cs) 中弓在写入速度前遇 `continue`，导致 **武器统计显示层不会按技能拉回 thrust**；仅依赖原版弓技能加成 [`SetWeaponSkillEffectsOnAgentPatch`](RealisticBattleAiModule/AiModule/SetWeaponSkillEffectsOnAgentPatch.cs) 的 **全局曲线**，无法按「技能 − difficulty」抵消高磅 XML 惩罚。

### 3. 本次采用的默认数值策略（定标说明）

以下作为 **Compat 分支的合理默认**，未与上游 RBM 主仓库逐条对表；若需与官方 release 完全一致，应用 diff 覆盖本节系数。

**A. 初速（`calculateMissileSpeed` 扩展）**

- 新增可选参数：`effectiveRangedSkill`、`weaponDifficulty`。  
- **未传**（tooltip 等旧调用保持三参数）或 `weaponDifficulty <= 0`：**不应用**技能乘子。  
- 否则仅对 `bow` / `long_bow` / `crossbow` / `crossbow_fast`：
  - `ratio = skill / difficulty`
  - `ratio < 1`：`mult = 0.58 + 0.42 * ratio`（拉不满 → 明显减程）
  - `ratio ≥ 1`：`mult = 1 + 0.07 * clamp((ratio−1)×(difficulty/100), 0, 0.35)`（略奖励超纲熟练）
  - 结果下限夹紧，避免除零或异常低龄速度。

**B. 武器统计 thrust / swing（`CalculateVisualSpeeds`）**

- 为 **`Bow` / `Crossbow`** 增加分支：基于 XML `GetModifiedThrustSpeedForUsage` 与 **`effectiveSkillDR`**、**`Item.Difficulty`**，将 thrust 向 **目标带**（弓约 92+、弩约 85+）插值，`overSkill` 由 `(effectiveSkillDR − 0.85×difficulty) / 60` 限幅，使 **熟练达标后拉弦统计接近轻装快弓档**，而不会完全扁平化_XML 分层。

### 4. 验证

- 在游戏内 RBM 配置 **RBM Combat** 区可将 **弓弩熟练度对齐武器难度**（`BowCrossbowSkillDrawTuning`，默认开）关闭以恢复「仅物理初速、不覆写弓弩 thrust 统计」行为。
- 启用 **开发者远程调试**（`DeveloperRangedDebug`）后 `COMBAT_RANGED` 中会看到：
  - **装备**：`skillDrawTune=on|off`、`thrustXml`（XML 基底）、`thrustSp(applied)` 等（开关关时提示不覆写统计）；
  - **发射**：`phys` / `final` 初速、`msSkillMult`（相对纯物理的倍数）、同一 `skillDrawTune` 与 `skill` / `diff`。
- 首次加载时 **CONFIG** 汇总行含 `BowCrossbowSkillDrawTuning=True/False`。
- 对比：同款箭、两把 difficulty 与磅数差异明显的弓；高熟练在开调整开关时应看到更高的 `finalMs`（若先前 skill&lt;diff）与更高的 `thrustSp(applied)`。

---

## 三、文件索引（实现落点）

| 用途 | 路径 |
|------|------|
| FireArchers 补丁入口 | [`RBMFireArchersCompatCN/SubModule.cs`](RBMFireArchersCompatCN/SubModule.cs) |
| 弹药别名与判定 | [`RBMFireArchersCompatCN/RbmFireArchersAmmoConfig.cs`](RBMFireArchersCompatCN/RbmFireArchersAmmoConfig.cs) |
| STP 火箭兵覆盖 | [`RBMFireArchersCompatCN/ModuleData/RBMFireArchersCompat_troops.xml`](RBMFireArchersCompatCN/ModuleData/RBMFireArchersCompat_troops.xml) |
| 模块加载 | [`RBMFireArchersCompatCN/SubModule.xml`](RBMFireArchersCompatCN/SubModule.xml) |
| 弓初速 · 武器视觉速度 | [`RealisticBattleCombatModule/Utilities.cs`](RealisticBattleCombatModule/Utilities.cs), [`RealisticBattleCombatModule/CombatModule/RangedRework.cs`](RealisticBattleCombatModule/CombatModule/RangedRework.cs) |
| Agent ready 倍数（近战+弓原版条） | [`RealisticBattleAiModule/AiModule/SetWeaponSkillEffectsOnAgentPatch.cs`](RealisticBattleAiModule/AiModule/SetWeaponSkillEffectsOnAgentPatch.cs) |

---

*文档生成与弓系补丁同批次提交；后续迭代请在本文件追加小节并注明日期。*
