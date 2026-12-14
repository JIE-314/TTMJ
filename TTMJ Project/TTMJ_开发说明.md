# 国潮麻将 TTMJ · 完整单机版说明

> 工程：`D:\UnityPro\TTMJ Project`  
> 引擎：团结引擎 2022.3.62t18（Tuanjie 1.11.1）  
> 交付包：`Builds\TTMJ.exe`（Windows x64，产品名「国潮麻将」）

## 一、交付物与启动

1. 双击 `Builds\TTMJ.exe` 启动。
2. 启动页自动进入大厅；也可以按 `Enter` 或点击启动徽章进入。
3. 大厅选择四种玩法之一，点「进入牌桌」开局。
4. 牌桌结算后可选「再来一局」，或按 `Esc` / 点「返回大厅」。

打包文件不要拆开：`TTMJ.exe` 与 `TTMJ_Data` 必须放在同一目录。

## 二、三场景流程

| 场景 | 作用 | 关键内容 |
| --- | --- | --- |
| `Assets/Scenes/Splash.unity` | 启动页 | 徽章缩放/呼吸、金色粒子、自动跳转大厅 |
| `Assets/Scenes/Lobby.unity` | 大厅 | 国潮山月背景、四张玩法卡、规则说明、设置、本机战绩 |
| `Assets/Scenes/Main.unity` | 牌桌 | 自动开局、四家座位、手牌/牌河/副露、碰杠胡操作条、结算 |

Build Settings 顺序固定为 `Splash → Lobby → Main`。旧版程序化场景保留为 `Assets/Scenes/Main_Procedural.unity`，不参与构建。

## 三、四种玩法

| 模式 | 底分 | 出牌/思考 | 定位 |
| --- | --- | --- | --- |
| 血战到底 | 3000 | 15s / 12s | 经典四人、自动定缺、单局血战结算 |
| 极速血战 | 5000 | 8s / 6s | 快节奏、短计时、适合快速试玩 |
| 新手练习 | 1000 | 45s / 30s | 低底分、长思考、轻松上手 |
| 高倍血战 | 10000 | 15s / 12s | 高底分、封顶倍率 500、一把翻盘 |

规则资产在 `Assets/Mahjong/Resources/`：

- `RuleSet_blood.asset`
- `RuleSet_fast.asset`
- `RuleSet_practice.asset`
- `RuleSet_high.asset`

## 四、操作

- **出牌**：点手牌 → 牌抬起选中 → 点右下「出牌 (Space)」或按 `Space`。
- **碰 / 杠 / 胡 / 过**：别家打出可操作牌时，牌桌中央出现操作条；点「过」放弃。
- **托管**：点玩家座位左侧「托管：关 / 开」，AI 代打自己；再点一次取消。
- **重开**：`R`，或右上「重开」。
- **结算快捷键**：`Space` / `Enter` = 再来一局；`Esc` = 返回大厅。
- **定缺**：开局自动取手牌最少的一门，并在桌面提示四家定缺结果。

## 五、已实现的对局链路

- 136 张牌墙洗牌、发牌、自动定缺。
- 摸牌 → 出牌 → 三家 AI 轮转 → 牌河增长 → 余牌递减。
- 碰、明杠、点炮胡、自摸胡；流局兜底。
- 番型与积分展示；单局结算、四家分数、胡牌家/点炮家文案。
- 连续对局：结算「再来一局」生成新 seed、重新定缺、局数递增。
- 本机战绩：已对局、最高分、上一局，写入 `PlayerPrefs`。
- 完整 HUD：局数、余牌、倒计时进度条、四家状态（手牌数/缺门/副露数）、牌河、副露、操作条、Toast。
- 视觉/音效：国潮金边牌桌、牌面高光、按钮动效、粒子环境、胡牌金光/印章、基础音效与音乐开关。
- 两个弹层：规则说明、设置（音乐/音效/操作音效/华丽粒子/重置战绩）。
- 分辨率适配：CanvasScaler 按宽度匹配，1600×900 参考分辨率，16:10 全屏不横向裁切。

> 说明：当前「血战到底」是**单局一胡结算**的简化血战规则；还没有实现一炮多响、多人连续胡、查叫/查花猪等完整血战多赢流程。对局可连续重开，但结算按一局一结。

## 六、代码结构

| 路径 | 作用 |
| --- | --- |
| `Assets/Mahjong/Scripts/Core/MahjongMatch.cs` | 对局状态机：发牌/定缺/摸打/鸣牌/胡/结算 |
| `Assets/Mahjong/Scripts/Core/MahjongTypes.cs` | 牌编码、手牌、副露 |
| `Assets/Mahjong/Scripts/Core/MahjongRules.cs` | 胡牌判定、向听、番型 |
| `Assets/Mahjong/Scripts/Core/TileWall.cs` | 洗牌与牌墙 |
| `Assets/Mahjong/Scripts/AI/MahjongAI.cs` | AI 出牌/碰杠/胡决策 |
| `Assets/Mahjong/Scripts/View/TTMJGameController.cs` | 牌桌总控：输入、回合、HUD、结算、场景跳转 |
| `Assets/Mahjong/Scripts/View/HandView.cs` / `TileView.cs` | 手牌排序、重叠布局、单选抬起、单牌表现 |
| `Assets/Mahjong/Scripts/View/SeatView.cs` / `OpponentHandView.cs` | 四家座位、对手牌背/牌架 |
| `Assets/Mahjong/Scripts/View/ClaimBarView.cs` | 碰/杠/胡/过操作条 |
| `Assets/Mahjong/Scripts/View/ResultPanelView.cs` | 结算面板、印章、分数、按钮命中层 |
| `Assets/Mahjong/Scripts/View/TTMJModeCatalog.cs` | 四模式目录、规则加载、本机战绩 |
| `Assets/Mahjong/Scripts/View/LobbyController.cs` / `ModeCardView.cs` | 大厅、模式卡、规则/设置弹层 |
| `Assets/Mahjong/Scripts/View/SplashController.cs` | 启动页动画与跳转 |
| `Assets/Mahjong/Scripts/View/UIParticleFx.cs` / `VFXHuView.cs` / `UIButtonFX.cs` | 粒子、胡牌特效、按钮反馈 |
| `Assets/Mahjong/Scripts/View/TTMJAudio.cs` | 音乐/音效开关与播放 |
| `Assets/Mahjong/Editor/TTMJDeluxeBuilder.cs` | 一键构建器：九宫格 UI 图、预制体、规则资产、三场景、Windows 包 |

## 七、重新生成 / 打包

团结编辑器菜单：

- `TTMJ/Deluxe/Build All (Assets + Prefabs + Scene)`：重建 UI 图、预制体、规则资产、三场景。
- `TTMJ/Deluxe/Build Windows x64`：输出 `Builds\TTMJ.exe`。

命令行（本机已验证）：

```powershell
$editor='D:\Program Files\Tuanjie\Hub\Editor\2022.3.62t18\Editor\Tuanjie.exe'
$proj='D:\UnityPro\TTMJ Project'
& $editor -batchmode -quit -projectPath $proj `
  -executeMethod TTMJ.Editor.TTMJDeluxeBuilder.BuildAllBatch `
  -logFile "$proj\Build_deluxe.log"
& $editor -batchmode -quit -projectPath $proj `
  -executeMethod TTMJ.Editor.TTMJDeluxeBuilder.BuildWindows `
  -logFile "$proj\Build_windows.log"
```

打包结果：`Build succeeded size=172753667`；构建日志已在交付清理时删除，重新执行上面的命令会重新生成。

## 八、实机验收记录

- 启动 → 大厅：四张玩法卡完整显示，默认选中「血战到底」，金框发光。
- 大厅 → 牌桌：点「进入牌桌」自动发牌、自动定缺；玩家 14 张手牌、三家 13 张牌背/牌架清晰可见。
- 手牌单选抬起 → 「出牌」落河；牌河、余牌、倒计时同步。
- 碰/杠/过操作条出现，按钮可点；AI 会碰/杠/胡。
- 托管可开启并跑完整局；结算面板出现胡牌家、番型、四家分数。
- 结算「再来一局」进入第 2 局；`Space` 同样可重开；`Esc` 返回大厅。
- 规则/设置弹层可开可关；设置项与「重置战绩」可用。
- 16:10 全屏（2560×1600）下标题、左右座位、手牌、按钮不再横向裁切。

运行截图：

- `Assets/Screenshots/ttmj_lobby_final.png`
- `Assets/Screenshots/ttmj_table_final.png`
- `Assets/Screenshots/ttmj_result_final.png`

## 九、已知取舍

- 对手副露不在桌面摆牌，只在座位状态显示「露N」，避免左右/上方副露溢出牌桌。
- 结算面板的「再来一局 / 返回大厅」使用根节点透明命中层，避免面板缩放/描边影响点击。
- 目前是单机 1v3，不含联网、匹配、商城、好友、段位赛季。
- 玩法为单局一胡结算，不含完整血战的多赢连续结算。
- 全屏 `FullScreenWindow`，暂不提供窗口化切换。

## 十、日志与重置

- 运行日志：`C:\Users\<用户名>\AppData\LocalLow\TTMJ\国潮麻将\Player.log`
- 本机战绩键：`TTMJ.Stats.Games`、`TTMJ.Stats.Best`、`TTMJ.Stats.Last`
- Windows 注册表位置：`HKCU\Software\TTMJ\国潮麻将`
- 重置方式：设置弹层「重置战绩」，或删除上述 `TTMJ.Stats.*` 值；`TTMJ.Mode` 可保留当前模式。
