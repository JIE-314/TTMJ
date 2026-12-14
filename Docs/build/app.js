/* ================= 麻将游戏原型 · 核心 ================= */
const S = { view:'home', bagTab:'tile', modeTab:'blood', land:false, hist:[], seen:{} };

const NAMES = {
  home:'首页大厅', profile:'个人主页', settings:'设置', components:'通用组件规范', assets:'素材与规范',
  modeSelect:'玩法与场次', matching:'匹配中', exchange:'换三张', dingque:'定缺', friendRoom:'好友房',
  game:'对局主界面', claim:'吃碰杠胡', ting:'听牌助手', settle:'结算', fanList:'番型图鉴',
  bag:'背包', shop:'商店', chest:'宝箱与抽奖', signin:'七日签到', quest:'任务', rank:'段位',
  leaderboard:'排行榜', activity:'活动',
  fwOverview:'框架总览', fwVersion:'技术选型', fwData:'数据与规则层', fwHu:'胡牌与听牌算法', fwFsm:'对局状态机',
  fwView:'表现层与动画', fwNet:'网络与反作弊', fwPerf:'资源与性能', fwBudget:'性能预算', fwPlugins:'插件与工具链',
  fwDouyin:'抖音小游戏发行', fwRoadmap:'开发排期', competitor:'抖音竞品拆解'
};
const BAG_NAMES = { tile:'牌面', back:'牌背', cloth:'桌布', effect:'胡牌特效' };
const PARENT = {
  profile:'home', settings:'home', components:'home', assets:'home', fanList:'home', bag:'home',
  shop:'home', chest:'home', signin:'home', quest:'home', rank:'home', leaderboard:'home', activity:'home',
  modeSelect:'home', matching:'modeSelect', exchange:'modeSelect', dingque:'modeSelect', friendRoom:'modeSelect',
  game:'matching', claim:'game', ting:'game', settle:'game',
  fwOverview:'home', fwVersion:'fwOverview', fwData:'fwOverview', fwHu:'fwOverview', fwFsm:'fwOverview', fwView:'fwOverview',
  fwNet:'fwOverview', fwPerf:'fwOverview', fwBudget:'fwPerf', fwPlugins:'fwView', fwDouyin:'fwOverview', fwRoadmap:'fwOverview', competitor:'home'
};
const WIDE = new Set(['assets','fwOverview','fwVersion','fwData','fwHu','fwFsm','fwView','fwNet','fwPerf','fwBudget','fwPlugins','fwDouyin','fwRoadmap','competitor']);
const GAME_VIEWS = new Set(['game','claim','ting','settle']);

const SCREENS = {};
const DOCS = {};

/* ---------- 素材路径 ---------- */
const UI = p => 'Assets/Mahjong/Art/UI/' + p + '.png';
const TILEP = p => 'Assets/Mahjong/Art/Tiles/' + p + '.png';
const ART = {
  bg: UI('大厅背景'), cloth: UI('桌布纹理'), tileZhong: UI('麻将牌_红中_透明'),
  tileFa: UI('麻将牌_發_透明'), back: UI('牌背_透明'), hu: UI('胡字特效_透明'),
  frame: UI('头像框_透明'), medal: UI('段位徽章_透明'), settle: UI('结算底板'), banner: UI('活动横幅')
};

/* ---------- 牌面渲染 ---------- */
const CN = ['','一','二','三','四','五','六','七','八','九'];
const PIP_LAYOUT = {
  1:[[50,50]], 2:[[50,27],[50,73]], 3:[[30,26],[70,26],[50,74]],
  4:[[30,29],[70,29],[30,71],[70,71]],
  5:[[28,27],[72,27],[50,50],[28,73],[72,73]],
  6:[[31,22],[69,22],[31,50],[69,50],[31,78],[69,78]],
  7:[[25,25],[75,25],[25,50],[75,50],[25,75],[75,75],[50,50]],
  8:[[30,16],[70,16],[30,38],[70,38],[30,62],[70,62],[30,84],[70,84]],
  9:[[24,22],[50,22],[76,22],[24,50],[50,50],[76,50],[24,78],[50,78],[76,78]]
};
const HONOR = { z1:['東','blue'], z2:['南','blue'], z3:['西','blue'], z4:['北','blue'],
                z5:['中','red'], z6:['發','green'], z7:['','blue'] };

function tileHTML(code, o) {
  o = o || {};
  const w = o.w || 26, cls = o.cls || '';
  const style = `--w:${w}px;${o.style || ''}`;
  const wrap = inner => `<div class="tile ${cls}" style="${style}">${inner}</div>`;
  if (code === 'back') return wrap('');
  const t = code[0], n = Number(code.slice(1));
  if (t === 'w') {
    return wrap(`<div class="tf"><span class="tn">${CN[n]}</span><span class="tw">萬</span></div>`);
  }
  if (t === 'd') {
    const ps = n === 1 ? w * .50 : n <= 4 ? w * .31 : n <= 6 ? w * .25 : w * .19;
    const pips = (PIP_LAYOUT[n] || []).map(([x, y]) =>
      `<i class="pip" style="left:${x}%;top:${y}%;--ps:${ps}px"></i>`).join('');
    return wrap(`<div class="pips">${pips}</div>`);
  }
  if (t === 'b') {
    if (n === 1) return wrap('<div class="bird"><i class="b1"></i><i class="b2"></i><i class="b3"></i><i class="b4"></i></div>');
    const h = n <= 3 ? w * .52 : n <= 6 ? w * .36 : w * .27;
    const sticks = (PIP_LAYOUT[n] || []).map(([x, y]) =>
      `<i class="stick" style="left:${x}%;top:${y}%;--h:${h}px"></i>`).join('');
    return wrap(`<div class="pips">${sticks}</div>`);
  }
  if (code === 'z7') return wrap('<div class="blank"></div>');
  const [ch, color] = HONOR[code] || ['', 'blue'];
  return wrap(`<div class="honor ${color}">${ch}</div>`);
}

const handHTML = (codes, w, opts) => codes.map(c => tileHTML(c, Object.assign({ w }, opts || {}))).join('');
const backRow = (n, w) => Array.from({length: n}, () => tileHTML('back', { w })).join('');

/* ---------- 通用小件 ---------- */
const sbar = () => `<div class="sbar"><span>9:41</span><span>5G ▮▮▮</span></div>`;
const ph = (title, right) => `<div class="ph"><div class="bk" data-back>‹</div><div class="ttl">${title}</div>
  <div class="right">${right || ''}</div></div>`;
const dock = (active) => `<div class="dock">
  ${[['hall','◈','麻将馆'],['shop','◉','商城'],['bag','▤','背包'],['quest','✦','任务'],['profile','☺','我的']]
    .map(([k, ic, nm]) => `<div class="dk ${active === k ? 'on' : ''}" data-go="${k === 'hall' ? 'home' : k}">
      <span class="ic">${ic}</span>${nm}${k === 'quest' ? '<i class="reddot"></i>' : ''}</div>`).join('')}
</div>`;
const avt = (o) => {
  o = o || {};
  const size = o.size || 46, label = o.label || '玩家';
  return `<div class="avt" style="width:${size}px;height:${size}px;font-size:${Math.max(8, size * .2)}px"
    ${o.go ? `data-go="${o.go}"` : ''}>${label}<img src="${ART.frame}" alt=""></div>`;
};

/* ---------- 跳转 / 渲染 ---------- */
function go(v) {
  if (!SCREENS[v] && !WIDE.has(v)) return;
  if (S.view !== v) S.hist.push(S.view);
  S.view = v;
  if (GAME_VIEWS.has(v)) { S.land = true; }
  else if (WIDE.has(v)) { S.land = false; }
  else if (S.view !== 'game') { S.land = false; }
  render();
  try { history.replaceState(null, '', '#' + v); } catch (e) {}
}
function back() {
  const p = S.hist.pop();
  S.view = p || 'home';
  if (GAME_VIEWS.has(S.view)) S.land = true; else S.land = false;
  render();
}
function crumbChain(v) {
  const arr = []; let x = v; let guard = 0;
  while (x && guard++ < 12) { arr.unshift(x); x = PARENT[x]; }
  return arr;
}
function nameOf(v) { return v === 'bag' ? '背包 · ' + BAG_NAMES[S.bagTab] : (NAMES[v] || v); }

const phoneEl = document.getElementById('phone');
const boardEl = document.getElementById('board');
const screenEl = document.getElementById('screen');
const docEl = document.getElementById('doc');
const crumbEl = document.getElementById('crumbs');

function renderCrumbs() {
  const parts = [];
  crumbChain(S.view).forEach((v, i, arr) => {
    if (i) parts.push('<span class="sep">›</span>');
    parts.push(i === arr.length - 1 ? `<span class="now">${nameOf(v)}</span>`
      : `<span class="c" data-crumb="${v}">${nameOf(v)}</span>`);
  });
  crumbEl.innerHTML = parts.join('');
}

function renderDoc() {
  const key = S.view === 'bag' ? 'bag-' + S.bagTab : S.view;
  const d = DOCS[key] || DOCS.home;
  const path = crumbChain(S.view).map(v => `<span class="c" data-crumb="${v}">${nameOf(v)}</span>`)
    .join('<span style="color:#5d7466"> › </span>');
  const secs = (d.sec || []).map(s => {
    const items = s.items.map(it => `<li>${it.tag ? `<span class="tg">${it.tag}</span>` : ''}${it.t}</li>`).join('');
    return `<div class="sec"><h3>${s.h}</h3><ul>${items}</ul></div>`;
  }).join('');
  const flows = (d.next || []).map(n => `<span class="f" data-crumb="${n[0]}">${n[1]}</span>`).join('<span class="ar">→</span>');
  docEl.innerHTML = `<h2>${d.title}<span class="dtype">${d.type}</span></h2>
    <div class="path">入口路径：${path}</div>
    <div class="duty">${d.duty}</div>${secs}
    ${(d.code ? `<div class="sec"><h3>${d.codeTitle || '关键代码'}</h3><div class="code">${d.code}</div></div>` : '')}
    ${flows ? `<div class="sec"><h3>下一步可去</h3><div class="flow">${flows}</div></div>` : ''}
    <div class="src">${d.src}</div>`;
}

function render() {
  const wide = WIDE.has(S.view);
  phoneEl.style.display = wide ? 'none' : 'flex';
  boardEl.classList.toggle('show', wide);
  phoneEl.classList.toggle('land', S.land);
  if (wide) {
    const fn = SCREENS[S.view];
    boardEl.innerHTML = fn ? fn() : '<div class="lead">页面开发中</div>';
  } else {
    const fn = SCREENS[S.view] || SCREENS.home;
    screenEl.innerHTML = fn();
    screenEl.scrollTop = 0;
  }
  renderCrumbs(); renderDoc();
}

/* ---------- 提示 ---------- */
let toastTimer = null;
function showToast(msg) {
  let box = document.querySelector('.toast');
  if (box) box.remove();
  const t = document.createElement('div');
  t.className = 'toast';
  t.textContent = msg;
  t.style.cssText = `position:fixed;left:50%;top:50%;transform:translate(-50%,-50%);z-index:60;
    background:rgba(8,16,12,.94);border:1px solid rgba(224,180,99,.5);color:#f3e8d1;font-size:12px;
    padding:9px 16px;border-radius:8px;box-shadow:0 10px 30px rgba(0,0,0,.6);pointer-events:none;
    transition:opacity .25s`;
  document.body.appendChild(t);
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => { t.style.opacity = '0'; setTimeout(() => t.remove(), 260); }, 1500);
}

/* ---------- 索引 ---------- */
const INDEX = [
  ['大厅与入口', [
    ['home','首页大厅','统一入口 / 资源 / 玩法 / 活动'],
    ['profile','个人主页','段位 / 战绩 / 装扮'],
    ['settings','设置','音效 / 报牌 / 托管 / 画质'],
    ['components','通用组件规范','按钮 / 弹窗 / 红点 / 数字'],
    ['assets','素材与规范','AI 素材 + 程序化牌面']
  ]],
  ['玩法与开局', [
    ['modeSelect','玩法与场次','血战 / 血流 / 红中 / 换三张'],
    ['exchange','换三张','开局三张互换'],
    ['dingque','定缺','缺一门才能胡'],
    ['matching','匹配中','取消 / 预计时间 / 重连'],
    ['friendRoom','好友房','房间号 / 密码 / 规则']
  ]],
  ['对局', [
    ['game','对局主界面','横屏四人 / 牌河 / 手牌'],
    ['claim','吃碰杠胡','操作窗口与优先级'],
    ['ting','听牌助手','听口 / 剩余张数'],
    ['settle','结算','番型明细 / 倍数 / 分享'],
    ['fanList','番型图鉴','广东 / 四川 / 国标']
  ]],
  ['养成与商业', [
    ['bag|tile','背包 · 牌面','牌面皮肤分类'],
    ['bag|back','背包 · 牌背','牌背皮肤'],
    ['bag|cloth','背包 · 桌布','牌桌外观'],
    ['bag|effect','背包 · 胡牌特效','胡牌演出'],
    ['shop','商店','豆子 / 礼包 / 广告领豆'],
    ['chest','宝箱与抽奖','单抽 / 十连'],
    ['signin','七日签到','7 格领取'],
  ]],
  ['社交与系统', [
    ['quest','任务','每日 / 每周 / 成长'],
    ['rank','段位','初心 → 雀王'],
    ['leaderboard','排行榜','6 类榜单'],
    ['activity','活动','节日 / 联动 / 赛事']
  ]],
  ['Unity 框架', [
    ['fwOverview','框架总览','分层 / 模块 / 数据流'],
    ['fwVersion','技术选型','团结引擎 / TTSDK / 版本基线'],
    ['fwData','数据与规则层','Tile / Wall / RuleSet'],
    ['fwHu','胡牌与听牌算法','递归拆解 / 34 张遍历'],
    ['fwFsm','对局状态机','发牌 → 摸打 → 结算'],
    ['fwView','表现层与动画','场景层级 / 动画曲线'],
    ['fwNet','网络与反作弊','状态同步 / 校验'],
    ['fwPerf','资源与性能','图集 / 对象池 / 分包'],
    ['fwBudget','性能预算','帧预算 / 机型分档 / 红线'],
    ['fwPlugins','插件与工具链','DOTween / 分包 / 该不该引'],
    ['fwDouyin','抖音小游戏发行','包体 / SDK / 买量素材'],
    ['fwRoadmap','开发排期','10 周里程碑拆解'],
    ['competitor','抖音竞品拆解','5 个案例的做法']
  ]]
];

function buildIndex() {
  const box = document.getElementById('indexBody');
  box.innerHTML = INDEX.map(g => `<div class="dgroup">${g[0]}</div>` + g[1].map(it => {
    const spec = it[0];
    const on = spec.indexOf('|') >= 0 ? (S.view === 'bag' && 'bag|' + S.bagTab === spec) : S.view === spec;
    return `<div class="ditem ${on ? 'on' : ''}" data-idx="${spec}">${it[1]}<span class="m">${it[2]}</span></div>`;
  }).join('')).join('');
  box.querySelectorAll('[data-idx]').forEach(el => {
    el.onclick = () => {
      const spec = el.dataset.idx;
      if (spec.indexOf('|') >= 0) { S.view = 'bag'; S.bagTab = spec.split('|')[1]; }
      else go(spec);
      if (spec.indexOf('|') >= 0) render();
      document.getElementById('mask').classList.remove('show');
    };
  });
}
