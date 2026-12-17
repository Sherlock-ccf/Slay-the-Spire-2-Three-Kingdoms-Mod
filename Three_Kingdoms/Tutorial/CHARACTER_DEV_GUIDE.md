# 角色定义属性说明（TkCharacter.cs）

`TkCharacter` 继承 BaseLib 的 `PlaceholderCharacterModel`。下面列出它可覆盖的属性：**名称 / 是什么 / 应放什么类型的文件**，以及各项当前的状态（已启用 / 被注释）。

> **路径映射**：所有 `res://` 路径的相对根是 Godot 工程根目录 `Three_Kingdoms/`。
> 即 `res://Foo/Bar` = 仓库里的 `Three_Kingdoms/Foo/Bar`。
> 例：`res://Three_Kingdoms/scenes/Tk_bg.tscn` = `Three_Kingdoms/Three_Kingdoms/scenes/Tk_bg.tscn`。

---

## 一、基础信息（非资源路径）

| 属性 | 是什么 | 值类型 / 取值 | 当前值 |
|---|---|---|---|
| `NameColor` | 角色名显示颜色 | `Color` | `(1, 1, 0.6)` 淡金 |
| `EnergyLabelOutlineColor` | 能量数字的描边颜色 | `Color` | `(0.8, 0.7, 0)` |
| `Gender` | 角色性别 | `CharacterGender` | `Masculine` |
| `StartingHp` | 初始生命上限 | `int` | `70` |
| `CardPool` | 该角色所属卡池 | `CardPoolModel`（`ModelDb` 引用） | `TkCardPool` |
| `RelicPool` | 该角色所属遗物池 | `RelicPoolModel`（`ModelDb` 引用） | `TkRelicPool` |
| `PotionPool` | 该角色所属药水池 | `PotionPoolModel`（`ModelDb` 引用） | `TkPotionPool` |
| `StartingDeck` | 初始牌组 | `IEnumerable<CardModel>` | 5 杀 + 4 闪 + 1 桃 + 1 酒 |
| `StartingRelics` | 初始遗物 | `IReadOnlyList<RelicModel>` | `InitRelicOne` |
| `GetArchitectAttackVfx` | 攻击命中时随机选用的 VFX 名称列表（相对 `res://` 下 vfx 目录） | `List<string>` | 5 个 `vfx/vfx_*` 名 |

---

## 二、外观与场景（值为 `.tscn` 场景路径）

| 属性 | 是什么 | 应放文件类型 | 当前值 / 状态 |
|---|---|---|---|
| `CustomVisualPath` | 角色战斗模型场景 | `.tscn` | `res://Three_Kingdoms/scenes/Tk_character.tscn` |
| `CustomIconPath` | 角色头像场景（第 2 号，一般用于 UI 里的动态头像） | `.tscn` | `res://Three_Kingdoms/scenes/Tk_icon.tscn` |
| `CustomEnergyCounterPath` | 能量计数器 UI 场景 | `.tscn` | `res://Three_Kingdoms/scenes/Tk_energy_counter.tscn` |
| `CustomRestSiteAnimPath` | 休息点（火堆）动画场景 | `.tscn` | `res://Three_Kingdoms/scenes/Tk_rest_site.tscn` |
| `CustomMerchantAnimPath` | 商店商人动画场景 | `.tscn` | `res://Three_Kingdoms/scenes/Tk_merchant.tscn` |
| `CustomCharacterSelectBg` | 选人界面背景场景 | `.tscn` | `res://Three_Kingdoms/scenes/Tk_bg.tscn` |
| `CustomTrailPath` | 出牌时卡牌的拖尾特效场景 | `.tscn` | **被注释**（示例值是本体铁甲战士的 `res://scenes/vfx/card_trail_ironclad.tscn`） |
| `CustomCharacterSelectTransitionPath` | 选人确认后进入游戏的转场材质 | `.tres`（材质 / `ShaderMaterial`） | **被注释**（示例值是铁甲战士的 `res://materials/transitions/ironclad_transition_mat.tres`） |

---

## 三、图标 / 贴图（值为纹理路径）

| 属性 | 是什么 | 应放文件类型 | 当前值 / 状态 |
|---|---|---|---|
| `CustomIconTexturePath` | 角色头像贴图（静态纹理） | 纹理（`.svg` / `.png`，经 Godot 导入） | `res://Three_Kingdoms/images/icon/Tk_icon.svg` |
| `CustomCharacterSelectIconPath` | 选人界面的角色图标 | 纹理（`.png`） | `res://Three_Kingdoms/images/select/char_select_Tk.png` |
| `CustomCharacterSelectLockedIconPath` | 选人界面的角色图标（锁定态） | 纹理（`.png`） | `res://Three_Kingdoms/images/select/char_select_Tk_locked.png` |
| `CustomMapMarkerPath` | 地图（楼层图）上代表该角色的标记图标 | 纹理（`.png` / `.svg`）〔类型为命名推断〕 | **被注释**（`null`） |

---

## 四、多人互动（猜拳手臂贴图）

联机时的石头剪刀布互动，各手势的手臂贴图。四项均为纹理（`.png`）。当前全部**被注释**（`null`）：

| 属性 | 是什么 |
|---|---|
| `CustomArmPointingTexturePath` | 猜拳「指向」手势的手臂贴图 |
| `CustomArmRockTexturePath` | 猜拳「石头」的手臂贴图 |
| `CustomArmPaperTexturePath` | 猜拳「布」的手臂贴图 |
| `CustomArmScissorsTexturePath` | 猜拳「剪刀」的手臂贴图 |

---

## 五、音频

| 属性 | 是什么 | 应放文件类型 | 当前值 / 状态 |
|---|---|---|---|
| `CharacterTransitionSfx` | 选人确认后的转场音效 | FMOD 事件路径（`event:/...`） | **已启用**：`event:/sfx/ui/wipe_ironclad`（目前借用铁甲战士的音效） |
| `CharacterSelectSfx` | 选人界面音效 | FMOD 事件路径 | **被注释**（`null`） |
| `CustomAttackSfx` | 攻击音效 | FMOD 事件路径 | **被注释**（`null`） |
| `CustomCastSfx` | 施法音效 | FMOD 事件路径 | **被注释**（`null`） |
| `CustomDeathSfx` | 死亡音效 | FMOD 事件路径 | **被注释**（`null`） |

---

## 备注

- **「被注释」的含义**：属性被注释 = 不覆盖、使用基类 / 引擎默认值（多数默认是无自定义，即沿用默认表现）。
- `CustomTrailPath` 与 `CustomCharacterSelectTransitionPath` 里写的路径指向的是**本体铁甲战士**的资源，是当初照抄模板留下的示例，并非本 mod 的资源。
- `CharacterTransitionSfx` 是**启用中**的，且用的仍是**铁甲战士**的转场音效；若要给本角色独立音效，需替换为自己的 FMOD 事件路径。
- 本文件原先的中文注释已损坏（保存为 `U+FFFD` 乱码，Git 历史中同样损坏、无法恢复），现已全部删除；本说明文档即为其替代。
