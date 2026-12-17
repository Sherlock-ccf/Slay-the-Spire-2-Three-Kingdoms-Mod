<p align="center">
  <img src="docs/images/three-kingdoms.svg" width="100%" alt="杀戮尖塔 2 · 三国杀模组 | Slay the Spire 2 · Three Kingdoms Mod">
</p>

<p align="center">
  <a href="#中文介绍"><strong>简体中文</strong></a>　·　<a href="#english"><strong>English</strong></a>　·　<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3747628181">Steam 创意工坊 / Workshop</a>　·　<a href="https://github.com/Sherlock-ccf/Slay-the-Spire-2-Three-Kingdoms-Mod/releases">Releases</a>　·　<a href="https://github.com/Sherlock-ccf/Slay-the-Spire-2-Three-Kingdoms-Mod/issues">反馈 / Issues</a>
</p>

<p align="center">
  <strong>手里只剩一张「闪」。留着挡下致命一击，还是交给张角，换三道雷？</strong><br>
  One <em>Dodge</em> left. Save it to stop a lethal blow, or let Zhang Jiao trade it for three bolts of lightning?
</p>

<table>
  <tr>
    <td align="center" width="33%"><img src="Three_Kingdoms/Three_Kingdoms/images/cards/LeiJi.png" alt="界张角 · 雷击 / Zhang Jiao" width="100%"><br><strong>界张角 · 雷击</strong><br>Thunder Strike</td>
    <td align="center" width="34%"><img src="Three_Kingdoms/Three_Kingdoms/images/cards/HuoJi.png" alt="谋诸葛亮 · 火计 / Zhuge Liang" width="100%"><br><strong>谋诸葛亮 · 火计</strong><br>Fire Stratagem</td>
    <td align="center" width="33%"><img src="Three_Kingdoms/Three_Kingdoms/images/cards/KuangGu.png" alt="势魏延 · 狂骨 / Wei Yan" width="100%"><br><strong>势魏延 · 狂骨</strong><br>Frenzy</td>
  </tr>
</table>

## 模组介绍

《三国杀》模组为《杀戮尖塔 2》加入了一名可选角色。带着 **5 张杀、4 张闪、1 张桃和 1 张酒** 登塔，把不同武将的技能装进同一副牌。庞统可以替诸葛亮布下连环，张角也能借你留在手里的闪引雷。

当前源码包含 **98 张卡牌**（含衍生牌与诅咒）、**9 件遗物**（含初始遗物及其升级版）和 **2 个可选事件**。支持简体中文和英语，联机模式仍在测试中。

### 第一局，先学会留牌

初始遗物改变了抽牌和弃牌规则。首回合通常抽 **6** 张牌，之后每回合抽 **2** 张。回合结束时可以保留 **4** 张手牌，超出上限才需要选择弃牌。剩余格挡也会保留到下回合。

敌人准备进攻时，留在手里的「闪」会在你即将受伤时自动打出，抵消这次伤害。敌人只打算强化自己？这时可以用 **雷击** 消耗一张「闪」，对同一目标连续造成三次属性伤害。

### 三种值得一试的搭配

| 搭配                                     | 出牌思路                                                                                                                                                                             |
| ---------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **庞统 · 连环 ＋ 诸葛亮 · 火计** | 先让敌人进入连环状态，再放火。属性伤害穿透格挡后，会传给其他连环目标并解除连环。「火计」在本场战斗中越打越强。                                                                       |
| **魏延 · 狂骨 ＋ 诸葛连弩**       | 攒好「杀」再开「狂骨」，生命值会降到 1。本回合每打出一张「杀」或「火杀」，都能回血、抽牌、获得能量和临时力量。连弩还会额外返还 1 点能量。                                            |
| **古老牙齿 ＋ 酒**                 | 保留初始牌「酒」，让古老牙齿将它变为魔曹植的「黍离」。一张「黍离」可生成 3 张「愁醴」，升级后生成 4 张。每张都能回复 1 点生命、抽 1 张牌，并使本回合下一张攻击牌对敌人造成双倍伤害。 |

### 塔中奇遇

在模组设置中打开 **启用三国杀事件**（默认关闭），就有机会遇到以下事件。

- **元宝树**　第一枚元宝值 20 金币，最高处那枚值 200 金币。每多摘一次，染上「贪婪」的风险也随之升高。
- **初入三国杀**　子龙将军带着充值面板来了。花 50 金币换一张随机普通牌，还是回 10 点生命，带着「嫉妒」离开？

### 安装

**Steam 创意工坊**　订阅 [BaseLib][base-steam] 和 [ThreeKingdoms Mod][mod-steam]，等待下载完成后启动游戏。在模组列表中确认两者均已启用，开始新游戏时选择「三国杀」。

<details>
<summary><strong>手动安装 · GitHub Releases</strong></summary>

1. 下载 [模组发布包][mod-release] 和 [BaseLib][base-release]。当前源码要求 BaseLib **3.2.1 或更高版本**。
2. 在 Steam 库中右键《杀戮尖塔 2》，选择「管理 → 浏览本地文件」。在游戏目录下找到或新建 `mods` 文件夹。
3. 分别解压两个发布包，确认 `BaseLib` 和 `Three_Kingdoms` 是 `mods` 下的同级文件夹。启动游戏并启用两个模组。

</details>

遇到问题或有新的武将技能想法，欢迎[提交反馈][issues]。报告错误时请附上游戏版本、模组版本、单人或联机模式，以及触发问题的步骤。

---

## English

**Three Kingdoms** brings the card game *Sanguosha* to *Slay the Spire 2* as a new playable character. Start with **5 Slashes, 4 Dodges, 1 Peach, and 1 Wine**, then draft skills from across the Three Kingdoms into a single deck. Have Pang Tong set the trap, Zhuge Liang light the fire, and Zhang Jiao turn your last line of defense into a lightning strike.

The current source includes **98 cards** (including tokens and Curses), **9 relics** (including the starter relic and its upgrade), and **2 optional events**. English and Simplified Chinese are supported. Multiplayer is still in testing.

### Your first run

Your starter relic changes the rhythm of combat. You normally draw **6 cards** on turn one and **2** each turn after that. At the end of your turn, keep up to **4 cards** of your choice and carry your remaining Block into the next turn.

Check enemy intents before spending your last **Dodge**. Keep it in hand and it plays automatically to prevent incoming damage. If the enemy is busy buffing, use **Thunder Strike** to Exhaust that Dodge and deal Elemental Damage to one target three times.

### Three combinations to try

| Pairing                           | How to play it                                                                                                                                                                                                                                                                                    |
| --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Chain + Fire Stratagem**  | Use Pang Tong’s **Chain** to link your enemies, then set them ablaze with Zhuge Liang’s **Fire Stratagem**. Unblocked Elemental Damage spreads to the other Chained enemies and breaks the links. Fire Stratagem grows stronger each time you play it this combat.                  |
| **Frenzy + Zhuge Crossbow** | Stockpile Slashes before using Wei Yan’s **Frenzy**. It drops you to 1 HP. For the rest of the turn, each Slash or Fire Slash heals you, draws a card, and grants Energy and temporary Strength. The Crossbow refunds an extra 1 Energy each time.                                         |
| **Archaic Tooth + Wine**    | Keep Wine in your deck so Archaic Tooth can transform it into Cao Zhi’s **Millet Among the Ruins**. It adds 3 copies of **Wine of Sorrow** to your hand, or 4 when upgraded. Each copy heals 1 HP, draws 1 card, and doubles the damage your next Attack deals to enemies this turn. |

### Encounters

Turn on **Enable Three Kingdoms Events** in the mod settings to find these encounters. The option is off by default.

- **The Ingot Tree** — The lowest branch holds 20 Gold. The highest holds 200. With each ingot you pick, the odds of getting the **Greed** Curse climb higher.
- **First Steps into Sanguosha** — General Zhao Yun greets you with a top-up screen. Spend 50 Gold on a random Common card, or heal 10 HP and walk away with **Envy**?

### Installation

**Steam Workshop** — Subscribe to [BaseLib][base-steam] and [ThreeKingdoms Mod][mod-steam]. Once both downloads finish, launch the game, check that both mods are enabled, and choose **Three Kingdoms** for your next run.

<details>
<summary><strong>Manual installation · GitHub Releases</strong></summary>

1. Download the [mod release][mod-release] and [BaseLib][base-release]. The current source requires BaseLib **3.2.1 or later**.
2. In your Steam library, right-click *Slay the Spire 2* and choose **Manage → Browse local files**. Open the `mods` folder in the game directory, or create it if needed.
3. Extract both packages so that `BaseLib` and `Three_Kingdoms` sit side by side inside `mods`. Launch the game and enable both mods.

</details>

Have a skill idea or found a bug? [Open an issue][issues]. For bugs, include the game and mod versions, whether you were playing solo or in multiplayer, and the steps to reproduce the problem.

[mod-steam]: https://steamcommunity.com/sharedfiles/filedetails/?id=3747628181
[base-steam]: https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127
[mod-release]: https://github.com/Sherlock-ccf/Slay-the-Spire-2-Three-Kingdoms-Mod/releases
[base-release]: https://github.com/Alchyr/BaseLib-StS2/releases
[issues]: https://github.com/Sherlock-ccf/Slay-the-Spire-2-Three-Kingdoms-Mod/issues
