# TTMJ · 国潮麻将（抖音小游戏）

四人对战麻将的完整制作方案：竞品拆解 → 技术选型 → 工程规范 → 表现层 → 网络 → 性能 → 发行 → 排期，
外加一套**已通过自检的 Unity 核心代码**与**可点击的界面原型**。

## 先看什么

| 顺序 | 文件 | 内容 |
|---|---|---|
| 1 | `麻将游戏界面原型与说明.html` | 双击用浏览器打开。23 个可点页面 + 14 个白板页，左边原型右边说明 |
| 2 | `00_竞品调研.md` | 抖音上 5 类麻将做法，哪些抄、哪些不抄 |
| 3 | `01_Unity框架说明.md` | 分层、生命周期、四套玩法怎么切 |
| 4 | `Docs/03_技术选型与版本基线.md` | **团结引擎 vs Unity 2022 vs Unity 6，抖音侧版本基线** |
| 5 | `Docs/10_插件选型与接入清单.md` | **DOTween 怎么用/怎么不踩坑，插件该不该引** |
| 6 | `Docs/04_工程结构与代码规范.md` | asmdef、命名、导入规则、CI、评审清单 |
| 7 | `Docs/05_表现层与手感方案.md` | 场景层级、坐标表、DOTween 动画时序、音效震动、验收红线 |
| 8 | `Docs/06_网络与服务端方案.md` | 拓扑、协议、时序、重连、反作弊、成本与压测 |
| 9 | `Docs/07_性能预算与优化.md` | 机型分档、每帧预算、资源预算、常见坑 |
| 10 | `Docs/08_抖音发行与合规.md` | TTSDK/新包体、分包、审核资质、变现、上线清单 |
| 11 | `Docs/09_测试验收与排期.md` | 用例表、自动化、DoD、10 周排期、风险 |
| 12 | `Docs/02_接入示例.md` | `MatchController` 胶水层，照抄即可跑 |

## 目录

```
TTMJ/
├─ 麻将游戏界面原型与说明.html   主交付：可点击原型 + 说明
├─ 00_竞品调研.md / 01_Unity框架说明.md
├─ Docs/
│  ├─ 02~10_*.md              接入示例 / 技术选型 / 工程规范 / 表现层(DOTween) / 网络 / 性能 / 发行 / 排期 / 插件清单
│  ├─ build/                    原型分片源文件 + 构建脚本
│  └─ preview/                  预览截图
└─ TTMJ Project/                团结引擎 2022.3 工程（用 Unity Hub 打开这个目录）
   ├─ Assets/Mahjong/
   │  ├─ Scripts/{Core,Config,AI,Net,View,Services}
   │  ├─ Art/{Tiles,UI,Refs}
   │  └─ README.md              10 分钟接入步骤
   ├─ Packages/                 manifest.json + 本地嵌入式包
   └─ ProjectSettings/
```

> **仓库说明**
> - `TTMJ Project/Packages/com.bytedance.starksdk/`（字节 TTSDK v6.9.7，含 `ttsdk.dll`）属私有授权代码，**未随仓库分发**。clone 后按[官方接入文档](https://developer.open-douyin.com/docs/resource/zh-CN/mini-game/develop/guide/game-engine/rd-to-SCgame/unity-game-access/sc_stark_sdk)装回即可编译。
> - `Builds/`、`Library/`、`Temp/`、`Logs/`、`.codely-cli/` 等生成物不入库。
> - `Assets/`、`Packages/`、`ProjectSettings/` 在仓库根目录**不存在**，那是早期方案脚手架，已被 `TTMJ Project/` 完整覆盖。

## 代码自检

Core 层是纯 C#，可脱离 Unity 直接跑（本机已用 .NET 9 验证）：

```powershell
cd "TTMJ Project"   # 或用 Unity Hub 直接打开该目录
dotnet run
# 15/15 通过：标准胡 / 七对 / 十三幺 / 单钓 / 向听 / 清一色 / 癞子胡 / 癞子七对 /
# 癞子听牌 / 自摸守恒 / 封顶 / 点炮独付 / 整局推进 / 回放记录
```

## 重建原型

```powershell
cd Docs/build
python build_html.py     # 组装到根目录 HTML
python extract.py        # 抽出 JS 到 _check.js，便于 node --check
```

## 当前状态

- ✅ 竞品调研、34 张牌面 + 10 张 UI 素材（6 张透明）、可点击原型、14 个白板页
- ✅ Core 规则 / 状态机 / AI / 癞子 / 算分 / 回放，15 项自检全过
- ✅ 动画栈已切 DOTween（`TileTween` + `BootService`），`TileAnimator` 保留为无插件降级
- ⚠️ View 层未在 Unity 内编译（本机无 Unity），首次导入可能需要小修
- ⚠️ 换三张只做校验、吃未实现、血战多人胡叠加结算未做
- ⛔ 版号是上线硬门槛，未取得前不建议量产美术与买量
