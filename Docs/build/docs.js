/* ================= DOCS · 右侧说明 ================= */
Object.assign(DOCS, {

home: {
  title:'首页大厅', type:'主页面 · L1',
  duty:'全系统唯一入口：上部人设与资源，中部玩法主推 + 场次快捷，下方活动位与养成入口，底部五签常驻。',
  sec:[
    {h:'页面元素',items:[
      {tag:'控件',t:'<b>玩家信息栏</b>：头像（带鎏金头像框）、昵称（≤6 字截断）、段位徽章、经验条'},
      {tag:'货币',t:'<b>资源栏</b>：铜钱（场次入场 / 商城）、钻石（抽奖 / 补签）、房卡（好友房）'},
      {tag:'主推',t:'<b>玩法主卡</b>：血战到底 + 四个玩法胶囊（血流 / 红中 / 换三张 / 推倒胡）+ 快速开始'},
      {tag:'场次',t:'<b>场次三连</b>：初级 3,000 / 中级 30,000 / 高级 300,000，未达等级灰显并给出原因'},
      {tag:'活动',t:'<b>活动横幅</b>：16:9，服务端下发，可跳活动页'},
      {tag:'入口',t:'<b>六宫格</b>：任务 / 签到 / 段位 / 排行 / 好友房 / 活动，右上角红点父子联动'},
      {tag:'底部',t:'<b>Dock</b>：麻将馆 / 商城 / 背包 / 任务 / 我的'}
    ]},
    {h:'交互与规则',items:[
      {tag:'交互',t:'点头像 → 个人主页；点铜钱「＋」→ 商城；点段位卡 → 段位页；点场次 → 直接匹配'},
      {tag:'规则',t:'红点：子节点有未读 → 父级亮；点进即清除，跨天重置'},
      {tag:'布局',t:'竖屏 9:16 基准；安全区上 44 / 下 34；主按钮高度 44'},
      {tag:'性能',t:'大厅背景用单张 1080×1920，首屏不做粒子，保证冷启动 3s 内进厅'}
    ]}
  ],
  next:[['modeSelect','玩法与场次'],['matching','匹配中'],['bag','背包'],['shop','商城'],['quest','任务'],['activity','活动'],['assets','素材与规范'],['fwOverview','Unity 框架']],
  src:'抖音竞品（欢乐麻将 / 微乐 / 云隐）大厅结构归纳 + 自研方案'
},

profile: {
  title:'个人主页', type:'二级页面',
  duty:'个人外显聚合：段位、战绩、装扮、称号。既是自我展示，也是社交动作（加好友 / 送花）的落点。',
  sec:[
    {h:'页面元素',items:[
      {tag:'控件',t:'头像 + 头像框、昵称、ID、地区、加入天数'},
      {tag:'数据',t:'胜率 / 自摸数 / 最高番 / 场均番（四个指标卡）'},
      {tag:'列表',t:'最近战绩：模式 + 番型 + 输赢，正负用绿/红区分'},
      {tag:'装扮',t:'当前牌面 / 牌背 / 桌布 / 特效，点击直达背包'},
      {tag:'成就',t:'称号与成就标签（一炮三响 / 杠上开花 / 十三幺…）'}
    ]},
    {h:'口径',items:[
      {tag:'数值',t:'胜率 = 胜局 / 总局（血战按「三家胡完」判定），场均番取近 20 局均值'},
      {tag:'规则',t:'战绩只增不改；隐藏战绩对好友可见性可设置'},
      {tag:'对齐',t:'与抖音开放平台头像昵称保持一致，避免二次授权'}
    ]}
  ],
  next:[['bag','背包'],['rank','段位'],['leaderboard','排行榜']],
  src:'雀王（段位）· 欢乐麻将（个人页）结构参考'
},

settings: {
  title:'设置', type:'二级页面',
  duty:'音频、操作、画质与账号的统一开关；对局内的「设置」直接复用同一套数据。',
  sec:[
    {h:'页面元素',items:[
      {tag:'音频',t:'音效 / BGM / 语音报牌（真人「碰」「胡」），可分别关闭'},
      {tag:'操作',t:'自动托管阈值（15s）、震动反馈、左手模式'},
      {tag:'画质',t:'高帧率 60 FPS、仅 Wi-Fi 下载语音包'},
      {tag:'账号',t:'当前账号、资源缓存、清理、退出登录、版本号'}
    ]},
    {h:'规则',items:[
      {tag:'持久化',t:'PlayerPrefs + 云端同步（换机不丢）'},
      {tag:'合规',t:'首次启动弹用户协议与隐私政策；未成年人模式入口'},
      {tag:'交互',t:'修改即时生效，无需确认弹窗'}
    ]}
  ],
  next:[['home','回大厅'],['game','对局内设置']],
  src:'通用产品规范 + 自研'
},

components: {
  title:'通用组件规范', type:'设计规范 · L0',
  duty:'跨页面复用的最小单元：按钮、牌面状态、标签、红点、数字格式、弹窗。所有页面必须遵循。',
  sec:[
    {h:'组件清单',items:[
      {tag:'按钮',t:'主 44px / 次 36px / 小 28px；圆角 9；主按钮金渐变，危险红，不可用灰 + 原因'},
      {tag:'牌面',t:'常态 / 选中上浮 6px / 最近打出描金 / 不可用压暗 / 牌背'},
      {tag:'标签',t:'默认 / 热门（金）/ 推荐（玉）/ 缺门（红）'},
      {tag:'红点',t:'6px 圆点 + 2px 外发光；父子联动，进入清除'},
      {tag:'数字',t:'千分位逗号；大数缩写 3.2 万 / 1.2 亿；结算保留原值'}
    ]},
    {h:'约束',items:[
      {tag:'规范',t:'禁止纯死按钮；不可用必须给原因（等级不足 / 铜钱不足）'},
      {tag:'规范',t:'牌面最小点击区 44×44（视觉可小，热区不可小）'},
      {tag:'规范',t:'弹窗最多两级，第三级改为页面'}
    ]}
  ],
  next:[['home','首页'],['game','对局'],['assets','素材规范']],
  src:'自研设计系统 v1.0'
},

modeSelect: {
  title:'玩法与场次', type:'二级页面',
  duty:'按玩法分组展示场次，校验等级与铜钱门槛，选中后进入匹配。',
  sec:[
    {h:'页面元素',items:[
      {tag:'页签',t:'血战到底 / 血流成河 / 红中血流（后续可加换三张、推倒胡）'},
      {tag:'说明卡',t:'当前玩法的核心规则摘要（定缺、能否吃、结束条件）'},
      {tag:'场次卡',t:'底分 / 等级门槛 / 人数 / 奖池；不满足则灰显 + 原因'},
      {tag:'按钮',t:'开始匹配；换三张设置 / 定缺演示为辅助入口'}
    ]},
    {h:'数值口径',items:[
      {tag:'数值',t:'血战：1,000 / 3,000 / 30,000 / 300,000，对应 Lv.1 / 5 / 15 / 30'},
      {tag:'数值',t:'血流：2,000 / 20,000 / 200,000；红中：5,000 起，高倍场 50,000'},
      {tag:'经济',t:'入场费进奖池，桌费从奖池扣，赢家拿走剩余；封顶 300 倍'}
    ]},
    {h:'规则',items:[
      {tag:'规则',t:'门槛 = 等级 + 铜钱双校验；任一不满足即锁定'},
      {tag:'规则',t:'场次配置来自后台，支持按地区下发不同规则'}
    ]}
  ],
  next:[['matching','匹配中'],['exchange','换三张'],['dingque','定缺']],
  src:'欢乐麻将场次分档 + 微乐四川麻将玩法入口'
},

matching: {
  title:'匹配中', type:'二级页面 · 等待态',
  duty:'展示四个座位从空到满的过程，给预计时间与取消入口，同时承担「断线重连」的提示职责。',
  sec:[
    {h:'页面元素',items:[
      {tag:'座位',t:'4 个座位：自己 / 已找到 / 搜索中（打点动画）'},
      {tag:'信息',t:'玩法 + 场次 + 底分 + 预计秒数'},
      {tag:'规则',t:'段位差距 ≤ 2 星、同场次优先；12s 未匹配放宽 1 个段位'},
      {tag:'操作',t:'取消匹配；连续取消 3 次进入 60s 冷却'}
    ]},
    {h:'状态机',items:[
      {tag:'状态',t:'Searching → Found → Loading → 进对局；任一环节失败回落 Searching'},
      {tag:'容错',t:'进局失败自动重试 2 次，仍失败则退铜钱并提示'}
    ]}
  ],
  next:[['game','对局主界面'],['modeSelect','换场次']],
  src:'自研匹配流程 + 常见麻将产品等待态'
},

exchange: {
  title:'换三张', type:'对局前置 · 弹窗/页面',
  duty:'开局把 3 张同花色手牌与对家互换，用来降低某一家做清一色的概率。',
  sec:[
    {h:'页面元素',items:[
      {tag:'手牌',t:'13 张全展示，点击选中（上浮 6px + 玉色描边）'},
      {tag:'校验',t:'必须恰好 3 张且同花色，否则确认按钮不可用并给提示'},
      {tag:'方向',t:'默认逆时针，可按房间规则改为顺时针'},
      {tag:'计时',t:'15s，超时系统自动选最优 3 张'}
    ]},
    {h:'规则',items:[
      {tag:'规则',t:'交换后手牌数量不变，仅花色分布改变'},
      {tag:'策略',t:'提示「选张数最少的一门」并不绝对，需结合向听数'},
      {tag:'实现',t:'Core 只需 SwapExchange(seatA, seatB, tiles) 一个方法'}
    ]}
  ],
  next:[['dingque','定缺'],['game','对局']],
  src:'欢乐麻将「换三张」玩法拆解'
},

dingque: {
  title:'定缺', type:'对局前置 · 弹窗/页面',
  duty:'选定一门作为缺门，缺牌打完前不能胡；这是四川麻将最核心的规则约束。',
  sec:[
    {h:'页面元素',items:[
      {tag:'选择',t:'万 / 筒 / 条 三张大卡，展示各自张数'},
      {tag:'提示',t:'建议选张数最少、搭子最差的一门'},
      {tag:'计时',t:'15s，超时自动选张数最少的一门'},
      {tag:'标记',t:'对局中每个座位显示「缺 X」徽章，缺牌在自己手牌里压暗'}
    ]},
    {h:'规则',items:[
      {tag:'规则',t:'定缺后该门不能碰、不能杠，只能打出'},
      {tag:'结算',t:'流局时未打完缺牌按张数扣分（查大叫）'},
      {tag:'实现',t:'RuleSet 里 dingqueRequired = true，HandData 存 missSuit'}
    ]}
  ],
  next:[['game','对局'],['fanList','番型图鉴']],
  src:'四川血战到底规则 + 微乐 / 欢乐麻将实现'
},

friendRoom: {
  title:'好友房', type:'二级页面 · 社交',
  duty:'用 6 位房号把熟人拉进同一局，规则由房主配置，是抖音内容传播最自然的落点。',
  sec:[
    {h:'页面元素',items:[
      {tag:'房号',t:'6 位数字，大字展示；一键复制 + 邀请好友'},
      {tag:'加入',t:'输入房号加入；可设 4 位密码'},
      {tag:'规则',t:'玩法 / 圈数 / 底分 / 癞子开关 / 是否可围观'},
      {tag:'状态',t:'房间人数、准备状态、开始游戏'}
    ]},
    {h:'规则',items:[
      {tag:'权限',t:'仅房主可改规则与踢人；开局后不可改'},
      {tag:'经济',t:'好友房不抽服务费或低抽，鼓励私域传播'},
      {tag:'合规',t:'房间号不做公开搜索，避免变相组局'}
    ]}
  ],
  next:[['game','对局'],['matching','匹配']],
  src:'云隐「好友房」+ 欢乐麻将好友房'
},

game: {
  title:'对局主界面', type:'核心页面 · 横屏',
  duty:'四人牌桌的唯一主界面：牌墙余量、四家牌河与副露、自己 14 张手牌、操作条与快捷功能。',
  sec:[
    {h:'页面元素',items:[
      {tag:'顶栏',t:'退出 / 玩法场次 / 圈风局数；剩余牌张在桌心'},
      {tag:'座位',t:'四家头像 + 铜钱 + 定缺标记；对手 13 张牌背 + 副露'},
      {tag:'牌河',t:'每家独立牌河，最近打出高亮金边；按 8×n 排布'},
      {tag:'手牌',t:'13 张 + 摸牌单独靠右并上浮，按万筒条字排序'},
      {tag:'操作',t:'吃（若规则允许）/ 碰 / 杠 / 胡 / 过，居中悬浮'},
      {tag:'底栏',t:'表情 / 语音 / 托管 / 听牌助手 / 设置 / 退出'}
    ]},
    {h:'交互与规则',items:[
      {tag:'规则',t:'胡 > 碰杠 > 吃；多人抢胡按座位顺序；过牌后本圈不再询问同一张'},
      {tag:'计时',t:'出牌 15s，操作 12s；剩余 5s 变红并语音倒计时'},
      {tag:'托管',t:'超时自动出「最安全牌」，连续 2 次超时提示开启托管'},
      {tag:'适配',t:'横屏 16:9 主设计，20:9 安全区留黑边；竖屏为可选的单手模式'}
    ]}
  ],
  code:'<span class="cm">// MahjongMatch.cs —— 出牌入口（服务端权威）</span>\n<span class="kw">public</span> Result Discard(<span class="kw">int</span> seat, <span class="kw">int</span> tileId) {\n    <span class="kw">if</span> (_state != MatchState.Discard || seat != CurrentSeat) <span class="kw">return</span> Result.Fail(\"不是你的回合\");\n    <span class="kw">if</span> (!Hand[seat].Contains(tileId)) <span class="kw">return</span> Result.Fail(\"手牌不存在\");\n    Hand[seat].Remove(tileId);\n    River[seat].Add(tileId);\n    OpenClaimWindow(tileId);   <span class="cm">// 碰/杠/胡 仲裁</span>\n    <span class="kw">return</span> Result.Ok();\n}',
  codeTitle:'关键代码 · 出牌与仲裁',
  next:[['claim','吃碰杠胡'],['ting','听牌助手'],['settle','结算'],['settings','对局设置']],
  src:'云隐（视角/听牌）· 欢乐麻将（操作条）· 血战规则'
},

claim: {
  title:'吃碰杠胡', type:'对局内 · 操作窗口',
  duty:'当有人打出可被响应的牌时，给相关座位一个短窗口做选择，服务端统一仲裁后广播结果。',
  sec:[
    {h:'页面元素',items:[
      {tag:'卡片',t:'展示可组合的牌（如两张五万 + 打出的五万）'},
      {tag:'按钮',t:'过 / 碰 / 杠 / 胡（可用项高亮，胡用金色）'},
      {tag:'计时',t:'12s 倒计时，最后 3s 红字 + 语音'},
      {tag:'结果',t:'结算飘字「碰！」「杠！」「胡！」+ 震屏'}
    ]},
    {h:'优先级',items:[
      {tag:'规则',t:'胡（点炮/抢杠）> 碰 / 杠 > 吃；同级按逆时针座位顺序'},
      {tag:'规则',t:'一人过牌后，同一张牌本圈不再询问（防反复弹窗）'},
      {tag:'实现',t:'服务端收集所有 ClaimIntent，按优先级 + 座位序仲裁一次'}
    ]}
  ],
  next:[['game','回到对局'],['settle','结算']],
  src:'血战到底规则 + 常见交互'
},

ting: {
  title:'听牌助手', type:'对局内 · 浮层',
  duty:'把「听哪些牌、还剩几张、能成什么番」一次讲清楚，是新手留存最关键的功能。',
  sec:[
    {h:'页面元素',items:[
      {tag:'列表',t:'听口按剩余张数排序，标注可能的番型'},
      {tag:'牌面',t:'每个听口配对应牌面，剩余 0 张的置灰（空听）'},
      {tag:'开关',t:'设置里可关闭；关闭后仅保留「已听牌」小徽章'},
      {tag:'AI',t:'高阶可给「改良建议」与「危险度」'}
    ]},
    {h:'实现',items:[
      {tag:'算法',t:'13 张基础上遍历 34 张调 CanHu，再减去已现牌'},
      {tag:'性能',t:'只在手牌变化时重算，结果缓存；单次 &lt; 200μs'},
      {tag:'合规',t:'只基于自己的手牌与公开信息，不使用服务端私有数据'}
    ]}
  ],
  code:'<span class="cm">// TingCalculator 已现牌统计</span>\n<span class="kw">int</span> Visible(<span class="kw">int</span> code) {\n    <span class="kw">int</span> n = 0;\n    <span class="kw">foreach</span> (<span class="kw">var</span> r <span class="kw">in</span> Rivers) n += r.Count(code);\n    <span class="kw">foreach</span> (<span class="kw">var</span> m <span class="kw">in</span> Melds) n += m.Count(code);\n    <span class="kw">return</span> n + MyHand.Count(code);\n}\n<span class="cm">// 听口剩余 = 4 - Visible(code)</span>',
  codeTitle:'关键代码 · 剩余张数',
  next:[['game','回到对局'],['fanList','番型图鉴']],
  src:'云隐「听牌助手」功能拆解 + 自研'
},

settle: {
  title:'结算', type:'对局结束 · 弹窗',
  duty:'把番型、倍数与输赢一次说清，并给出「再来一局 / 分享」两条最重要的下一步。',
  sec:[
    {h:'页面元素',items:[
      {tag:'主视觉',t:'胡字印章特效 + 胡牌方式（自摸 / 点炮 / 抢杠）'},
      {tag:'明细',t:'逐条番型 + 倍数，最后总倍数 × 底分 = 得分'},
      {tag:'得分',t:'正数绿色、负数红色；血战还要展示三家分数'},
      {tag:'操作',t:'再来一局 / 回大厅 / 分享战绩卡'}
    ]},
    {h:'口径',items:[
      {tag:'数值',t:'得分 = 底分 × 总倍数 + 杠分；封顶按场次配置'},
      {tag:'规则',t:'血流为即时结算，一局可多次胡；退税在流局时结算'},
      {tag:'传播',t:'分享卡生成 1080×1440 图，带牌型与昵称，可直接发抖音'}
    ]}
  ],
  next:[['matching','再来一局'],['home','回大厅'],['activity','活动']],
  src:'欢乐麻将结算结构 + 自研分享策略'
},

fanList: {
  title:'番型图鉴', type:'二级页面 · 说明',
  duty:'把玩法用到的番型、倍数、判定条件列清楚，既是新手教学，也是争议时的依据。',
  sec:[
    {h:'内容结构',items:[
      {tag:'分组',t:'按玩法分页签（四川血战 / 广东推倒胡 / 国标）'},
      {tag:'条目',t:'名称 + 判定条件 + 番数 / 倍数'},
      {tag:'示例',t:'点击可展开示例牌型图（用牌面组件拼）'},
      {tag:'可配置',t:'番型表来自 ScriptableObject，后台可热更'}
    ]},
    {h:'口径',items:[
      {tag:'规则',t:'同一手牌可能同时满足多个番型，按「不重复计算」或「可叠加」由 RuleSet 决定'},
      {tag:'规则',t:'封顶倍数优先于叠加计算，避免无限膨胀'}
    ]}
  ],
  next:[['game','对局'],['fwHu','胡牌算法']],
  src:'四川 / 广东 / 国标番型表整理'
},

'bag-tile': {
  title:'背包 · 牌面', type:'二级页面 · 养成',
  duty:'牌面皮肤是最高频的外观消费点：按稀有度分类，展示获取途径与当前装备状态。',
  sec:[
    {h:'页面元素',items:[
      {tag:'网格',t:'3 列卡片：牌面预览 + 名称 + 稀有度角标 + 装备状态'},
      {tag:'筛选',t:'普通 / 稀有 / 史诗 / 传说 / 限定；未拥有的灰显'},
      {tag:'详情',t:'点击查看获取方式、上线时间、是否可交易'},
      {tag:'装备',t:'同一时间仅一套生效，全局生效（大厅 + 对局）'}
    ]},
    {h:'规范',items:[
      {tag:'美术',t:'所有牌面共用同一套字形与尺寸，只换配色 / 材质 / 描边'},
      {tag:'性能',t:'皮肤单独打图集，按需下载，避免首包膨胀'}
    ]}
  ],
  next:[['bag','背包其它页签'],['shop','商城'],['chest','抽奖']],
  src:'自研养成体系'
},

'bag-back': {
  title:'背包 · 牌背', type:'养成 · 外观',
  duty:'牌背是「对手也能看见」的外观，社交展示属性强，适合做活动与段位奖励。',
  sec:[
    {h:'页面元素',items:[
      {tag:'网格',t:'牌背预览（3D 斜视更有质感）+ 稀有度'},
      {tag:'特效',t:'传说牌背可加流光描边（仅大厅展示，对局中降级）'}
    ]},
    {h:'规则',items:[
      {tag:'规则',t:'牌背对所有玩家可见，是主要的「炫」点'},
      {tag:'性能',t:'对局中统一使用低配版本，避免四家同时播特效'}
    ]}
  ],
  next:[['bag','背包'],['activity','活动']],
  src:'自研'
},

'bag-cloth': {
  title:'背包 · 桌布', type:'养成 · 场景',
  duty:'桌布决定整局的视觉基调，通常与节日活动绑定，单价高、复购低。',
  sec:[
    {h:'页面元素',items:[
      {tag:'网格',t:'桌布缩略（裁切中心区域）+ 稀有度 + 试用'},
      {tag:'预览',t:'点击进入 3D 牌桌预览，可旋转查看'}
    ]},
    {h:'规范',items:[
      {tag:'美术',t:'2048×2048 可平铺，中心留空给牌河'},
      {tag:'性能',t:'单张 ASTC 6×6，约 2.7MB 显存，可接受'}
    ]}
  ],
  next:[['bag','背包'],['shop','商城']],
  src:'自研'
},

'bag-effect': {
  title:'背包 · 胡牌特效', type:'养成 · 演出',
  duty:'胡牌瞬间的 0.6 秒演出，是短视频传播里最容易出圈的部分。',
  sec:[
    {h:'页面元素',items:[
      {tag:'网格',t:'特效预览（静态首帧 + GIF 播放）'},
      {tag:'分级',t:'普通 / 史诗 / 传说，传说带全屏金光与镜头推近'}
    ]},
    {h:'规范',items:[
      {tag:'时长',t:'0.6–0.9s，可跳过（连胡时自动跳过）'},
      {tag:'性能',t:'粒子数 ≤ 80，UIParticleSystem 渲染，避免额外 DrawCall'}
    ]}
  ],
  next:[['settle','结算演出'],['chest','抽奖']],
  src:'自研 + 短视频传播考虑'
},

shop: {
  title:'商店', type:'二级页面 · 商业化',
  duty:'铜钱、礼包、装扮三条货架；广告领奖是零付费用户的主要留存钩子。',
  sec:[
    {h:'页面元素',items:[
      {tag:'页签',t:'推荐 / 铜钱 / 礼包 / 装扮'},
      {tag:'广告位',t:'每日 3 次激励视频，每次 500 铜钱，间隔 5 分钟'},
      {tag:'商品卡',t:'图 + 名称 + 价格 + 购买按钮；热卖角标'},
      {tag:'支付',t:'抖音支付 / 微信支付，服务端校验订单'}
    ]},
    {h:'口径',items:[
      {tag:'数值',t:'6 元 = 3,000 铜钱；30 元 = 30,000；周卡 18 元 / 7 天每日 1,000'},
      {tag:'规则',t:'首充双倍、限时礼包按后台配置；退款走平台流程'}
    ]}
  ],
  next:[['chest','抽奖'],['bag','装扮'],['home','回大厅']],
  src:'欢乐麻将商城结构 + 抖音小游戏变现常规'
},

chest: {
  title:'宝箱与抽奖', type:'二级页面 · 商业化',
  duty:'用保底机制承接外观消费：10 抽必出传说，制造确定性预期。',
  sec:[
    {h:'页面元素',items:[
      {tag:'主卡',t:'宝箱 3D 图 + 保底进度 6/10'},
      {tag:'按钮',t:'单抽 68 钻石 / 十连 588 钻石（约 8.6 折）'},
      {tag:'奖池',t:'8 类奖品概率公示（合规要求）'},
      {tag:'动画',t:'开箱 1.2s，稀有度分级光效'}
    ]},
    {h:'规则',items:[
      {tag:'合规',t:'概率必须公示，未成年人限制抽奖'},
      {tag:'规则',t:'保底计数跨池共享或独立，需在规则里写清'}
    ]}
  ],
  next:[['shop','商城'],['bag','背包']],
  src:'通用抽奖设计 + 合规要求'
},

signin: {
  title:'七日签到', type:'二级页面 · 留存',
  duty:'最低成本的日活钩子：7 天渐进奖励，第 7 天给传说级外观。',
  sec:[
    {h:'页面元素',items:[
      {tag:'格子',t:'7 格：已签（✓）/ 今日（高亮）/ 未签（灰）'},
      {tag:'大奖',t:'第 7 天传说牌面，占 2 格宽，强化视觉'},
      {tag:'补签',t:'50 钻石补 1 次，每日限 1 次'}
    ]},
    {h:'规则',items:[
      {tag:'规则',t:'连续 7 天额外送抽奖券；断签重置进度'},
      {tag:'规则',t:'跨月不重置，按月累计'}
    ]}
  ],
  next:[['quest','任务'],['home','回大厅']],
  src:'通用签到设计'
},

quest: {
  title:'任务', type:'二级页面 · 留存',
  duty:'用每日 / 每周 / 成长三层任务把玩家从「进来看看」推到「打一局」。',
  sec:[
    {h:'页面元素',items:[
      {tag:'页签',t:'每日 / 每周 / 成长'},
      {tag:'条目',t:'任务名 + 进度条 + 奖励 + 领取按钮'},
      {tag:'状态',t:'未完成 / 可领取（玉色）/ 已领取'}
    ]},
    {h:'口径',items:[
      {tag:'数值',t:'每日 3 条，完成 3 局给 300 铜钱；每周 30 次胡牌给抽奖券'},
      {tag:'刷新',t:'每日 5:00 刷新，未领取奖励保留 24h'}
    ]}
  ],
  next:[['signin','签到'],['game','去打一局']],
  src:'通用任务体系'
},

rank: {
  title:'段位', type:'二级页面 · 长线',
  duty:'六大段位提供长线目标：初心 → 雀士 → 雀杰 → 雀豪 → 雀圣 → 雀王。',
  sec:[
    {h:'页面元素',items:[
      {tag:'主卡',t:'当前段位徽章 + 段位分 + 升段进度条'},
      {tag:'列表',t:'六段位及所需星数、稀有度'},
      {tag:'规则',t:'段位分只增不减（保护），高段位有赛季重置'}
    ]},
    {h:'口径',items:[
      {tag:'数值',t:'每段 6 星，胜 +1 星，负 -0.5 星（低段位不扣）'},
      {tag:'匹配',t:'按段位分区间匹配，避免新手被虐'}
    ]}
  ],
  next:[['leaderboard','排行榜'],['game','打一局']],
  src:'雀王（初心→雀王）+ 欢乐麻将排位'
},

leaderboard: {
  title:'排行榜', type:'二级页面 · 社交',
  duty:'用榜单制造比较与炫耀，6 类榜单覆盖不同玩法偏好。',
  sec:[
    {h:'页面元素',items:[
      {tag:'页签',t:'番数 / 胜率 / 连胜 / 魅力 / 好友 / 房间'},
      {tag:'前三',t:'头像 + 昵称 + 数值，第一名放大'},
      {tag:'列表',t:'4–100 名，显示升降箭头'}
    ]},
    {h:'规则',items:[
      {tag:'结算',t:'每周一 0 点结算并发放称号'},
      {tag:'隐私',t:'可设置「不参与排名」'}
    ]}
  ],
  next:[['rank','段位'],['profile','个人主页']],
  src:'通用榜单设计'
},

activity: {
  title:'活动', type:'二级页面 · 运营',
  duty:'承接节日、赛事、联动，是拉新与回流的主要位置。',
  sec:[
    {h:'页面元素',items:[
      {tag:'头图',t:'16:9 活动主视觉，点击进详情'},
      {tag:'列表',t:'活动名 / 时间 / 一句话说明 / 状态标签'},
      {tag:'状态',t:'报名中 / 剩 N 天 / 常驻'}
    ]},
    {h:'规则',items:[
      {tag:'配置',t:'活动由后台下发，支持灰度与 AB'},
      {tag:'埋点',t:'曝光 / 点击 / 参与 / 完成四级漏斗'}
    ]}
  ],
  next:[['home','回大厅'],['shop','商城']],
  src:'欢乐麻将活动位 + 抖音运营节奏'
},

assets: {
  title:'素材与规范', type:'工程 · 资产',
  duty:'本次交付的全部美术资产：AI 生成 10 张 + 程序化 34 张牌面 + 牌背，附导入与图集规范。',
  sec:[
    {h:'资产清单',items:[
      {tag:'UI',t:'大厅背景 / 桌布纹理 / 结算底板 / 活动横幅（AI 生成，已降至 1100px 内）'},
      {tag:'透明件',t:'3D 牌（红中 / 發）、牌背、胡字特效、头像框、段位徽章（白底已抠透明）'},
      {tag:'牌面',t:'34 张 256×352 PNG + 牌背，命名「万_1…9 / 筒_1…9 / 条_1…9 / 字_東南西北中發白」'}
    ]},
    {h:'导入规范',items:[
      {tag:'Unity',t:'Sprite(2D and UI) · Pivot(0.5, 0) · Full Rect · ASTC 6×6'},
      {tag:'图集',t:'手牌 + 牌河 + 副露共用 2048×2048 Atlas，DrawCall 压到 1'},
      {tag:'规范',t:'透明素材留 8px 安全边；文字不烤进图，走 TMP 动态字体'}
    ]}
  ],
  next:[['fwPerf','资源与性能'],['home','回大厅'],['competitor','竞品拆解']],
  src:'本次交付：Docs/build/make_assets.py 可复现'
},

fwOverview: {
  title:'框架总览', type:'Unity 框架 · 01',
  duty:'六层架构：平台 → 网络 → 表现 → 应用 → 规则 → 数据。规则层是纯 C#，可脱离 Unity 单测。',
  sec:[
    {h:'分层职责',items:[
      {tag:'平台层',t:'抖音 SDK：登录、支付、激励视频、录屏分享、埋点'},
      {tag:'网络层',t:'房间服、状态同步、断线重连、反作弊校验'},
      {tag:'表现层',t:'TileView / HandView / TableController / UIFlow / Audio'},
      {tag:'应用层',t:'MatchController：回合调度、计时器、托管、观战'},
      {tag:'规则层',t:'Tile / Wall / Hand / HuChecker / FanCalc / Match 状态机'},
      {tag:'数据层',t:'RuleSet、番型表、场次表、存档'}
    ]},
    {h:'关键约束',items:[
      {tag:'约束',t:'Core 不引用 UnityEngine，保证服务端可复用同一套规则'},
      {tag:'约束',t:'View 只订阅事件，不反向调用规则'},
      {tag:'约束',t:'所有随机只在服务端；客户端只做表现'}
    ]}
  ],
  next:[['fwVersion','技术选型'],['fwData','数据与规则层'],['fwHu','胡牌算法'],['fwFsm','状态机']],
  src:'自研架构设计'
},

fwVersion: {
  title:'技术选型与版本基线', type:'Unity 框架 · 01b',
  duty:'主引擎用团结引擎 1.6.8+（Unity 2022 LTS 的中国特化版），TTSDK 6.9.7 + 新包体格式，2D 玩法走 Built-in。',
  sec:[
    {h:'为什么是团结引擎',items:[
      {tag:'包体',t:'官方口径 60~80%，首包是抖音小游戏的生命线'},
      {tag:'打包',t:'内置抖音打包面板，不用自己拼 TTSDK 与转换脚本'},
      {tag:'Metal',t:'唯一支持 iOS 原生 Metal 的方案（≥1.6.8 + TTSDK ≥6.6.8）'},
      {tag:'调试',t:'真机 FrameDebugger，小游戏最缺的能力'}
    ]},
    {h:'版本基线',items:[
      {tag:'TTSDK',t:'6.9.7（2026-11-16）；6.6.3 起必须新包体，旧 zip 停止维护'},
      {tag:'抖音',t:'≥35.0 调试 / ≥36.5 Metal / ≥39.5 鸿蒙'},
      {tag:'工具',t:'开发者工具 ≥4.4.3，基础库 ≥3.77.0.0'},
      {tag:'模式',t:'含 Unity 产物必须开性能模式，高性能+ 需构建面板勾选'}
    ]},
    {h:'硬约束',items:[
      {tag:'版号',t:'棋牌类必须有版号，没有就别量产美术'},
      {tag:'Native',t:'仅 2021.3.14f1(c1) / 2022.3.34f1(c1) / 团结 1.1.4，版本被钉死'},
      {tag:'真机',t:'Metal 只在 iOS 生效，Editor 验不出性能'}
    ]}
  ],
  next:[['fwPerf','资源与性能'],['fwBudget','性能预算'],['fwDouyin','抖音发行']],
  src:'抖音开放平台：推荐引擎版本 / 引擎选择建议 / 包体格式更新 / iOS Metal / 鸿蒙适配 / SDK 发版记录'
},

fwBudget: {
  title:'性能预算', type:'Unity 框架 · 07b',
  duty:'中端机 60fps = 16.6ms/帧。把预算拆到脚本、UI、动画、提交、GPU，超了就从这里扣。',
  sec:[
    {h:'机型分档',items:[
      {tag:'低端',t:'骁龙 660 / 麒麟 710：30fps，内存 ≤220MB'},
      {tag:'中端',t:'778G / 天玑 900：60fps，≤320MB'},
      {tag:'iOS',t:'iPhone 11+：≤180MB，WebGL 最严，超了会被杀'}
    ]},
    {h:'预算红线',items:[
      {tag:'脚本',t:'Update 总耗时 < 2.0ms，每帧 GC 0 B'},
      {tag:'渲染',t:'DrawCall ≤25（目标 12），SetPass ≤8'},
      {tag:'资源',t:'纹理 ≤40MB，音频 ≤6MB，首包 ≤20MB'},
      {tag:'启动',t:'冷启动到可交互 ≤3s（4G 真机）'}
    ]},
    {h:'必查项',items:[
      {tag:'坑1',t:'手牌用 LayoutGroup → 每帧 Rebuild 2ms，改手动布局'},
      {tag:'坑2',t:'每张牌一个 Canvas → DrawCall 爆炸，统一挂一层'},
      {tag:'坑3',t:'散图不进图集 → 每张 1 DrawCall'},
      {tag:'坑4',t:'实时阴影 / Skybox → 低端机直接跪'}
    ]}
  ],
  next:[['fwDouyin','抖音发行'],['assets','素材规范'],['fwRoadmap','排期']],
  src:'自研性能预算（目标机型与抖音 WebGL 内存限制）'
},

fwPlugins: {
  title:'插件与工具链', type:'Unity 框架 · 07c',
  duty:'能用成熟插件就不手写，但每引一个都要算清人日、包体、WebGL 兼容。首版只装 5 个。',
  sec:[
    {h:'必装五件',items:[
      {tag:'DOTween',t:'所有 UI / 牌面动画，免费商用，~120KB，WebGL 稳定'},
      {tag:'Addressables',t:'分包与 CDN 加载，Unity 官方内置'},
      {tag:'TextMeshPro',t:'中文文案与数字，字体图集 2–4MB'},
      {tag:'Sprite Atlas',t:'34 张牌 + UI 合图，DrawCall 降到 1–2'},
      {tag:'UnityWebRequest',t:'配置 / 榜单 / 公告请求'}
    ]},
    {h:'DOTween 硬规则',items:[
      {tag:'1',t:'同目标先 DOKill，否则连点叠位移'},
      {tag:'2',t:'一律 SetLink(gameObject)，销毁自动杀'},
      {tag:'3',t:'出牌/摸牌用 Sequence，不用协程拼'},
      {tag:'4',t:'暂停 UI 用 SetUpdate(true)，牌桌用默认时基'},
      {tag:'5',t:'换局 / 重连 DOTween.KillAll()'}
    ]},
    {h:'按需与不要引',items:[
      {tag:'按需',t:'UniTask（异步）、Newtonsoft（复杂 JSON）、Cinemachine（仅 3D）'},
      {tag:'不要',t:'FairyGUI、XLua 热更、PlayMaker / Bolt、各种全家桶框架'},
      {tag:'许可',t:'DOTween 免费版可商用；Odin / Feel / SRDebugger 收费'}
    ]}
  ],
  next:[['fwView','表现层与动画'],['fwPerf','资源与性能'],['fwDouyin','抖音发行']],
  src:'DOTween 官方文档 + 抖音 WebGL 包体与兼容实测'
},

fwData: {
  title:'数据与规则层', type:'Unity 框架 · 02',
  duty:'34 种牌 × 4 张 = 136 张；牌用单字节编码，规则用 ScriptableObject 配置，换玩法不改代码。',
  sec:[
    {h:'核心数据',items:[
      {tag:'编码',t:'0–8 万 / 9–17 筒 / 18–26 条 / 27–33 字；物理牌 = Code×4+Copy'},
      {tag:'牌墙',t:'136 张 Fisher-Yates 洗牌，种子由服务端下发'},
      {tag:'手牌',t:'byte[34] 计数 + List&lt;int&gt; 原始 id，便于表现层排序'},
      {tag:'副露',t:'Meld { type, tiles, fromSeat }，杠分 明杠/暗杠/补杠'}
    ]},
    {h:'RuleSet 字段',items:[
      {tag:'玩法',t:'allowChi / needDingque / exchangeThree / laiziCount / multiHu'},
      {tag:'经济',t:'baseScore / maxMultiplier / serviceFee / taxRefund'},
      {tag:'时间',t:'discardSeconds 15 / claimSeconds 12 / autoHost'},
      {tag:'扩展',t:'花牌、癞子、断幺九等通过 flags 位掩码'}
    ]}
  ],
  code:'<span class="cm">// 换玩法只改配置，不改代码</span>\n[CreateAssetMenu(menuName = \"Mahjong/RuleSet\")]\n<span class="kw">public class</span> <span class="ty">RuleSet</span> : ScriptableObject {\n    <span class="kw">public string</span> id;\n    <span class="kw">public bool</span> allowChi, needDingque, exchangeThree;\n    <span class="kw">public int</span> laiziCount, baseScore, maxMultiplier;\n    <span class="kw">public float</span> discardSeconds = 15f, claimSeconds = 12f;\n}',
  codeTitle:'RuleSet 配置',
  next:[['fwHu','胡牌算法'],['fwFsm','状态机']],
  src:'自研 + 常见麻将工程实践'
},

fwHu: {
  title:'胡牌与听牌算法', type:'Unity 框架 · 03',
  duty:'CanHu 判断 3n+2（含七对 / 十三幺），GetTing 遍历 34 张得听口，再结合已现牌算剩余。',
  sec:[
    {h:'算法要点',items:[
      {tag:'拆解',t:'先枚举将牌（34 种），剩下用「刻子优先、顺子其次」递归拆成面子'},
      {tag:'特例',t:'七对（7 对 + 将）、十三幺（13 种幺九各 1 + 一对）单独判'},
      {tag:'复杂度',t:'O(34 × n²)，单次 &lt; 50μs；一局调用几百次完全无压力'},
      {tag:'听牌',t:'13 张逐张 +1 试胡；剩余 = 4 − 自己 − 牌河 − 副露'},
      {tag:'向听',t:'shanten = 8 − 2×面子 − 搭子 − 将，用于 AI 决策'}
    ]},
    {h:'正确性',items:[
      {tag:'测试',t:'用 NUnit 跑 200+ 组已知牌型（含边界：4 张相同、字牌顺子非法）'},
      {tag:'校验',t:'服务端复算，客户端结果只做提示，防止改包直接胡'}
    ]}
  ],
  code:'<span class="cm">// 递归拆面子，核心 20 行</span>\n<span class="kw">static bool</span> Split(byte[] h, <span class="kw">int</span> s) {\n    <span class="kw">while</span> (s &lt; 34 &amp;&amp; h[s] == 0) s++;\n    <span class="kw">if</span> (s == 34) <span class="kw">return true</span>;\n    <span class="kw">if</span> (h[s] &gt;= 3) { h[s]-=3; <span class="kw">bool</span> ok = Split(h,s); h[s]+=3; <span class="kw">if</span>(ok) <span class="kw">return true</span>; }\n    <span class="kw">if</span> (s &lt; 27 &amp;&amp; s%9 &lt;= 6 &amp;&amp; h[s+1]&gt;0 &amp;&amp; h[s+2]&gt;0) {\n        h[s]--; h[s+1]--; h[s+2]--; <span class="kw">bool</span> ok = Split(h,s);\n        h[s]++; h[s+1]++; h[s+2]++; <span class="kw">if</span>(ok) <span class="kw">return true</span>;\n    }\n    <span class="kw">return false</span>;\n}',
  codeTitle:'核心代码 · Split',
  next:[['fwFsm','状态机'],['fwData','数据层'],['ting','听牌界面']],
  src:'自研（标准 3n+2 拆解）'
},

fwFsm: {
  title:'对局状态机', type:'Unity 框架 · 04',
  duty:'Init → Deal → Exchange → Dingque → Draw/Discard → Claim → Hu → Settle 的闭环，可被打断但不可跳步。',
  sec:[
    {h:'状态与迁移',items:[
      {tag:'Init',t:'读 RuleSet、定庄、生成牌墙（服务端种子）'},
      {tag:'Deal',t:'庄 14 / 闲 13，逆时针；下发手牌与余量'},
      {tag:'Draw',t:'牌墙空 → 流局；否则发牌并进入 Discard'},
      {tag:'Claim',t:'收集所有意图 → 按优先级仲裁 → 广播'},
      {tag:'Hu',t:'番型计算 → 即时结算；血流继续，血战转观战'},
      {tag:'Settle',t:'查大叫 / 退税 / 总分 / 战绩 / 分享图'}
    ]},
    {h:'容错',items:[
      {tag:'超时',t:'Discard 超时 → 托管自动出「最安全牌」'},
      {tag:'断线',t:'重连拉快照，补播未看动画，不补指令'},
      {tag:'一致性',t:'每步带 seq，客户端按 seq 丢弃重复帧'}
    ]}
  ],
  code:'<span class="kw">void</span> Enter(MatchState next) {\n    _prev = _state; _state = next; _timer = 0;\n    Events.Publish(<span class="kw">new</span> StateChanged(_prev, next));\n    <span class="kw">switch</span> (next) {\n        <span class="kw">case</span> MatchState.Deal: DealCards(); <span class="kw">break</span>;\n        <span class="kw">case</span> MatchState.Discard: StartTurn(CurrentSeat); <span class="kw">break</span>;\n        <span class="kw">case</span> MatchState.Settle: SettleAll(); <span class="kw">break</span>;\n    }\n}',
  codeTitle:'状态进入',
  next:[['fwNet','网络同步'],['game','对局界面']],
  src:'自研'
},

fwView: {
  title:'表现层与动画', type:'Unity 框架 · 05',
  duty:'2D 俯视 + 高精度牌面是主流；牌用对象池复用，动画全部走统一队列，保证状态可收敛。',
  sec:[
    {h:'场景层级',items:[
      {tag:'结构',t:'Main Camera → TableRoot → SeatRoot×4(Hand/River/Meld) → UIRoot(Canvas)'},
      {tag:'牌',t:'TileView：正面 Sprite + 背面 Sprite + BoxCollider，Bind(tileId) 复用'},
      {tag:'UI',t:'Canvas 拆三层：桌面 / HUD / 弹窗，避免整层重建'}
    ]},
    {h:'动画参数（DOTween）',items:[
      {tag:'发牌',t:'0.06s/张，交错 0.025s，Ease OutQuad'},
      {tag:'出牌',t:'0.18s OutCubic + 0.06s 回弹；最近打出描金'},
      {tag:'胡牌',t:'0.52s 印章 OutQuint，可跳过'}
    ]}
  ],
  code:'<span class="cm">// 动画全部走 DOTween（TileTween 封装）</span>\n<span class="kw">public void</span> PlayDiscard(UnityEngine.RectTransform tile, Vector2 river) {\n    tile.<span class="nm">DOKill</span>();\n    <span class="kw">var</span> seq = DOTween.<span class="nm">Sequence</span>().<span class="nm">SetLink</span>(tile.gameObject);\n    seq.<span class="nm">Append</span>(tile.DOAnchorPos(river, <span class="nm">0.18f</span>).SetEase(Ease.OutCubic))\n       .<span class="nm">Join</span>(tile.DOScale(<span class="nm">0.92f</span>, <span class="nm">0.18f</span>))\n       .<span class="nm">Append</span>(tile.DOScale(<span class="nm">1f</span>, <span class="nm">0.1f</span>).SetEase(Ease.OutBack));\n}',
  codeTitle:'DOTween 出牌',
  next:[['fwPlugins','插件与工具链'],['fwPerf','性能'],['game','对局']],
  src:'自研 + 主流 2D 麻将做法'
},

fwNet: {
  title:'网络与反作弊', type:'Unity 框架 · 06',
  duty:'回合制用状态同步就够：服务端权威，客户端只拿自己的手牌 + 公共信息，所有判定服务端复算。',
  sec:[
    {h:'同步设计',items:[
      {tag:'快照',t:'FrameState{seq, seat, hand[], melds[], wallLeft, deadline}'},
      {tag:'增量',t:'Draw / Discard / Claim / Hu 四类事件，按 seq 顺序应用'},
      {tag:'重连',t:'拉最新快照 + 补播动画；不重放历史指令'}
    ]},
    {h:'反作弊',items:[
      {tag:'洗牌',t:'仅服务端，客户端永远不知道牌墙顺序'},
      {tag:'校验',t:'胡 / 碰 / 杠服务端复算；超时不接受补指令'},
      {tag:'收益',t:'结算在服务端，客户端只显示'},
      {tag:'风控',t:'同 IP 多号、异常胜率、开局秒胡等打点告警'}
    ]}
  ],
  code:'[Serializable] <span class="kw">public class</span> <span class="ty">FrameState</span> {\n    <span class="kw">public int</span> seq, seat, wallLeft;\n    <span class="kw">public long</span> deadline;      <span class="cm">// 服务器毫秒</span>\n    <span class="kw">public int</span>[] hand;         <span class="cm">// 仅本人</span>\n    <span class="kw">public int</span>[] melds;\n}\n<span class="kw">public class</span> <span class="ty">Command</span> { <span class="kw">public string</span> type; <span class="kw">public int</span> tileId, seq; }',
  codeTitle:'协议定义',
  next:[['fwPerf','性能'],['fwDouyin','发行']],
  src:'自研'
},

fwPerf: {
  title:'资源与性能', type:'Unity 框架 · 07',
  duty:'麻将瓶颈在 UI 重建与 GC：牌面进图集、Canvas 分层、手牌对象池，目标中端机 60 FPS。',
  sec:[
    {h:'渲染',items:[
      {tag:'图集',t:'牌面 2048×2048，DrawCall ≤ 6'},
      {tag:'Canvas',t:'桌面 / HUD / 弹窗 三层，动态元素单独一层'},
      {tag:'对象池',t:'手牌、牌河、飘字全部池化，禁止每帧 Instantiate'}
    ]},
    {h:'内存与包体',items:[
      {tag:'分包',t:'Addressables：大厅 / 对局 / 语音三包，首包 &lt; 20MB'},
      {tag:'纹理',t:'ASTC 6×6，UI 图集不开 mipmap'},
      {tag:'音频',t:'Streaming + 单声道，语音报牌按需下载'}
    ]},
    {h:'验收',items:[
      {tag:'指标',t:'中端机 55 FPS+；一局 GC Alloc &lt; 30KB；冷启动 &lt; 3s'}
    ]}
  ],
  next:[['fwBudget','性能预算'],['fwDouyin','抖音发行'],['assets','素材规范']],
  src:'自研性能预算'
},

fwDouyin: {
  title:'抖音小游戏发行', type:'Unity 框架 · 08',
  duty:'WebGL 包 + 抖音 SDK：即点即玩、短视频导流、录屏分享是三个关键增长点。',
  sec:[
    {h:'工程设置',items:[
      {tag:'构建',t:'WebGL + IL2CPP + 代码裁剪 High；纹理 ASTC / ETC2'},
      {tag:'包体',t:'首包 &lt; 20MB，其余 CDN 分包，进对局前预下载'},
      {tag:'适配',t:'横屏 16:9 基准，安全区兼容 20:9'}
    ]},
    {h:'能力接入',items:[
      {tag:'登录',t:'抖音授权 → 静默 openId，与账号系统绑定'},
      {tag:'广告',t:'激励视频：领铜钱 / 复活 / 翻倍结算'},
      {tag:'分享',t:'录屏 + 战绩卡 + 房号邀请'},
      {tag:'复访',t:'侧边栏、订阅消息、排行榜'}
    ]},
    {h:'上架',items:[
      {tag:'流程',t:'建应用 → 传包 → 审核（玩法/版号/隐私）→ 灰度 → 全量'},
      {tag:'投放',t:'3 秒内出现「胡牌 + 倍数」，素材即玩法'}
    ]}
  ],
  next:[['fwRoadmap','排期'],['competitor','竞品']],
  src:'抖音小游戏开放平台通用流程'
},

fwRoadmap: {
  title:'开发排期', type:'Unity 框架 · 09',
  duty:'单人全职 10 周：W1 规则、W2 状态机+AI、W3 对局 UI、W4 闭环、W5 服务端、W6 弱网、W7 打磨、W8 抖音、W9 性能、W10 提审。',
  sec:[
    {h:'周计划',items:[
      {tag:'W1-2',t:'Tile/Wall/Hand/CanHu/听牌/番型 + 状态机 + AI，单机四人自动对局'},
      {tag:'W3-4',t:'手牌/牌河/操作条/大厅/场次/匹配/结算，完整闭环 Demo'},
      {tag:'W5-6',t:'房间服 + 对局服 + 结算 + 断线重连 + 托管 + 反作弊'},
      {tag:'W7',t:'动画/音效/手感打磨，手感验收 5 条红线'},
      {tag:'W8-9',t:'抖音接入 + 分包 + 首包优化 + 低端机 30fps'},
      {tag:'W10',t:'提审材料、灰度 10% → 50% → 100%'}
    ]},
    {h:'人力与风险',items:[
      {tag:'人力',t:'客户端 1 / 服务端 1 / 美术 1 / 策划 0.5'},
      {tag:'风险',t:'版号 3–6 个月，是最大不确定项；先内部 Demo + 备料'},
      {tag:'风险',t:'各地规则差异 → RuleSet 配置化，先做一个省'},
      {tag:'风险',t:'审核驳回（棋牌）→ 去真钱元素，提前对照规范'}
    ]}
  ],
  next:[['fwDouyin','发行'],['competitor','竞品'],['fwBudget','预算']],
  src:'自研排期（含版号风险假设）'
},

competitor: {
  title:'抖音竞品拆解', type:'调研 · 11.19',
  duty:'抖音上五类麻将做法：沉浸 3D（云隐）、玩法矩阵（欢乐麻将）、地方小游戏（微乐）、段位社交（雀王）、roguelike 改造（悖论矩阵）。',
  sec:[
    {h:'各自做法',items:[
      {tag:'云隐',t:'3D 房间 + 牌桌可转 + 单人练习 / 好友房 + 听牌助手 + 语音报牌'},
      {tag:'欢乐麻将',t:'血流/血战/红中/换三张/推倒胡矩阵；豆子分档场次；排位、组队、商城、赏金令'},
      {tag:'微乐四川麻将',t:'抖音小游戏；麻将馆四种玩法；变牌/赖子；缺一门；真人牌局短视频运营'},
      {tag:'雀王',t:'账号 + 初心→雀王段位；AI 难度系数；实时聊天与世界频道'},
      {tag:'悖论矩阵',t:'麻将 + 城邦 + 海克斯，把胡牌做成 build 构筑'}
    ]},
    {h:'可借鉴',items:[
      {tag:'沉浸',t:'把「坐在牌桌边」的空间感做出来，录屏天然适合抖音'},
      {tag:'留存',t:'听牌助手 + 番型解释降低新手门槛'},
      {tag:'传播',t:'结算战绩卡 + 房号邀请，形成自传播闭环'},
      {tag:'差异',t:'先做透一个省的规则，再叠加 roguelike 模式做差异'}
    ]}
  ],
  next:[['fwRoadmap','排期'],['home','回大厅'],['assets','素材']],
  src:'抖音视频检索（2026-11-19）：云隐 / 欢乐麻将 / 微乐四川麻将 / 雀王 / VbieCoding 悖论矩阵'
}
});

