# 01 · Unity 实现框架说明

> 目标：一套可跑的四人麻将核心 + 可替换的玩法配置 + 服务端权威网络层。
> 版本：**团结引擎 1.6.8+（基于 Unity 2022 LTS）**；兼容 Unity 2022.3。为什么不用 Unity 6、抖音侧版本基线，见 `Docs/03_技术选型与版本基线.md`。

## 一、分层

```
┌──────────────────────────────────────────────┐
│ View 层    TileView / HandView / 大厅&对局 UI   │  ← 只做表现，不做规则
├──────────────────────────────────────────────┤
│ 桥接层     MatchController（胶水，见 02 文档）  │  ← 把状态机的回调翻译成动画/音效
├──────────────────────────────────────────────┤
│ Core 层    MahjongMatch / Rules / TileWall    │  ← 纯 C#，可单测，无 UnityEngine
├──────────────────────────────────────────────┤
│ 配置层     RuleConfig / RuleSetAsset          │  ← 换玩法不改代码
├──────────────────────────────────────────────┤
│ 网络层     ITransport / LocalTransport        │  ← 单机与联网同一接口
└──────────────────────────────────────────────┘
```

**铁律**：View 层不得出现「胡不胡」「能不能碰」的判断；所有判定归 Core / 服务端。
这样做的直接收益是：改 UI 不会改坏规则，做单机 Demo 与联网只换 Transport。

## 二、一局的生命周期

```
Start(seed, dealer)
  └─ Deal            庄 14 张 / 闲 13 张（逐张发，便于做发牌动画）
  └─ Exchange        换三张（可选）
  └─ Dingque         定缺（可选，四家都定完才开打）
  └─ Discard         当前座位出牌（Timer 15s，超时托管）
       ├─ 有人可胡   → Claim（12s，胡 > 杠 > 碰）
       ├─ 有人可碰杠 → Claim
       └─ 无人响应   → NextTurn → DrawFor
  └─ Draw            摸牌（杠后走 DrawFromTail）
  └─ Hu              算番 → Settle
  └─ Settle          结算 / 流局（墙摸完）
```

状态机在 `MahjongMatch` 里，对外只有事件：

```csharp
match.StateChanged   += (from, to) => view.OnState(to);
match.TileDrawn      += (seat, id) => view.PlayDraw(seat, id);
match.TileDiscarded  += (seat, id) => view.PlayDiscard(seat, id);
match.HuDeclared     += (seat, fans) => view.PlayHu(seat, fans);
match.Settled        += () => view.ShowSettle(match.Scores);
```

## 三、四套玩法怎么切

| 玩法 | AllowChi | NeedDingque | Laizi | MultiHu | 说明 |
|---|---|---|---|---|---|
| 血战到底 | false | true | 0 | false | 胡一次即「毕业」，其余三家继续打到剩一家 |
| 血流成河 | false | true | 0 | true | 可多次胡，直到牌墙摸完 |
| 红中血流 | false | true | 6 | true | 红中当癞子，共 6 张 |
| 换三张 | false | true | 0 | false | 开局定缺前先换三张同花色 |

切玩法只需要换 `RuleSetAsset`，代码里没有任何 `if (玩法 == xxx)`。

## 四、核心算法要点

- **胡牌**：先枚举将牌（`hand[p] -= 2`），再对剩余做 `Split`（刻子优先、顺子其次）；七对与十三幺独立判定，避免被 `Split` 吞掉。
- **听牌**：13 张基础上对 34 种牌逐一 `+1` 再 `CanHu`，34 次判定 < 1ms。
- **剩余张数**：`4 - 自己持有 - 已现（牌河 + 副露）`，注意**不要**把别人的手牌算进去。
- **向听**：`8 - 2×面子 - 搭子 - 将`，DFS 枚举并剪枝（`面子+搭子 ≤ 4`）；七对用 `6 - 对子数` 取更小值。
- **AI 出牌**：对每张候选牌试删 → 算向听 → 加「安全度（已现张数）」与「牌效率（剩余张数）」权重，取最小分。三档难度只调权重，不调规则。

## 五、表现层要点

1. **牌面用图集**：34 张 + 牌背打成一个 2048×2048 Atlas，Draw Call 2 个；`TileView` 只换 `sprite`，不换材质。
2. **手牌布局**：`HandView` 自己算步进（`overlap < tileWidth` 即重叠），不用 `HorizontalLayoutGroup`，避免每帧 Rebuild。
3. **摸牌抬起**：摸到的牌单独放在最右侧并间隔 `drawnGap`，点选时上抬 22px（`TileView.ToggleSelected`）。
4. **出牌动画**：手牌 → 牌河，建议 0.18s 缩放 + 位移，落桌瞬间播音效 + 轻微震动（`PlatformSdk.Vibrate`）。
5. **横竖屏**：对局默认 16:9 横屏；竖屏时手牌区改为底部两行、牌河居中，UI 用 `CanvasScaler` 的 Match 0.5 过渡。

## 六、网络与反作弊

- 客户端**不生成**牌墙 seed，只接收服务端 `FrameState`。
- 别人的手牌只下发**张数**（`SeatView.TileCount`），不下发牌面，从协议层杜绝透视。
- 所有操作带 `Seq`，服务端幂等；出牌校验「是否在该座位手牌内」。
- 断线重连：一帧全量 `FrameState` 即可恢复（含 `Timer` 剩余秒数）。
- 结算由服务端下发，客户端只播动画，避免改包刷分。

## 七、抖音小游戏注意

| 项 | 做法 |
|---|---|
| 包体 | 首包 ≤ 20MB，牌面/音效走 CDN 分包 |
| 登录 | `TT.InitSDK` → 静默登录拿 openid，不弹授权 |
| 变现 | 激励视频只放「复活/加倍/开箱」，不打断对局 |
| 分享 | 结算页「晒战绩」生成带二维码的图，`TT.ShareAppMessage` |
| 性能 | 关实时阴影、关 HDR、牌面 ASTC 6×6；目标 30fps 稳定 |
| 审核 | 无真金交易、无抽奖概率不公示；「麻将」类目需版号/备案，上线前确认资质 |

## 八、工期建议（单人）

| 阶段 | 内容 | 人日 |
|---|---|---|
| P0 | Core 规则 + 单机对局跑通（本仓库已给） | 3 |
| P1 | 大厅/对局/结算 UI 接图 + 动画 | 5 |
| P2 | 服务端（房间/出牌/结算）+ 断线重连 | 5 |
| P3 | 抖音 SDK 接入 + 分包 + 审核素材 | 3 |
| P4 | 段位/任务/商城（可选） | 5 |

## 九、下一步可直接做的事

1. 打开 `Assets/Mahjong/README.md` 按 10 分钟接入步骤建工程。
2. 用 `Docs/02_接入示例.md` 的 `MatchController` 把状态机接到 UI。
3. 把 `Art/Tiles` 打成 Atlas，先跑通「发牌 → 出牌 → 胡 → 结算」一条链路，再补吃碰杠的动画分支。
