# TTMJ · 麻将游戏框架（团结引擎 1.6.8+ / Unity 2022.3 兼容）

国潮墨玉金风格的四人对战麻将，玩法配置化（血战到底 / 血流成河 / 红中血流 / 换三张），
服务端权威、客户端只做表现，适配抖音小游戏与 Android。

## 目录

```
Assets/Mahjong/
├─ Scripts/
│  ├─ Core/            纯 C# 逻辑，不依赖 UnityEngine，可单测
│  │  ├─ MahjongTypes.cs     牌、副露、手牌（34 计数 + id）
│  │  ├─ TileWall.cs         136 张建墙/洗牌/摸牌/杠后补牌
│  │  ├─ MahjongRules.cs     胡牌、听牌、向听、番型
│  │  ├─ LaiziResolver.cs    癞子（红中）胡判 / 听牌
│  │  ├─ Scoring.cs          倍数相乘、自摸/点炮/杠分/封顶
│  │  ├─ ReplayRecorder.cs   seed + 操作序列录制与回放校验
│  │  ├─ RuleConfig.cs       玩法配置 POCO（含四套预设）
│  │  └─ MahjongMatch.cs     对局状态机（发牌→定缺→摸打→吃碰杠胡→结算）
│  ├─ Config/
│  │  └─ RuleSetAsset.cs     Inspector 可配的 ScriptableObject
│  ├─ AI/
│  │  └─ MahjongAI.cs        出牌/碰杠决策（三档难度）
│  ├─ Net/
│  │  └─ MahjongProtocol.cs  协议帧 + ITransport + 本地单机传输
│  ├─ View/
│  │  ├─ TileView.cs         单张牌（UI Image）+ 牌面图库
│  │  ├─ HandView.cs         手牌排序/重叠/摸牌抬起/点选
│  │  ├─ TableLayout.cs      座位/手牌/牌河坐标的唯一计算源
│  │  ├─ TileTween.cs        DOTween 动画封装（推荐主用，需导入 DOTween）
│  │  ├─ TileAnimator.cs     协程动画（无插件降级方案）
│  │  └─ MatchController.cs  状态机 → UI 的胶水层（可直接跑）
│  └─ Services/
│     ├─ AudioService.cs     音效总线
│     ├─ ObjectPool.cs       零 GC 对象池（牌/牌河/飘字）
│     ├─ BootService.cs      DOTween 初始化 / 帧率 / 常驻
│     └─ PlatformSdk.cs      抖音激励视频/分享/埋点/存档
├─ Art/
│  ├─ Tiles/   34 张牌面 + 牌背（256×352，Pixels Per Unit 100）
│  ├─ UI/      10 张界面素材（6 张已抠透明）
│  └─ Refs/    牌面总览.png
└─ README.md
```

## 接入步骤（10 分钟）

1. Unity Hub 新建 **2D (Built-in 或 URP 均可) / 2022.3 LTS** 工程（抖音发行请用**团结引擎 1.6.8+**），把本仓库的 `Assets/Mahjong` 整个拖入。
2. 导入 **DOTween**（Asset Store 搜 "DOTween (HOTween v2)"，只勾 DOTween 与 Modules；导入后 Tools → Demigiant → DOTween Utility Panel → Setup），把 `BootService` 挂到一个常驻空物体上。
3. `Art/Tiles` 下所有 PNG 的 Inspector 设为 **Sprite (2D and UI)**，Pixels Per Unit = 100，Filter = Bilinear，Compression = None（牌面细节多，压缩会糊）。
4. 新建 `TileSpriteLibrary`（右键 Create → TTMJ → TileSpriteLibrary），把 34 张牌面按 **000 万1 … 033 白板** 的顺序填进 `faces`，`back` 填 `牌背.png`。
5. 新建 `RuleSetAsset`（右键 Create → TTMJ → RuleSet 玩法配置），选 `blood/flow/hong/exchange` 之一填参数。
6. 场景：Canvas(1600×900, Scale With Screen Size) → 一个空物体挂 `MatchController`，把 `HandView`、`TileSpriteLibrary`、`RuleSetAsset` 拖上去即可跑通单机。
7. 动画调用 `TileTween`（DOTween 封装）；不想引插件就改用 `TileAnimator`（协程版），接口含义一致。

> `MatchController` 是示例胶水脚本，可参考 `Docs/02_接入示例.md` 里的代码自己拼，或直接照抄。核心逻辑不依赖它。

## 坐标与牌编码

| 项 | 约定 |
|---|---|
| 牌 code | 0-8 万1-9，9-17 筒1-9，18-26 条1-9，27-33 东 南 西 北 中 发 白 |
| 物理牌 id | `code * 4 + copy`，copy 0..3，共 136 |
| 手牌 | `HandData.Counts[34]` + `TileIds`（真实 id） |
| 副露 | `Meld { Type, Ids, FromSeat }`，杠 4 张 |
| 座位 | 0 自己（底）、1 右、2 对、3 左，逆时针 |
| 牌河 | `Rivers[seat]`，客户端只知道自己与公开信息 |

## 关键规则实现位置

| 规则 | 位置 |
|---|---|
| 胡牌（3n+2 / 七对 / 十三幺） | `HuChecker.CanHu` |
| 听牌 + 剩余张数 | `TingCalculator.GetTing / GetTingWithRemaining` |
| 向听（AI 用） | `TingCalculator.Shanten` |
| 番型（清一色 4 / 一条龙 2 / 大三元 8 / 碰碰胡 2 / 七对 4 / 十三幺 13 …） | `FanCalculator.Calculate` |
| 血战只能胡一次 | `RuleConfig.MultiHu = false` + `MatchState.Hu` 结束本家 |
| 红中 6 张癞子 | `RuleConfig.LaiziCount = 6`（癞子替换逻辑在 `HuChecker` 前置展开，见下） |
| 定缺 | `MahjongMatch.SetDingque / AutoDingque`，缺门牌必须先打 |
| 杠后补牌 | `TileWall.DrawFromTail` + `ClaimGang` |

## 癞子（红中）扩展点

`LaiziCount > 0` 时，摸到红中（code 31）不再当普通牌，而是记为癞子。
推荐做法：在 `CanHu` 前把 `Counts[31]` 取出为 N，对剩下的 13 或 14 张做「缺 N 张」的枚举补全，
补全牌从 0..30 里按听口遍历，命中即胡。不要直接把红中当万能牌塞进 `Split`，会漏七对。

## 网络

- 客户端只发 `NetCommand`（Discard / Peng / Gang / Hu / Pass / Dingque），服务端裁决后广播 `FrameState`。
- 断线重连只要一帧 `FrameState`（`MyHand` + 四家 `Rivers/Melds` + `WallRemaining` + `Timer`）。
- `LocalTransport` 用于离线 Demo，接口与真实长连接一致，替换即可。

## 性能口径

- 手牌排序 14 张：可忽略；`CanHu` 单次 < 20µs，听牌 34 次遍历 < 1ms（中端机）。
- 牌面用 Sprite Atlas 合图（每 34 张 + 牌背打成 1 张 2048×2048），Draw Call 从 15 降到 2。
- 手牌重叠布局由 `HandView` 计算，避免 LayoutGroup 每帧 Rebuild。

## 已知待补

- 吃（Chi）只留了协议位，四川玩法默认关闭；如需江浙玩法在 `MahjongMatch` 里补 `ClaimChi`。
- 换三张只做了合法性校验，交换方向与动画待接。
- 结算分只做了「自摸平分 / 点炮独付」，血战多人胡的叠加待接。
