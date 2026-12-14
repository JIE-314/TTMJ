/* ================= D · 框架白板 / 竞品 ================= */
const bHead = (t, b, lead) => `<h2>${t}<span>${b}</span></h2><div class="lead">${lead}</div>`;
const codeBox = (html) => `<div class="pre">${html}</div>`;

Object.assign(SCREENS, {

assets() {
  const imgs = [
    ['大厅背景', ART.bg, '1080×1920 · 大厅首屏背景'],
    ['桌布纹理', ART.cloth, '1024×1024 · 可平铺 / 九宫'],
    ['3D 牌·红中', ART.tileZhong, '透明底 · Banner / 图标'],
    ['3D 牌·發', ART.tileFa, '透明底 · 宝箱 / 引导'],
    ['牌背', ART.back, '透明底 · 3D 牌背参考'],
    ['胡牌特效', ART.hu, '透明底 · 结算主视觉'],
    ['头像框', ART.frame, '透明底 · 九宫拉伸'],
    ['段位徽章', ART.medal, '透明底 · 段位页'],
    ['结算底板', ART.settle, '3:4 · 九宫面板'],
    ['活动横幅', ART.banner, '16:9 · 活动位']
  ];
  const tiles = ['w1','d1','b1','w5','d5','b5','z1','z5','z6'];
  return bHead('素材与规范', 'Assets', 'AI 生成 + 程序化牌面，全部落在 Assets/Mahjong/Art，按目录分包，可直接进 Addressables。')
  + `<div class="assetgrid">
    ${imgs.map(([n,p,d])=>`<div class="assetcard">
      <div class="sw"><img src="${p}" alt="${n}"></div>
      <div class="meta">${n}<span>${d}</span></div></div>`).join('')}
  </div>`
  + `<div class="fwbox" style="margin-top:12px">
      <h5>程序化牌面 · 34 张 + 牌背（256×352 → 建议 2x 导出）</h5>
      <div class="tilegrid">${tiles.map(c=>tileHTML(c,{w:38})).join('')}</div>
      <ul style="margin-top:8px">
        <li>命名：<b>万_1..9 / 筒_1..9 / 条_1..9 / 字_東南西北中發白 / 牌背</b></li>
        <li>Unity 导入：Sprite(2D and UI) · Pivot 底部中心 · Mesh Type Full Rect · 压缩 ASTC 6×6</li>
        <li>图集：手牌 + 牌河共用一个 2048×2048 SpriteAtlas，DrawCall 压到 1</li>
      </ul>
    </div>`
  + `<div class="fwcols" style="margin-top:12px">
      <div class="fwbox"><h5>目录约定</h5><ul>
        <li>Art/Tiles → 牌面、牌背（图集）</li>
        <li>Art/UI → 背景、面板、特效、图标</li>
        <li>Art/Refs → 参考图、竞品截图（不打包）</li>
        <li>Config → ScriptableObject 配置</li>
      </ul></div>
      <div class="fwbox"><h5>规范</h5><ul>
        <li>面板一律九宫，圆角 16px / 描边 2px</li>
        <li>透明素材留 8px 安全边，避免图集渗色</li>
        <li>文字不进图，全部走 TMP 动态字体</li>
      </ul></div>
    </div>`;
},

fwOverview() {
  return bHead('框架总览', 'Layered Architecture',
    '六层结构：平台层在最外，规则层是纯 C#（不依赖 UnityEngine），可单独跑单元测试与 AI 自对弈。')
  + `<div class="arch">
    ${[['平台层','Platform','抖音 SDK · 登录 · 支付 · 广告 · 埋点 · 录屏'],
       ['网络层','Net','房间服 · 状态同步 · 断线重连 · 反作弊'],
       ['表现层','View','牌面 · 手牌 · 牌河 · 桌台 · HUD · 动画 · 音频'],
       ['应用层','App','对局调度 · 回合计时 · 托管 · 观战'],
       ['规则层','Core','牌墙 · 手牌 · 胡判 · 番型 · 听牌 · 状态机'],
       ['数据层','Data','RuleSet · 番型表 · 场次表 · 存档']]
      .map(([n,en,mods])=>`
      <div class="layer"><div class="lh"><b>${n}</b><span>${en}</span></div>
        <div class="lm">${mods.split(' · ').map(m=>`<span class="mod2">${m}</span>`).join('')}</div></div>
      <div class="arrowdown">↓</div>`).join('')}
  </div>`
  + `<div class="fwbox" style="margin-top:6px"><h5>一局的完整数据流</h5><ul>
      <li><b>输入</b>：点击手牌 → <b>指令</b>{type:Discard, tileId, seq} → 本地预演（0.1s 高亮）</li>
      <li><b>校验</b>：服务端复算手牌合法性 / 是否在操作窗口 → 广播 <b>FrameState</b></li>
      <li><b>表现</b>：状态差量 → 队列播放动画（摸牌 / 打出 / 碰杠 / 胡）→ 收敛到目标状态</li>
    </ul></div>`
  + codeBox(`<span class="cm">// 目录结构（Assets/Mahjong）</span>
Scripts/
 ├─ Core/    Tile.cs  TileWall.cs  HandData.cs  HuChecker.cs
 │          TingCalculator.cs  FanCalculator.cs  MahjongMatch.cs
 ├─ AI/      MahjongAI.cs  Shanten.cs
 ├─ Net/     Protocol.cs  Transport.cs
 ├─ View/    TileView.cs  HandView.cs  TableController.cs
 └─ Services/ AudioService.cs  SaveService.cs  PlatformSdk.cs`);
},

fwData() {
  return bHead('数据与规则层', 'Core',
    'Core 不引用 UnityEngine：同一套规则可在服务端跑、可在编辑器里跑自动对局、也可给 AI 做蒙特卡洛。')
  + `<div class="fwcols">
    <div class="fwbox"><h5>牌编码（34 种 · 每种 4 张）</h5><ul>
      <li><b>0–8</b> 万 1–9　<b>9–17</b> 筒 1–9　<b>18–26</b> 条 1–9</li>
      <li><b>27–33</b> 东南西北中发白</li>
      <li>物理牌 = Code + Copy(0..3) → 全副 136 张</li>
      <li>花牌 / 癞子单独字段，不占基础编码</li>
    </ul></div>
    <div class="fwbox"><h5>RuleSet（ScriptableObject）</h5><ul>
      <li>玩法：血战到底 / 血流成河 / 红中血流 / 换三张 / 推倒胡</li>
      <li>开关：吃 · 定缺 · 换三张 · 癞子数 · 可多次胡</li>
      <li>经济：底分 · 封顶 · 服务费 · 血流退税</li>
      <li>时间：出牌 15s · 操作 12s · 托管阈值</li>
    </ul></div>
  </div>`
  + codeBox(`<span class="cm">// Tile.cs —— 纯结构体，序列化只有 1 字节</span>
<span class="kw">public readonly struct</span> <span class="ty">Tile</span> {
    <span class="kw">public readonly byte</span> Code;   <span class="cm">// 0..33</span>
    <span class="kw">public readonly byte</span> Copy;   <span class="cm">// 0..3</span>

    <span class="kw">public</span> Tile(byte code, byte copy) { Code = code; Copy = copy; }
    <span class="kw">public int</span> Suit  =&gt; Code / 9;          <span class="cm">// 0万 1筒 2条 3字</span>
    <span class="kw">public int</span> Rank  =&gt; Code % 9 + 1;
    <span class="kw">public bool</span> IsHonor =&gt; Code &gt;= 27;
    <span class="kw">public int</span> Id =&gt; Code * 4 + Copy;     <span class="cm">// 0..135 唯一</span>
}`)
  + codeBox(`<span class="cm">// TileWall.cs —— 洗牌只在服务端做，客户端只收结果</span>
<span class="kw">public void</span> Shuffle(<span class="kw">int</span> seed) {
    <span class="kw">var</span> rng = <span class="kw">new</span> Random(seed);
    <span class="kw">for</span> (<span class="kw">int</span> i = _ids.Length - 1; i &gt; 0; i--) {
        <span class="kw">int</span> j = rng.Next(i + 1);
        (_ids[i], _ids[j]) = (_ids[j], _ids[i]);
    }
    _cursor = 0;
}`);
},

fwHu() {
  return bHead('胡牌与听牌', 'Algorithm',
    '核心只有两个函数：CanHu 判断 3n+2，GetTing 遍历 34 张。复杂度 O(34×n²)，一局几百次调用，手机上无压力。')
  + codeBox(`<span class="cm">// 手牌用计数数组表示：hand[34] = 该牌的张数（含副露则先补成完整面子）</span>
<span class="kw">public static bool</span> CanHu(byte[] hand) {
    <span class="kw">if</span> (IsSevenPairs(hand) || IsThirteenOrphans(hand)) <span class="kw">return true</span>;
    <span class="kw">for</span> (<span class="kw">int</span> p = 0; p &lt; 34; p++) {          <span class="cm">// ① 枚举将牌</span>
        <span class="kw">if</span> (hand[p] &lt; 2) <span class="kw">continue</span>;
        hand[p] -= 2;
        <span class="kw">bool</span> ok = Split(hand, 0);           <span class="cm">// ② 拆剩下的 3n</span>
        hand[p] += 2;
        <span class="kw">if</span> (ok) <span class="kw">return true</span>;
    }
    <span class="kw">return false</span>;
}

<span class="kw">static bool</span> Split(byte[] h, <span class="kw">int</span> s) {
    <span class="kw">while</span> (s &lt; 34 &amp;&amp; h[s] == 0) s++;
    <span class="kw">if</span> (s == 34) <span class="kw">return true</span>;             <span class="cm">// 全部拆完</span>
    <span class="kw">if</span> (h[s] &gt;= 3) {                      <span class="cm">// 刻子</span>
        h[s] -= 3;
        <span class="kw">bool</span> ok = Split(h, s); h[s] += 3;
        <span class="kw">if</span> (ok) <span class="kw">return true</span>;
    }
    <span class="kw">if</span> (s &lt; 27 &amp;&amp; s % 9 &lt;= 6 &amp;&amp; h[s+1] &gt; 0 &amp;&amp; h[s+2] &gt; 0) {  <span class="cm">// 顺子</span>
        h[s]--; h[s+1]--; h[s+2]--;
        <span class="kw">bool</span> ok = Split(h, s);
        h[s]++; h[s+1]++; h[s+2]++;
        <span class="kw">if</span> (ok) <span class="kw">return true</span>;
    }
    <span class="kw">return false</span>;
}`)
  + `<div class="fwcols">
    <div class="fwbox"><h5>听牌计算（含剩余张数）</h5><ul>
      <li>对手牌 13 张逐一 +1 试胡 → 得到听口</li>
      <li>剩余 = 4 − 自己手牌 − 已现牌（牌河 / 副露）</li>
      <li>结果缓存：手牌变化才重算，其余帧零开销</li>
      <li>听牌助手同时输出「改良牌」与「危险度」</li>
    </ul></div>
    <div class="fwbox"><h5>向听数（给 AI 用）</h5><ul>
      <li>标准型：<b>shanten = 8 − 2×面子 − 搭子 − 将</b></li>
      <li>七对型：6 − 对子数；十三幺单独算</li>
      <li>用 34×4 的查表法可把单次计算压到 &lt; 20μs</li>
      <li>AI = 最小向听 + 有效牌数 + 安全度加权</li>
    </ul></div>
  </div>`
  + codeBox(`<span class="cm">// TingCalculator.cs</span>
<span class="kw">public</span> List&lt;<span class="kw">int</span>&gt; GetTing(byte[] hand13) {
    <span class="kw">var</span> outs = <span class="kw">new</span> List&lt;<span class="kw">int</span>&gt;();
    <span class="kw">for</span> (<span class="kw">int</span> c = 0; c &lt; 34; c++) {
        <span class="kw">if</span> (hand13[c] &gt;= 4) <span class="kw">continue</span>;
        hand13[c]++;
        <span class="kw">if</span> HuChecker.CanHu(hand13) outs.Add(c);
        hand13[c]--;
    }
    <span class="kw">return</span> outs;   <span class="cm">// 再做「剩余张数」过滤，避免空听</span>
}`);
},

fwFsm() {
  return bHead('对局状态机', 'Match Flow',
    '一局 = 一条单向主链 + 若干可打断的操作窗口。所有状态迁移都集中在 MahjongMatch，View 只监听事件。')
  + `<div class="steps">
    <div class="step"><b>Init</b> 建局：读 RuleSet、定庄（骰子）、生成牌墙（服务端种子）</div>
    <div class="step"><b>Deal</b> 发牌：庄 14 张、闲 13 张，逆时针；同时下发自己的手牌与牌墙余量</div>
    <div class="step"><b>Exchange</b> 换三张：选 3 张同花色 → 按逆/顺时针交换（可开关）</div>
    <div class="step"><b>Dingque</b> 定缺：选一门，缺牌未打完不能胡</div>
    <div class="step"><b>Draw / Discard</b> 摸打循环：15s 操作窗口，超时 → 托管自动出牌</div>
    <div class="step"><b>Claim</b> 操作窗口：吃 / 碰 / 杠 / 胡 / 过，按优先级仲裁（胡 &gt; 碰杠 &gt; 吃），多人抢胡取座位顺序</div>
    <div class="step"><b>Hu</b> 胡牌结算：番型 → 倍数 → 即时结算；血流继续摸打，血战转为观战</div>
    <div class="step"><b>Settle</b> 终局：查大叫、退税、算总分，写战绩并生成分享图</div>
  </div>`
  + codeBox(`<span class="kw">public enum</span> <span class="ty">MatchState</span> { Init, Deal, Exchange, Dingque, Draw, Discard, Claim, Hu, Settle, End }

<span class="kw">public void</span> Tick(<span class="kw">float</span> dt) {
    <span class="kw">switch</span> (_state) {
        <span class="kw">case</span> MatchState.Draw:
            <span class="cm">// 牌墙空 → 流局；否则给当前座位发一张</span>
            <span class="kw">if</span> (Wall.IsEmpty) { Enter(MatchState.Settle); <span class="kw">break</span>; }
            DrawTo(Seat.Current); Enter(MatchState.Discard);
            <span class="kw">break</span>;
        <span class="kw">case</span> MatchState.Claim:
            _claimTimer += dt;
            <span class="kw">if</span> (_claimTimer &gt; Rule.ClaimSeconds) ResolveClaim(<span class="kw">true</span>);
            <span class="kw">break</span>;
    }
}`);
},

fwView() {
  return bHead('表现层与动画', 'View / Unity',
    '2D 俯视 + 3D 牌是主流做法：桌面与手牌用 UI 保证清晰度，牌用轻 3D 模型或高精度 Sprite 做出厚度与光影。')
  + `<div class="fwcols">
    <div class="fwbox"><h5>场景层级</h5><ul>
      <li>Main Camera（正交 / FOV 30）</li>
      <li>TableRoot：桌面、牌墙、四家座位锚点</li>
      <li>SeatRoot ×4：HandPoint / RiverPoint / MeldPoint</li>
      <li>UIRoot（Canvas Screen Space-Camera）</li>
    </ul></div>
    <div class="fwbox"><h5>动画参数（实测手感）</h5><ul>
      <li>发牌 0.28s / 张，交错 0.04s，Ease Out Cubic</li>
      <li>摸牌 0.18s，手牌让位 0.12s</li>
      <li>出牌 0.22s 抛弧线，落桌 0.06s 回弹</li>
      <li>碰杠 0.35s 三张归位 + 轻震屏</li>
      <li>胡牌 0.6s：镜头推近 + 金光 + 印章落下</li>
    </ul></div>
  </div>`
  + codeBox(`<span class="cm">// TileView.cs —— 一张牌的视图，对象池复用</span>
<span class="kw">public class</span> <span class="ty">TileView</span> : MonoBehaviour {
    [SerializeField] SpriteRenderer _face;      <span class="cm">// 正面</span>
    [SerializeField] SpriteRenderer _back;      <span class="cm">// 牌背</span>
    [SerializeField] BoxCollider _hit;

    <span class="kw">public int</span> TileId { <span class="kw">get</span>; <span class="kw">private set</span>; }
    <span class="kw">public void</span> Bind(<span class="kw">int</span> tileId, Sprite face, <span class="kw">bool</span> faceUp) { ... }

    <span class="kw">public</span> IEnumerator MoveTo(Vector3 pos, <span class="kw">float</span> dur, <span class="kw">float</span> arc) {
        <span class="kw">var</span> from = transform.position; <span class="kw">float</span> t = 0;
        <span class="kw">while</span> (t &lt; dur) {
            t += Time.deltaTime;
            <span class="kw">float</span> k = Mathf.Clamp01(t / dur);
            transform.position = Vector3.Lerp(from, pos, k)
                + Vector3.up * Mathf.Sin(k * Mathf.PI) * arc;
            <span class="kw">yield return null</span>;
        }
        transform.position = pos;
    }
}`)
  + `<div class="fwbox"><h5>2D 与 3D 选型</h5><ul>
      <li><b>2D Sprite</b>：包体小、清晰、适配好 → 首选（本项目原型即此方案）</li>
      <li><b>轻 3D</b>：一张牌 4 面 + 圆角，单张 &lt; 200 三角面，适合做“可旋转看桌”的沉浸版</li>
      <li>混合：牌面用 Sprite 贴到 3D 面上，兼顾清晰与厚度</li>
    </ul></div>`;
},

fwNet() {
  return bHead('网络与反作弊', 'Net',
    '麻将不需要帧同步：回合制 + 状态同步即可，服务端权威、客户端只做表现与预测。')
  + `<div class="fwcols">
    <div class="fwbox"><h5>同步模型</h5><ul>
      <li>服务端持有完整牌墙与四家手牌</li>
      <li>客户端只下发 <b>自己的手牌 + 公共牌河 + 副露</b></li>
      <li>每步一个 <b>FrameState</b> 快照 + 增量事件</li>
      <li>断线重连：拉最新快照，播放「补帧」动画</li>
    </ul></div>
    <div class="fwbox"><h5>反作弊要点</h5><ul>
      <li>洗牌只在服务端，客户端永远不知道牌墙顺序</li>
      <li>胡 / 碰 / 杠在服务端复算，客户端结果只做提示</li>
      <li>操作窗口带服务端时间戳，超时不接受补指令</li>
      <li>收益计算在服务端，客户端只显示</li>
    </ul></div>
  </div>`
  + codeBox(`<span class="cm">// Protocol.cs —— 极简消息定义（JSON 或 protobuf 都可）</span>
[Serializable] <span class="kw">public class</span> <span class="ty">FrameState</span> {
    <span class="kw">public int</span> seq;            <span class="cm">// 帧序号，用于去重与补帧</span>
    <span class="kw">public int</span> seat;           <span class="cm">// 当前操作座位</span>
    <span class="kw">public int</span>[] hand;         <span class="cm">// 只有自己的手牌</span>
    <span class="kw">public int</span>[] melds;        <span class="cm">// 副露（含来源座位）</span>
    <span class="kw">public int</span> wallLeft;       <span class="cm">// 剩余牌张</span>
    <span class="kw">public int</span> deadline;       <span class="cm">// 操作截止（服务器毫秒）</span>
}

[Serializable] <span class="kw">public class</span> <span class="ty">Command</span> {
    <span class="kw">public string</span> type;        <span class="cm">// Draw/Discard/Chi/Peng/Gang/Hu/Pass</span>
    <span class="kw">public int</span> tileId;
    <span class="kw">public int</span> seq;
}`)
  + `<div class="fwbox"><h5>时序</h5><ul>
      <li>客户端点击 → 本地 0.1s 预演 → 发 Command（带 seq）</li>
      <li>服务端校验 → 广播 FrameState → 客户端按序播放</li>
      <li>超时 300ms 未回包 → 保留预演，收到快照后回滚纠正</li>
    </ul></div>`;
},

fwPerf() {
  return bHead('资源与性能', 'Performance',
    '麻将的瓶颈不在算力，在 UI 重建和 GC。目标：中端机 60 FPS、内存 &lt; 260MB、首包 &lt; 20MB。')
  + `<div class="fwcols">
    <div class="fwbox"><h5>渲染</h5><ul>
      <li>牌面全进一张 2048 图集，DrawCall ≤ 6</li>
      <li>Canvas 拆 3 层：桌面 / HUD / 弹窗，避免全量重建</li>
      <li>手牌用对象池，禁止每帧 Instantiate</li>
      <li>关闭不必要的 Raycast Target</li>
    </ul></div>
    <div class="fwbox"><h5>内存与包体</h5><ul>
      <li>Addressables：大厅 / 对局 / 语音 三包</li>
      <li>语音报牌单独 CDN 下发，按需下载</li>
      <li>纹理 ASTC 6×6，UI 图集不开 mipmap</li>
      <li>音频 Streaming + 单声道，BGM 128kbps</li>
    </ul></div>
  </div>`
  + codeBox(`<span class="cm">// 对象池：手牌与牌河共用</span>
<span class="kw">public class</span> <span class="ty">TilePool</span> {
    <span class="kw">readonly</span> Stack&lt;TileView&gt; _idle = <span class="kw">new</span>();
    <span class="kw">public</span> TileView Get(Transform parent) {
        <span class="kw">var</span> v = _idle.Count &gt; 0 ? _idle.Pop() : Object.Instantiate(_prefab, parent);
        v.gameObject.SetActive(<span class="kw">true</span>);
        <span class="kw">return</span> v;
    }
    <span class="kw">public void</span> Release(TileView v) { v.gameObject.SetActive(<span class="kw">false</span>); _idle.Push(v); }
}`)
  + `<div class="fwbox" style="margin-top:10px"><h5>验收指标</h5><ul>
      <li>中端机（骁龙 7 系）稳定 55 FPS 以上</li>
      <li>一局 GC Alloc &lt; 30KB（用 Profiler 抓）</li>
      <li>冷启动进大厅 &lt; 3s，进对局 &lt; 1.5s</li>
    </ul></div>`;
},

fwDouyin() {
  return bHead('抖音小游戏发行', 'Douyin Mini Game',
    '抖音小游戏是 WebGL 包：能即点即玩，也能挂短视频与直播。首包体积和加载速度直接决定转化率。')
  + `<div class="fwcols">
    <div class="fwbox"><h5>工程设置</h5><ul>
      <li>Unity → WebGL，IL2CPP + 代码裁剪 High</li>
      <li>纹理压缩 ASTC（不支持则降 ETC2）</li>
      <li>关闭 Strip Engine Code 之外的重型包</li>
      <li>首包 &lt; 20MB，其余走 CDN 分包</li>
    </ul></div>
    <div class="fwbox"><h5>SDK 能力</h5><ul>
      <li>登录：抖音授权 → 静默换 openId</li>
      <li>广告：激励视频（看广告领铜钱 / 复活）</li>
      <li>分享：录屏 + 战绩图 + 房间号</li>
      <li>侧边栏复访、订阅消息、排行榜</li>
    </ul></div>
  </div>`
  + `<div class="fwbox"><h5>上架节奏</h5><ul>
      <li>① 小游戏开放平台建应用 → ② 上传首包 → ③ 审核（含玩法合规、版号材料）</li>
      <li>④ 灰度 10% → 看次留、时长、广告 eCPM → ⑤ 全量 + 达人短视频投放</li>
      <li>素材侧重点：3 秒内必须出现「胡牌」瞬间与倍数数字</li>
    </ul></div>`
  + codeBox(`<span class="cm">// PlatformSdk.cs —— 用宏隔离平台差异</span>
<span class="kw">public static class</span> <span class="ty">PlatformSdk</span> {
<span class="kw">#if</span> DOUYIN_MINI
    <span class="kw">public static void</span> ShowRewardAd(<span class="kw">string</span> pos, Action&lt;<span class="kw">bool</span>&gt; onDone) {
        TT.CreateRewardedVideoAd(<span class="kw">new</span> { adUnitId = pos,
            onClose = (res) =&gt; onDone(res.isEnded == <span class="kw">true</span>) });
    }
<span class="kw">#else</span>
    <span class="kw">public static void</span> ShowRewardAd(<span class="kw">string</span> pos, Action&lt;<span class="kw">bool</span>&gt; onDone) =&gt; onDone(<span class="kw">true</span>);
<span class="kw">#endif</span>
}`);
},

fwRoadmap() {
  return bHead('开发排期', '6 Week MVP',
    '按 1 客户端 + 1 服务端 + 1 美术 + 0.5 策划的配置，6 周可做出可测的单玩法版本。')
  + `<div class="steps">
    <div class="step"><b>W1 规则内核</b> Tile / Wall / Hand / CanHu / 番型表；用 NUnit 跑 200 组用例，胡判必须 100%</div>
    <div class="step"><b>W2 单机对局</b> 状态机 + 简单 AI（向听优先），能完整打完一局（无美术）</div>
    <div class="step"><b>W3 表现接入</b> 牌面图集、发牌/出牌动画、牌河布局、HUD 操作条</div>
    <div class="step"><b>W4 联机</b> 房间服、状态同步、断线重连；4 人真机联调</div>
    <div class="step"><b>W5 外围系统</b> 大厅、场次、结算、背包、任务、广告位</div>
    <div class="step"><b>W6 打磨与上架</b> 性能达标、包体压缩、抖音审核、灰度 10%</div>
  </div>`
  + `<div class="fwbox" style="margin-top:10px"><h5>人力与风险</h5><ul>
      <li>人力：客户端 1、服务端 1、美术 1（可外包牌面）、策划 0.5</li>
      <li>风险①：各地麻将规则差异大 → RuleSet 配置化，先做一个省</li>
      <li>风险②：版号与合规 → 提前准备材料，先做不含真钱的休闲局</li>
      <li>风险③：UI 适配 → 横屏 16:9 为主，兼容 20:9 安全区</li>
    </ul></div>`
  + `<div class="fwbox"><h5>验收标准（MVP）</h5><ul>
      <li>完整一局无卡死；胡判、番型、结算与规则表一致</li>
      <li>4 人联机延迟 &lt; 150ms；断线 90s 内可恢复</li>
      <li>中端机 55 FPS；首包 &lt; 20MB</li>
    </ul></div>`;
},

competitor() {
  const items = [
    ['云隐 · 独立开发','抖音 @AI沉浸式打麻将','3D 房间（暖灯 / 绿植 / 夜景）+ 牌桌可旋转拉近 + 单人练习 / 好友房 + 听牌助手 + 语音报牌',
     '把「坐在牌桌边」的空间感做出来；听牌助手降低新手门槛；录屏分享天然适合抖音传播'],
    ['腾讯欢乐麻将','抖音 @腾讯欢乐麻将','血流 / 血战 / 红中血流 / 换三张 / 推倒胡多玩法矩阵；场次按豆子 2 千–3 千万分档；排位、组队、商城、赏金令、福利',
     '玩法分层 + 场次经济是长线留存核心；常驻活动位与「快速开始」一键进场'],
    ['微乐四川麻将','抖音小游戏','麻将馆四种玩法入口；红中血流变牌 / 赖子；缺一门才能胡；真人牌局短视频做内容运营',
     '抖音小游戏即点即玩，短视频切片是最便宜的买量；地方规则做深做透'],
    ['雀王','抖音 @雀王','账号 + 段位（初心 → 雀王）+ AI 难度加成；搓牌手感、实时聊天、世界频道',
     '段位体系给长线目标；社交（唠嗑 / 摇人）拉高时长'],
    ['AI 麻将 · 悖论矩阵','抖音 @VbieCoding','麻将 + 云顶城邦 + 海克斯强化：把胡牌做成 build 构筑，牌可拆三张、混子成双、废牌换新',
     '麻将 + roguelike 是差异化方向；但要控制规则复杂度与新手理解成本']
  ];
  const tagOf = n => n.indexOf('云隐') >= 0 ? ['3D 牌桌','听牌助手','语音报牌']
    : n.indexOf('欢乐') >= 0 ? ['玩法矩阵','场次经济','活动位']
    : n.indexOf('微乐') >= 0 ? ['小游戏','地方规则','内容切片']
    : n.indexOf('雀王') >= 0 ? ['段位','社交','搓牌手感']
    : ['roguelike','构筑','差异化'];
  return bHead('抖音竞品拆解', 'Reference',
    '以上是抖音上能直接看到成品/半成品的几类做法：沉浸 3D、玩法矩阵、地方规则、段位社交、roguelike 改造。')
  + `<div class="comp">
    ${items.map(([n,src,d,take])=>`
      <div class="compcard">
        <div class="ch"><b>${n}</b><em>${src}</em></div>
        <p><b>做法：</b>${d}</p>
        <p style="margin-top:4px"><b>可借鉴：</b>${take}</p>
        <div class="tagrow">${tagOf(n).map(x=>'<span class="tag">'+x+'</span>').join('')}</div>
      </div>`).join('')}
  </div>`
  + `<div class="fwbox" style="margin-top:10px"><h5>建议的差异化</h5><ul>
      <li>第一版做<b>血战到底 + 红中血流</b>双玩法，覆盖西南主流</li>
      <li>把「听牌助手 + 番型解释」做成新手教学，降低流失</li>
      <li>结算页做<b>可分享的战绩卡</b>（番型 + 倍数 + 牌型图），直接导流抖音</li>
    </ul></div>`;
}
});

/* ================= E · 技术选型 / 性能预算 ================= */
Object.assign(SCREENS, {

fwVersion() {
  const eng = [
    ['团结引擎 1.6.8+','内置抖音打包面板','60–80%','支持（iOS Metal）','低','★ 主选'],
    ['Unity 2022.3 LTS','需装 TTSDK 插件','约 80%','不支持','低','备选（Native 方案）'],
    ['Unity 6（6000.x）','需自行验证链路','更大','不支持','高','不推荐']
  ];
  const base = [
    ['TTSDK','6.9.7（2026-11-16）','6.6.3 起必须用新包体格式；旧 zip 已停止维护'],
    ['包体格式','新包体（目录式）','与普通小游戏同链路，鸿蒙只认新包体'],
    ['抖音 App','≥35.0 调试；≥36.5 Metal；≥39.5 鸿蒙','低版本自动降级 WebGL 或兜底页'],
    ['开发者工具','≥4.4.3（鸿蒙新包体 ≥4.5.5）','基础库 ≥3.77.0.0'],
    ['性能模式','必须开启','「高性能+」需在构建面板主动勾选']
  ];
  return bHead('技术选型与版本基线', 'Engine Baseline',
    '目标平台：抖音小游戏（WebGL 新包体）+ Android。主引擎选团结引擎 1.6.8+，它就是 Unity 2022 LTS 的中国特化版，API 完全一致，你现有的 2022 经验可直接迁移。')
  + `<table class="ftable">
      <tr><th>引擎</th><th>抖音打包</th><th>包体</th><th>iOS Metal</th><th>风险</th><th>结论</th></tr>
      ${eng.map(([a,b,c,d,e,f],i)=>`<tr class="${i===0?'on':''}"><td>${a}</td><td>${b}</td><td>${c}</td><td>${d}</td><td>${e}</td><td><b style="color:${i===0?'var(--gold2)':'#c9d6c9'}">${f}</b></td></tr>`).join('')}
    </table>`
  + `<div class="fwcols" style="margin-top:12px">
      <div class="fwbox"><h5>为什么主选团结引擎</h5><ul>
        <li><b>包体更小</b>：官方口径 60~80%，小游戏首包就是生命线</li>
        <li><b>内置打包</b>：不用自己拼 TTSDK 插件与转换脚本</li>
        <li><b>iOS Metal</b>：唯一支持原生 Metal 后端的方案（需 ≥1.6.8 + TTSDK ≥6.6.8）</li>
        <li><b>真机 FrameDebugger</b>：小游戏最缺的调试能力</li>
      </ul></div>
      <div class="fwbox"><h5>三条硬约束</h5><ul>
        <li><b>版号</b>：棋牌类必须有版号，没有就不要量产美术</li>
        <li><b>Native 版本钉死</b>：仅 2021.3.14f1(c1) / 2022.3.34f1(c1) / 团结 1.1.4</li>
        <li><b>Editor 验不出性能</b>：Metal 只在 iOS 真机生效，其余端自动降级 WebGL</li>
      </ul></div>
    </div>`
  + `<table class="ftable" style="margin-top:12px">
      <tr><th>项</th><th>基线</th><th>说明</th></tr>
      ${base.map(([a,b,c])=>`<tr><td>${a}</td><td><b>${b}</b></td><td>${c}</td></tr>`).join('')}
    </table>`
  + `<div class="fwcols" style="margin-top:12px">
      <div class="fwbox"><h5>渲染管线</h5><ul>
        <li><b>2D 主玩法</b> → Built-in + Sprite Atlas：shader 变体最少、WebGL 编译最快</li>
        <li><b>3D 牌桌皮肤</b> → 单独 URP 工程：关 HDR / 实时阴影 / 后处理</li>
        <li><b>不要混在一个包里</b>：管线切换会让变体翻倍，首包直接超</li>
      </ul></div>
      <div class="fwbox"><h5>其它基线</h5><ul>
        <li>IL2CPP + 托管剥离 High + link.xml 保反射</li>
        <li>纹理 ASTC（牌面 4×4，UI 6×6），关 Mipmap</li>
        <li>音频 Vorbis，短音效单声道 22kHz</li>
        <li>字体 TMP 动态图集 1024×1024，含 3500 常用字</li>
      </ul></div>
    </div>`;
},

fwBudget() {
  const tiers = [
    ['低端','骁龙 660 / 麒麟 710 / 4GB','30fps','220MB','抖音下沉主力'],
    ['中端','骁龙 778G / 天玑 900','60fps','320MB','目标大盘'],
    ['高端','8 Gen2 / A16','60fps','400MB','最高画质'],
    ['iOS','iPhone 11+','60fps','180MB','WebGL 最严，超了会被杀']
  ];
  const budget = [
    ['脚本 Update','2.0ms','12%'],['UI Rebuild','1.5ms','9%'],['动画 / Tween','1.0ms','6%'],
    ['渲染提交','3.0ms','18%'],['GPU','6.0ms','36%'],['预留抖动','3.1ms','19%']
  ];
  const res = [
    ['首包（wasm + 首屏）','≤ 20MB','wasm 通常 8–12MB'],
    ['总包（含 CDN）','≤ 50MB','Addressables 远程'],
    ['纹理显存','≤ 40MB','牌面 1 张 2048 图集 + UI 3 张 1024'],
    ['音频','≤ 6MB','短音效 ≤0.4s，BGM 1 首'],
    ['DrawCall','≤ 25（目标 12）','图集合批后'],
    ['GC 分配','0 B/帧','对局中不允许 new']
  ];
  const pits = [
    ['手牌用 LayoutGroup','每帧 Rebuild，14 张吃 2ms','HandView 手动算位置'],
    ['每张牌一个 Canvas','DrawCall 爆炸','统一挂 Canvas_Table'],
    ['散图不进图集','每张 1 DrawCall','Sprite Atlas Include in Build'],
    ['分数用字符串拼接','GC 抖动','StringBuilder / 缓存'],
    ['全屏透明特效','低端机 overdraw','特效限 480×270 层'],
    ['实时阴影 / Skybox','GPU 直接跪','关阴影，2D 用 SolidColor']
  ];
  return bHead('性能预算与优化', 'Frame Budget',
    '中端机 60fps = 16.6ms/帧。把预算拆到每一项，超了就从这里扣，而不是等发版前再救火。')
  + `<table class="ftable">
      <tr><th>档位</th><th>代表机型</th><th>目标帧率</th><th>内存上限</th><th>备注</th></tr>
      ${tiers.map(([a,b,c,d,e])=>`<tr><td>${a}</td><td>${b}</td><td><b>${c}</b></td><td>${d}</td><td>${e}</td></tr>`).join('')}
    </table>`
  + `<div class="fwbox" style="margin-top:12px"><h5>每帧预算（16.6ms）</h5>
      <div class="fbars">
        ${budget.map(([n,v,p])=>`<div class="fbar"><span class="t">${n}</span><div class="b"><i style="width:${p}"></i></div><span class="v">${v}</span></div>`).join('')}
      </div>
    </div>`
  + `<table class="ftable" style="margin-top:12px">
      <tr><th>资源</th><th>预算</th><th>说明</th></tr>
      ${res.map(([a,b,c])=>`<tr><td>${a}</td><td><b>${b}</b></td><td>${c}</td></tr>`).join('')}
    </table>`
  + `<table class="ftable" style="margin-top:12px">
      <tr><th>常见坑</th><th>后果</th><th>解法</th></tr>
      ${pits.map(([a,b,c])=>`<tr><td>${a}</td><td>${b}</td><td>${c}</td></tr>`).join('')}
    </table>`
  + `<div class="fwcols" style="margin-top:12px">
      <div class="fwbox"><h5>发版前 Profiler 清单</h5><ul>
        <li>脚本总耗时 &lt; 2ms（中端机）</li>
        <li>连续 3 局 GC Alloc 每帧 0 B</li>
        <li>Batches ≤ 25，SetPass ≤ 8</li>
        <li>纹理显存 ≤ 40MB，3 局后不增长</li>
        <li>冷启动到可交互 ≤ 3s（4G 真机）</li>
      </ul></div>
      <div class="fwbox"><h5>真机矩阵（最低）</h5><ul>
        <li>Android 低端：完整一局 + 断线重连</li>
        <li>Android 中端：后台切回 + 一局</li>
        <li>iPhone 11/13：Metal 开 / 关对比</li>
        <li>鸿蒙 Mate 60（抖音 39.5+）</li>
        <li>开发者工具：功能回归</li>
      </ul></div>
    </div>`;
},

fwPlugins() {
  const must = [
    ['DOTween（免费版）','所有 UI / 牌面动画、序列、缓动','免费商用','~120KB','✅','必装'],
    ['Addressables','分包、CDN 加载、热更资源','内置','0','✅','必装'],
    ['TextMeshPro','中文文案、数字、字体图集','内置','字体图集 2–4MB','✅','必装'],
    ['Sprite Atlas','34 张牌 + UI 合图，DrawCall → 1–2','内置','0','✅','必装'],
    ['UnityWebRequest','配置 / 榜单 / 公告','内置','0','✅','必用']
  ];
  const optional = [
    ['UniTask','协程 GC、async/await、取消令牌','W5 网络层复杂后','部分 API 需真机验证'],
    ['Newtonsoft.Json','嵌套/多态 JSON','JsonUtility 不够用时','+200KB，需 link.xml'],
    ['Cinemachine','3D 牌桌运镜','仅 3D 皮肤工程','2D 项目里是纯负担'],
    ['Feel','屏幕震动 / 打击感','预算允许时','收费，与 DOTween 重叠'],
    ['Odin Inspector','策划配表可视化','有策划、表变多时','收费'],
    ['SRDebugger','真机调试面板','联调阶段','收费，可自研替代']
  ];
  const rules = [
    ['先 Kill','同一目标先 <b>DOKill</b>，否则连点叠位移'],
    ['SetLink','一律 <b>SetLink(gameObject)</b>，销毁自动杀'],
    ['用 Sequence','出牌/摸牌用序列，别用协程拼'],
    ['时基分离','暂停菜单 <b>SetUpdate(true)</b>，牌桌用默认'],
    ['别每帧 new','Update 里的 DOMove 会每帧新建 Tween'],
    ['容量','600 tween / 60 sequence，够 52 张发牌'],
    ['换局清理','<b>DOTween.KillAll()</b>，防旧动画追新状态'],
    ['缓动统一','全部走常量表，业务里不写 InOutSine']
  ];
  return bHead('插件与工具链', 'Plugin Stack',
    '能用成熟插件就不手写，但每引一个都要能回答：省了多少人日、加了多少包体、WebGL 能不能跑。首版只装 5 个。')
  + `<table class="ftable">
      <tr><th>必装</th><th>用途</th><th>授权</th><th>包体</th><th>抖音 WebGL</th><th>结论</th></tr>
      ${must.map(([a,b,c,d,e,f],i)=>`<tr class="${i===0?'on':''}"><td>${a}</td><td>${b}</td><td>${c}</td><td>${d}</td><td>${e}</td><td><b style="color:${i===0?'var(--gold2)':'#c9d6c9'}">${f}</b></td></tr>`).join('')}
    </table>`
  + `<div class="fwbox" style="margin-top:12px"><h5>DOTween 初始化（BootService 已实现）</h5>
      <div class="pre" style="margin:8px 0 0">DOTween.Init(<span class="kw">false</span>, <span class="kw">false</span>, LogBehaviour.ErrorsOnly);
DOTween.SetTweensCapacity(<span class="nm">600</span>, <span class="nm">60</span>);
Application.targetFrameRate = <span class="nm">60</span>;
QualitySettings.vSyncCount = <span class="nm">0</span>;</div>
    </div>`
  + `<div class="fwcols" style="margin-top:12px">
      <div class="fwbox"><h5>明确不要引</h5><ul>
        <li><b>FairyGUI</b>：与 UGUI 二选一，混用会让图集/层级失控</li>
        <li><b>XLua 热更</b>：WebGL 性能与包体都吃亏，规则不必热更</li>
        <li><b>PlayMaker / Bolt</b>：规则是纯 C#，可视化反而难维护</li>
        <li><b>全家桶框架</b>：依赖重、文档差，出问题只能啃源码</li>
      </ul></div>
      <div class="fwbox"><h5>真机踩过的坑</h5><ul>
        <li>动画卡住 → <b>Time.timeScale=0</b>，用 SetUpdate(true)</li>
        <li>Target is null → 没 SetLink / 没 Kill</li>
        <li>牌飞出屏幕 → 连点叠加位移，先 DOKill</li>
        <li>首次动画卡顿 → 未 Init 预热，放 BootService</li>
      </ul></div>
    </div>`
  + `<table class="ftable" style="margin-top:12px">
      <tr><th>按需插件</th><th>解决什么</th><th>何时引</th><th>风险</th></tr>
      ${optional.map(([a,b,c,d])=>`<tr><td>${a}</td><td>${b}</td><td>${c}</td><td>${d}</td></tr>`).join('')}
    </table>`
  + `<div class="fwbox" style="margin-top:12px"><h5>DOTween 八条硬规则（不遵守必出 bug）</h5>
      <div class="tilegrid" style="grid-template-columns:repeat(4,1fr);gap:8px">
        ${rules.map(([t,d])=>`<div style="border:1px solid var(--line);border-radius:8px;padding:8px 10px;background:rgba(9,16,12,.4)">
          <div style="font-size:10.5px;color:var(--gold2);margin-bottom:3px">${t}</div>
          <div style="font-size:10px;color:#c4d2c5;line-height:1.6">${d}</div></div>`).join('')}
      </div>
    </div>`
  + `<div class="fwcols" style="margin-top:12px">
      <div class="fwbox"><h5>动作 → API 映射</h5><ul>
        <li><b>抬牌</b>：DOAnchorPosY(+22) · 90ms OutBack</li>
        <li><b>出牌</b>：DOAnchorPos + DOScale · 180ms OutCubic</li>
        <li><b>发牌</b>：Sequence + i*0.025 延迟 · 总 1.8s</li>
        <li><b>碰/杠</b>：DOPunchScale（+ 相机震动）· 220/280ms</li>
        <li><b>胡</b>：DOScale 0.6→1.04→1 · 520ms OutQuint</li>
      </ul></div>
      <div class="fwbox"><h5>许可与费用（2026-11）</h5><ul>
        <li><b>DOTween 免费版</b>：0，可商用（含小游戏）</li>
        <li><b>DOTween Pro</b>：约 $15 买断，含可视化编辑</li>
        <li><b>UniTask / Newtonsoft</b>：MIT，免费商用</li>
        <li><b>Odin ~$55 / Feel ~$40</b>：按需采购</li>
      </ul></div>
    </div>`;
}
});
