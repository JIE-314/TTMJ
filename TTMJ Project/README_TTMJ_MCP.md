# TTMJ Project · 接入说明（资源 + Unity MCP）

工程版本：2022.3.62t18（Tuanjie 1.11.1）
最后更新：2026-11-19

## 1. 已接入的内容

| 内容 | 位置 | 说明 |
|---|---|---|
| 麻将工程代码与美术 | `Assets/Mahjong` | 74 个文件，21 个 C# 脚本（Art / Config / Scripts / README.md） |
| DOTween 1.3.045 | `Assets/Plugins/DOTween` | 免费版，已执行 Setup，生成 `Assets/Resources/DOTweenSettings.asset` |
| MCP for Unity 10.3.0 | `Packages/com.coplaydev.unity-mcp` | 嵌入式包（随工程走，换机器不用重装） |

原始素材来源：`C:\Users\Administrator\Desktop\TTMJ\Assets\Mahjong`

## 2. 为通过编译做的两处修正

1. `Assets/Mahjong/Scripts/View/TileAnimator.cs`
   - 原文件里有一个静态工具类 `Ease`，与 DOTween 的 `DG.Tweening.Ease` 枚举重名，导致
     `TileTween.cs` 报 CS0721 / CS1736。已把该类改名为 `EaseUtil`，并同步更新本文件内 4 处调用。
2. `Assets/Mahjong/Scripts/Net/MahjongProtocol.cs`
   - `OpCode` 枚举缺少 `Draw`，但 `LocalTransport` 里用到了 `OpCode.Draw`（CS0117）。已补 `Draw = 12`。

> 这两处是原工程自身的问题，与导入过程无关。改完后 Console 0 error（仅剩 `TileAnimator.defaultDuration` 未使用字段的警告，可忽略）。

## 3. Unity MCP 配置

- **服务端**：MCP for Unity 内置 Python 服务，HTTP 地址 `http://127.0.0.1:8080/mcp`
- **运行时**：
  - Python 3.14.2 → `D:\TTMJ_DevEnv\Python314`
  - uv / uvx 0.13.9 → `D:\TTMJ_DevEnv\Python314\Scripts`
  - 已加入用户 PATH；PyPI 走清华镜像（用户环境变量 `UV_DEFAULT_INDEX`）
- **已验证**：
  - 编辑器内 `Session Active (TTMJ Project)`
  - MCP 调用 `refresh_unity` 返回 success
  - `read_console` 返回 0 条 error
- **已自动写入的客户端**：
  - OpenCode：`C:\Users\Administrator\.config\opencode\opencode.json`（`mcp.unityMCP`，remote HTTP）
  - CodeBuddy CLI：`C:\Users\Administrator\.codebuddy.json`（`mcpServers.unityMCP`，http）

## 4. 日常使用

1. 打开工程后，按 `Ctrl+Shift+M` 打开 **MCP for Unity** 窗口。
2. `Connect` 页确认 `Session Active`；若不是，点 **Start Server**。
3. 在支持 MCP 的客户端里直接下指令，例如：
   - “读取 Unity Console 的报错”
   - “在 SampleScene 建一个 1080x1920 的 Canvas，加一个 Image”
   - “给 Assets/Mahjong/Scripts 里的脚本做一次编译检查”
4. 关掉编辑器后本地服务会停止；下次开工程需要重新 Start Server
   （Advanced 页可勾选 *Auto-Start Server on Editor Load* 让它自动起）。
5. 若 8080 被占用，插件会自动换端口，记得把客户端配置里的 url 同步改掉。

## 5. 备查

- 编辑器日志：`C:\Users\Administrator\AppData\Local\Tuanjie\Editor\Editor.log`
- MCP 包源码备份：`D:\TTMJ_DevEnv\UnityMCP\src\unity-mcp-main`
- 安装包目录：`D:\TTMJ_开发环境\安装包`
