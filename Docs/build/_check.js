
/* ===== app.js ===== */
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

/* ===== screens_lobby.js ===== */
/* ================= A · 大厅 / 玩法 / 开局 ================= */
Object.assign(SCREENS, {

home() {
  return `
  <div style="position:relative;min-height:100%">
    <div style="position:absolute;inset:0;background:url('${ART.bg}') center top/cover no-repeat"></div>
    <div style="position:absolute;inset:0;background:linear-gradient(180deg,rgba(6,12,9,.62) 0%,rgba(6,12,9,.30) 30%,rgba(8,15,11,.92) 72%,#080f0b 100%)"></div>
    <div style="position:relative">
      ${sbar}
      <div class="pagewrap" style="padding-top:0">
        <div class="hallhead">
          ${avt({ go:'profile', label:'阿飞' })}
          <div class="who">
            <div class="nm">阿飞 <span class="rank">雀士 II</span></div>
            <div class="exp"><i style="width:46%"></i></div>
            <div class="tiny">Lv.18 · 经验 460 / 1000 · 今日 +38 番</div>
          </div>
          <div class="gear" data-go="settings">⚙</div>
        </div>
        <div class="curbar">
          <span class="cur" data-go="shop">铜钱 8,820 <b>＋</b></span>
          <span class="cur" data-go="shop">钻石 66 <b>＋</b></span>
          <span class="cur" data-go="friendRoom">房卡 12 <b>＋</b></span>
        </div>

        <div class="card" style="background:linear-gradient(140deg,rgba(42,74,58,.94),rgba(17,29,22,.94));
             border-color:rgba(224,180,99,.38);padding:13px">
          <div class="row between">
            <div>
              <div style="font-size:16px;font-weight:700;letter-spacing:1px">血战到底</div>
              <div class="tiny" style="margin-top:3px">4 人 · 定缺 · 三家胡牌或摸完牌结束</div>
            </div>
            <span class="tag gold">本周主推</span>
          </div>
          <div class="row" style="margin-top:9px;gap:5px;flex-wrap:wrap">
            <span class="tag jade" data-go="modeSelect">血流成河</span>
            <span class="tag" data-go="modeSelect">红中血流</span>
            <span class="tag" data-go="modeSelect">换三张</span>
            <span class="tag" data-go="modeSelect">推倒胡</span>
            <span class="tag" data-go="modeSelect">好友房</span>
          </div>
          <div class="btn gold wide" style="margin-top:11px" data-go="modeSelect">
            快速开始 · 初级场 3,000
          </div>
        </div>

        <div class="row" style="gap:7px;margin-bottom:10px">
          ${[['初级场','3,000','新人首选',''],['中级场','30,000','需 Lv.15',''],['高级场','300,000','需 Lv.30','lock']]
            .map(([n, b, tip, lk]) => `
            <div class="card ${lk}" style="flex:1;margin:0;padding:9px;text-align:center" data-go="modeSelect">
              <div style="font-size:11.5px;color:#dfe9de">${n}</div>
              <div style="font-size:14px;color:var(--gold2);font-weight:700;margin:2px 0">${b}</div>
              <div class="tiny" style="font-size:9px">${tip}</div>
            </div>`).join('')}
        </div>

        <div style="border-radius:12px;overflow:hidden;border:1px solid var(--line);margin-bottom:10px;
             position:relative" data-go="activity">
          <img src="${ART.banner}" style="width:100%;display:block">
          <div style="position:absolute;left:10px;bottom:8px;font-size:11px;color:#f5e9cd;
               text-shadow:0 1px 4px #000">国潮雀神赛 · 赢限定牌背</div>
        </div>

        <div class="grid3" style="margin-bottom:10px">
          ${[['✦','任务','quest','红点'],['◷','签到','signin',''],['♛','段位','rank',''],
             ['▥','排行','leaderboard',''],['✉','好友房','friendRoom',''],['❖','活动','activity','']]
            .map(([ic, nm, to, dot]) => `
            <div class="item" style="padding:9px 6px" data-go="${to}">
              ${dot ? '<i class="reddot" style="right:8px;top:5px"></i>' : ''}
              <div style="font-size:16px;color:var(--gold2);line-height:1.2">${ic}</div>
              <div class="nm3" style="margin-top:3px">${nm}</div>
            </div>`).join('')}
        </div>

        <div class="card" data-go="rank" style="padding:10px">
          <div class="row" style="gap:10px">
            <img src="${ART.medal}" style="width:56px;height:56px;object-fit:contain">
            <div style="flex:1">
              <div class="row between"><span style="font-size:12px">当前段位 · <b style="color:var(--gold2)">雀士 II</b></span>
                <span class="tiny">距雀杰还差 2★</span></div>
              <div class="exp" style="margin:7px 0 2px"><i style="width:62%"></i></div>
              <div class="tiny">近 20 局：11 胜 9 负 · 平均 1.8 番 · 点炮率 12%</div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
  ${dock('hall')}`;
},

profile() {
  return `${sbar}<div class="pagewrap">
    ${ph('个人主页','<span class="tiny">编辑</span>')}
    <div class="card" style="text-align:center;padding:16px 12px">
      <div style="display:flex;justify-content:center">${avt({ size:82, label:'阿飞' })}</div>
      <div style="font-size:15px;margin-top:8px">阿飞</div>
      <div class="tiny" style="margin-top:2px">ID 8823 4412 · 深圳 · 加入 128 天</div>
      <div class="row" style="justify-content:center;gap:6px;margin-top:8px">
        <span class="tag gold">雀士 II ★★</span><span class="tag jade">胜率 55%</span><span class="tag">魅力 1,260</span>
      </div>
      <div class="row" style="margin-top:12px;gap:6px">
        ${[['胜局','214'],['自摸','96'],['最高番','48'],['场均','1.8']].map(([k,v])=>`
          <div style="flex:1;background:rgba(8,16,12,.5);border:1px solid var(--line);border-radius:8px;padding:6px 2px">
            <div style="font-size:14px;color:var(--gold2)">${v}</div><div class="tiny">${k}</div></div>`).join('')}
      </div>
    </div>

    <div class="card">
      <h4>最近战绩</h4>
      ${[['血战到底 · 中级场','自摸 · 清一色','+38,000','win'],['血流成河 · 初级场','点炮 · 断幺九','-6,000','lose'],
         ['血战到底 · 初级场','胡牌 · 一条龙','+12,000','win']].map(([m, r, v, t])=>`
        <div class="row between" style="padding:6px 0;border-bottom:1px dashed rgba(255,255,255,.05)">
          <div><div style="font-size:11.5px">${m}</div><div class="tiny">${r}</div></div>
          <span style="font-size:12px;color:${t==='win'?'#7fe0b0':'#f0a091'}">${v}</span>
        </div>`).join('')}
    </div>

    <div class="card" data-go="bag">
      <h4>当前装扮</h4>
      <div class="row" style="gap:8px">
        ${[['牌面','国潮金'],['牌背','竹影'],['桌布','墨绿绒'],['特效','金印']].map(([k,v])=>`
          <div style="flex:1;text-align:center">
            <div style="height:44px;display:flex;align-items:center;justify-content:center">
              ${k==='牌面'?tileHTML('z5',{w:26}):k==='牌背'?tileHTML('back',{w:24}):`<span style="font-size:20px">▦</span>`}
            </div>
            <div class="tiny">${k} · ${v}</div>
          </div>`).join('')}
      </div>
      <div class="btn wide" style="margin-top:8px" data-go="bag">去背包更换</div>
    </div>

    <div class="card">
      <h4>称号与成就</h4>
      <div class="row" style="gap:6px;flex-wrap:wrap">
        ${['一炮三响','杠上开花','海底捞月','十三幺','天胡'].map(x=>`<span class="tag gold">${x}</span>`).join('')}
      </div>
    </div>
  </div>`;
},

settings() {
  return `${sbar}<div class="pagewrap">
    ${ph('设置','')}
    ${[['音效','牌声、碰撞、胡牌音效','on'],['背景音乐','大厅与牌桌 BGM','on'],
       ['语音报牌','「碰」「胡」真人语音','on'],['自动托管','超时 15 秒自动出牌','off'],
       ['震动反馈','放炮、胡牌震动','on'],['高帧率模式','对局 60 FPS','on'],
       ['仅 Wi-Fi 下载','语音与特效资源','off']].map(([k,d,v])=>`
      <div class="card" style="padding:10px 12px">
        <div class="row between"><div><div style="font-size:12px">${k}</div><div class="tiny">${d}</div></div>
          <span class="tag ${v==='on'?'jade':''}">${v==='on'?'已开启':'已关闭'}</span></div>
      </div>`).join('')}
    <div class="card">
      <h4>账号与缓存</h4>
      <div class="row between" style="font-size:11.5px;padding:4px 0"><span>当前账号</span><span class="tiny">阿飞 · 88234412</span></div>
      <div class="row between" style="font-size:11.5px;padding:4px 0"><span>资源缓存</span><span class="tiny">412 MB</span></div>
      <div class="row between" style="font-size:11.5px;padding:4px 0"><span>版本</span><span class="tiny">1.0.0 (2026.11)</span></div>
      <div class="row" style="gap:8px;margin-top:8px">
        <div class="btn sm" data-act="toast:缓存已清理">清理缓存</div>
        <div class="btn sm" data-act="toast:已复制用户 ID">复制 ID</div>
        <div class="btn sm red" data-act="toast:已退出登录（演示）">退出登录</div>
      </div>
    </div>
  </div>`;
},

modeSelect() {
  const rows = {
    blood: [['新手场','1,000','Lv.1','4 人',true],['初级场','3,000','Lv.5','4 人',true],
            ['中级场','30,000','Lv.15','4 人',false],['高级场','300,000','Lv.30','4 人',false]],
    flow:  [['体验场','2,000','Lv.1','4 人',true],['标准场','20,000','Lv.10','4 人',true],
            ['大师场','200,000','Lv.25','4 人',false]],
    hong:  [['红中场','5,000','Lv.3','4 人',true],['红中高倍','50,000','Lv.18','4 人',false]]
  };
  const list = rows[S.modeTab] || rows.blood;
  return `${sbar}<div class="pagewrap">
    ${ph('玩法与场次','<span class="tiny">规则说明</span>')}
    <div class="tabs">
      ${[['blood','血战到底'],['flow','血流成河'],['hong','红中血流']].map(([k,n])=>
        `<div class="tab ${S.modeTab===k?'on':''}" data-tab="modeTab:${k}">${n}</div>`).join('')}
    </div>
    <div class="card" style="padding:10px 12px;border-color:rgba(224,180,99,.28)">
      <div class="tiny" style="color:#cfdccf;line-height:1.7">
        <b style="color:var(--gold2)">玩法要点</b><br>
        定缺一门花色，缺牌未打完不能胡；三家胡牌或牌墙摸完结束；支持碰、杠、胡，不支持吃。
      </div>
    </div>
    ${list.map(([n,b,lv,p,ok])=>`
      <div class="card ${ok?'':'lock'}" style="padding:11px 12px" ${ok?'data-go="matching"':''}>
        <div class="row between">
          <div><div style="font-size:12.5px">${n}</div>
            <div class="tiny">底分 ${b} · ${lv} · ${p}</div></div>
          <div style="text-align:right">
            <div style="color:var(--gold2);font-size:12px">奖池 ${b}</div>
            <div class="tiny">${ok?'可进入':'等级不足'}</div>
          </div>
        </div>
      </div>`).join('')}
    <div class="row" style="gap:8px;margin-top:4px">
      <div class="btn wide" data-go="exchange">换三张设置</div>
      <div class="btn wide" data-go="dingque">定缺演示</div>
    </div>
    <div class="btn gold wide" style="margin-top:9px" data-go="matching">开始匹配</div>
  </div>`;
},

matching() {
  return `${sbar}<div class="pagewrap" style="text-align:center">
    ${ph('匹配中','<span class="tiny">取消</span>')}
    <div style="padding:14px 0 4px">
      <div style="font-size:13px;color:var(--gold2)">正在为你寻找牌友…</div>
      <div class="tiny" style="margin-top:3px">血战到底 · 初级场 3,000 · 预计 8 秒</div>
    </div>
    <div class="card" style="padding:18px 12px">
      <div class="row" style="justify-content:center;gap:10px">
        ${[['你','阿飞'],['已找到','雀友_77'],['搜索中','…'],['搜索中','…']].map(([st,nm])=>`
          <div style="text-align:center">
            <div class="avt" style="width:52px;height:52px;margin:0 auto;opacity:${st==='搜索中'?'.55':'1'}">
              ${st==='搜索中'?'<span style="font-size:20px">＋</span>':nm}
            </div>
            <div class="tiny" style="margin-top:4px">${st==='搜索中'?'匹配中':nm}</div>
          </div>`).join('')}
      </div>
      <div class="tiny" style="margin-top:14px">段位差距 ≤ 2 星 · 同场次优先</div>
    </div>
    <div class="card" style="text-align:left">
      <h4>匹配规则</h4>
      <ul style="list-style:none;font-size:11.5px;color:#c8d6c9;line-height:1.8">
        <li>· 优先同段位、同场次；超过 12 秒放宽 1 个段位</li>
        <li>· 连续取消 3 次进入 60 秒冷却</li>
        <li>· 断线 90 秒内可重连回原局</li>
      </ul>
    </div>
    <div class="btn wide" data-act="toast:已取消匹配">取消匹配</div>
  </div>`;
},

exchange() {
  const hand = ['w2','w3','w5','d4','d6','d8','b1','b3','b6','b9','z5','z3','z7','w9'];
  return `${sbar}<div class="pagewrap">
    ${ph('换三张','<span class="tiny">15s</span>')}
    <div class="card" style="padding:10px 12px">
      <div class="tiny" style="color:#cfdccf">选择 <b style="color:var(--gold2)">3 张同花色</b> 手牌，与对家交换；点击牌面即可选中。</div>
    </div>
    <div class="card">
      <h4>我的手牌（已选 3 张）</h4>
      <div style="display:flex;gap:3px;flex-wrap:wrap">
        ${handHTML(hand, 30, { cls:'pick' })}
      </div>
      <div class="row between" style="margin-top:10px">
        <span class="tiny">已选：六筒 · 八筒 · 九条</span>
        <span class="tag jade">有效选择</span>
      </div>
    </div>
    <div class="card">
      <h4>交换方向</h4>
      <div class="row" style="gap:8px">
        ${['逆时针（默认）','顺时针'].map((x,i)=>`<div class="btn sm ${i===0?'gold':''}" style="flex:1">${x}</div>`).join('')}
      </div>
    </div>
    <div class="btn gold wide" data-go="dingque">确认交换 · 进入定缺</div>
  </div>`;
},

dingque() {
  const counts = [['万', 5, 'w'], ['筒', 4, 'd'], ['条', 4, 'b']];
  return `${sbar}<div class="pagewrap">
    ${ph('定缺','<span class="tiny">15s</span>')}
    <div class="card" style="text-align:center;padding:12px">
      <div style="font-size:13px;color:var(--gold2)">请选择一门花色作为「缺门」</div>
      <div class="tiny" style="margin-top:4px">缺牌未打完前不能胡牌</div>
    </div>
    <div class="row" style="gap:8px;margin-bottom:10px">
      ${counts.map(([n,c,k])=>`
        <div class="card" style="flex:1;margin:0;text-align:center;padding:12px 6px;cursor:pointer"
             data-act="toast:已定缺 ${n}">
          <div style="font-size:22px;font-family:KaiTi,serif;color:var(--gold2)">${n}</div>
          <div class="tiny" style="margin-top:4px">${c} 张</div>
          <div style="height:34px;display:flex;align-items:center;justify-content:center;margin-top:6px">
            ${tileHTML(k+'3', { w:20 })}
          </div>
        </div>`).join('')}
    </div>
    <div class="card">
      <h4>定缺提示</h4>
      <div class="tiny" style="line-height:1.8">· 一般选择张数最少、搭子最差的一门<br>
        · 定缺后该门牌只能打出，不能碰杠<br>· 流局时未打完缺牌会被扣分</div>
    </div>
    <div class="btn gold wide" data-go="game">确定缺门 · 开始发牌</div>
  </div>`;
},

friendRoom() {
  return `${sbar}<div class="pagewrap">
    ${ph('好友房','')}
    <div class="card" style="padding:14px">
      <h4>我的房间</h4>
      <div class="row" style="justify-content:center;gap:6px;margin:10px 0">
        ${['8','2','4','1','6','7'].map(d=>`<span style="width:32px;height:38px;border-radius:7px;
          border:1px solid var(--line2);background:#0b170f;display:flex;align-items:center;justify-content:center;
          font-size:17px;color:var(--gold2)">${d}</span>`).join('')}
      </div>
      <div class="btn gold wide" data-act="toast:房间号已复制：824167">复制房号 · 邀请好友</div>
    </div>
    <div class="card">
      <h4>加入房间</h4>
      <div class="row" style="gap:6px">
        <input placeholder="输入 6 位房号" style="flex:1;background:#0b170f;border:1px solid var(--line2);
          border-radius:8px;color:var(--text);padding:9px 10px;font-size:12px;outline:none">
        <div class="btn jade" data-act="toast:已加入房间">加入</div>
      </div>
    </div>
    <div class="card">
      <h4>房间规则</h4>
      ${[['玩法','血战到底 · 4 人'],['圈数','4 圈 / 8 局'],['底分','3,000'],['特色','带癞子 · 可围观']]
        .map(([k,v])=>`<div class="row between" style="font-size:11.5px;padding:4px 0"><span class="tiny">${k}</span><span>${v}</span></div>`).join('')}
      <div class="btn wide" style="margin-top:8px" data-act="toast:规则已保存">修改规则</div>
    </div>
  </div>`;
},

components() {
  return `${sbar}<div class="pagewrap">
    ${ph('通用组件规范','v1.0')}
    <div class="card">
      <h4>按钮</h4>
      <div class="row" style="gap:8px;flex-wrap:wrap">
        <span class="btn gold">主操作</span><span class="btn jade">可胡 / 推荐</span>
        <span class="btn">次级</span><span class="btn red">危险</span>
        <span class="btn lock">不可用</span>
      </div>
      <div class="tiny" style="margin-top:8px">主按钮高度 44 · 次按钮 36 · 圆角 9；不可用必须带原因文案</div>
    </div>
    <div class="card">
      <h4>牌面状态</h4>
      <div class="row" style="gap:6px">
        ${tileHTML('w5',{w:30})}${tileHTML('d3',{w:30,cls:'up'})}${tileHTML('b7',{w:30,cls:'hot'})}
        ${tileHTML('z6',{w:30,cls:'dim'})}${tileHTML('back',{w:30})}
      </div>
      <div class="tiny" style="margin-top:8px">常态 / 选中上浮 6px / 最近打出描金边 / 不可用压暗 / 牌背</div>
    </div>
    <div class="card">
      <h4>标签与红点</h4>
      <div class="row" style="gap:6px;flex-wrap:wrap">
        <span class="tag">默认</span><span class="tag gold">热门</span><span class="tag jade">推荐</span>
        <span class="tag red">缺门</span>
      </div>
      <div class="row" style="gap:14px;margin-top:10px">
        <span style="position:relative;display:inline-block;padding:4px">入口<i class="reddot" style="right:-2px;top:0"></i></span>
        <span class="tiny">红点规则：子节点有红点 → 父级出现；进入即清除</span>
      </div>
    </div>
    <div class="card">
      <h4>数字格式</h4>
      <div class="tiny" style="line-height:1.9">
        铜钱 8,820 / 钻石 66 / 倍数 ×256 / 番数 1.8 番<br>
        大数缩写：3.2 万 · 128 万 · 1.2 亿（仅展示，结算明细保留原值）
      </div>
    </div>
    <div class="card">
      <h4>弹窗与 Toast</h4>
      <div class="row" style="gap:8px">
        <span class="btn sm" data-act="toast:这是一个 Toast">Toast</span>
        <span class="btn sm" data-act="toast:二次确认弹窗（演示）">二次确认</span>
      </div>
    </div>
  </div>`;
}
});

/* ===== screens_game.js ===== */
/* ================= B · 对局 ================= */
const ME = { name:'阿飞', seat:'东', coins:'8,820', score:'+1,240' };
const OPP = {
  right:{ name:'雀友_77', seat:'南', coins:'12,400', score:'' },
  top:{ name:'小满', seat:'西', coins:'6,200', score:'-320' },
  left:{ name:'老周', seat:'北', coins:'9,100', score:'' }
};
const MY_HAND = ['w2','w3','w4','w6','w7','d3','d4','d5','d8','d8','b5','b6','z5'];
const MY_DRAW = 'w5';
const RIVER_ME = ['z7','d9','b1','w9','d1','b8','w8','z1','b2','d2'];
const RIVER_TOP = ['z3','w1','b7','d6','b3','d7','z4','w4'];
const RIVER_LEFT = ['b9','z2','d5','w3','b4','z6'];
const RIVER_RIGHT = ['w7','b8','d2','z5','b6','w6'];
const MELD_ME = [['碰','z5','z5','z5'],['杠','d8','d8','d8','d8']];

function seatPill(p, extra) {
  return `<div class="who2"><span class="av">${p.name.slice(0,1)}</span>
    <span class="nm2">${p.name}</span><span class="coin">${p.coins}</span>
    ${extra ? `<span class="tag ${extra==='缺万'?'red':''}" style="font-size:8.5px;padding:0 4px">${extra}</span>` : ''}
  </div>`;
}

function gameView(mode) {
  const port = !S.land;
  const riverHTML = (arr, cls, w) => `<div class="griver ${cls}">${arr.map(c=>tileHTML(c,{w})).join('')}</div>`;
  const seatTop = `<div class="gseat top">${seatPill(OPP.top,'缺条')}<div class="backs">${backRow(13, 12)}</div>
    <div class="melds">${['w4','w4','w4'].map(c=>tileHTML(c,{w:14})).join('')}</div></div>`;
  const seatLeft = `<div class="gseat left">${seatPill(OPP.left,'缺筒')}<div class="backs">${backRow(8, 11)}</div>
    <div class="melds">${['b2','b2','b2'].map(c=>tileHTML(c,{w:13})).join('')}</div></div>`;
  const seatRight = `<div class="gseat right">${seatPill(OPP.right,'')}<div class="backs">${backRow(8, 11)}</div>
    <div class="melds">${['d3','d3','d3','d3'].map(c=>tileHTML(c,{w:13})).join('')}</div></div>`;

  return `<div class="gs ${port?'port':''}">
    <div class="gtopinfo">
      <span class="pill back" data-go="modeSelect">‹ 退出</span>
      <span class="pill">血战 · 初级场</span>
      <span class="pill">东 1 局</span>
    </div>

    <div class="gtab">
      <div class="inner"></div>
      ${riverHTML(RIVER_TOP.slice(-8),'top',17)}
      ${riverHTML(RIVER_LEFT.slice(-4),'left',17)}
      ${riverHTML(RIVER_RIGHT.slice(-4),'right',17)}
      ${riverHTML(RIVER_ME.slice(-8),'me',17)}
      <div class="gcenter">
        <div class="gwalln">58<small>剩余牌张</small></div>
        <div class="gflags">
          <span class="gflag">你 缺条</span>
          <span class="gflag miss">下 缺万</span>
        </div>
      </div>
    </div>

    ${seatTop}${seatLeft}${seatRight}

    <div class="gmelds">
      ${MELD_ME.map(m=>`<div class="row" style="gap:1px">${m.slice(1).map(c=>tileHTML(c,{w:15})).join('')}</div>`).join('')}
    </div>

    <div class="ghand mine">
      ${handHTML(MY_HAND, port?22:32)}
      <span style="width:${port?5:9}px"></span>
      ${tileHTML(MY_DRAW, { w: port?22:32, cls:'up' })}
      <div style="position:absolute;right:-2px;top:-15px;font-size:9px;color:var(--gold2)">摸</div>
    </div>

    <div class="gact">
      <span class="btn sm lock">吃</span>
      <span class="btn sm">碰</span>
      <span class="btn sm">杠</span>
      <span class="btn sm gold">胡</span>
      <span class="btn sm">过</span>
    </div>

    <div class="gbar">
      <span class="gi">☺ 表情</span>
      <span class="sep"></span>
      <span class="gi">🎙 语音</span>
      <span class="sep"></span>
      <span class="gi">♻ 托管</span>
      <span class="sep"></span>
      <span class="gi" data-go="ting">✦ 听牌助手</span>
      <span class="sep"></span>
      <span class="gi">⚙</span>
      <span class="sep"></span>
      <span class="gi" data-go="settings">退出</span>
    </div>

    ${mode === 'claim' ? claimOverlay() : ''}
    ${mode === 'ting' ? tingOverlay() : ''}
    ${mode === 'settle' ? settleOverlay() : ''}
  </div>`;
}

function claimOverlay() {
  return `<div class="dim">
    <div class="sheet" style="max-width:330px">
      <h3>可操作</h3>
      <div class="sub2">上家打出 五万 · 你有 3 种选择</div>
      <div class="row" style="justify-content:center;gap:9px;margin:10px 0">
        ${[['碰','w5',{w:30}],['杠','w6',{w:30}],['胡','z5',{w:30}]].map(([t,c,o])=>`
          <div style="text-align:center">
            <div style="display:flex;gap:2px;justify-content:center">${tileHTML(c,o)}${tileHTML(c,o)}</div>
            <div class="tiny" style="margin-top:4px">${t}</div>
          </div>`).join('')}
      </div>
      <div class="actions">
        <span class="btn sm">过</span>
        <span class="btn sm gold" data-go="settle">胡 · 自摸</span>
      </div>
      <div class="tiny" style="text-align:center;margin-top:8px">倒计时 12s · 过牌后本圈不再询问</div>
    </div>
  </div>`;
}

function tingOverlay() {
  return `<div class="dim">
    <div class="sheet" style="max-width:340px">
      <h3>听牌助手</h3>
      <div class="sub2">当前手牌听 3 门 · 剩余 7 张</div>
      ${[['五万 / 八万','2 + 1','清一色 · 一条龙'],['三筒 / 六筒','1 + 1','断幺九'],['红中','2','大三元']]
        .map(([k,v,d])=>`<div class="fanrow"><span>${k}</span><span class="x">${v} 张</span></div>`).join('')}
      <div class="row" style="justify-content:center;gap:3px;margin:10px 0;flex-wrap:wrap">
        ${['w5','w8','d3','d6','z5'].map(c=>tileHTML(c,{w:26})).join('')}
      </div>
      <div class="actions">
        <span class="btn sm">关闭</span>
        <span class="btn sm gold" data-go="game">继续对局</span>
      </div>
    </div>
  </div>`;
}

Object.assign(SCREENS, {
  game: () => gameView(''),
  claim: () => gameView('claim'),
  ting: () => gameView('ting'),
  settle: () => gameView('settle')
});

function settleOverlay() {
  return `<div class="dim">
    <div class="sheet" style="max-width:330px;background:linear-gradient(180deg,rgba(24,40,32,.97),rgba(12,20,15,.98))">
      <div style="position:absolute;left:50%;top:-26px;transform:translateX(-50%);width:96px;height:96px;
        background:url('${ART.hu}') center/contain no-repeat;pointer-events:none"></div>
      <h3 style="margin-top:38px">自摸 · 清一色</h3>
      <div class="sub2">血战到底 · 初级场 · 第 1 局</div>
      <div class="bigcoin">+24,000</div>
      <div class="fanrow"><span>清一色</span><span class="x">×4</span></div>
      <div class="fanrow"><span>一条龙</span><span class="x">×2</span></div>
      <div class="fanrow"><span>自摸</span><span class="x">×2</span></div>
      <div class="fanrow"><span>杠上开花</span><span class="x">+1 番</span></div>
      <div class="row between" style="margin-top:8px;font-size:11px;color:var(--muted)">
        <span>总倍数 ×8</span><span>底分 3,000</span>
      </div>
      <div class="row" style="gap:6px;margin-top:12px">
        <span class="btn sm" data-go="home">回大厅</span>
        <span class="btn sm" data-act="toast:战绩已分享到抖音">分享</span>
        <span class="btn sm gold" data-go="matching">再来一局</span>
      </div>
    </div>
  </div>`;
}

SCREENS.fanList = () => `${sbar}<div class="pagewrap">
  ${ph('番型图鉴','<span class="tiny">广东 / 四川 / 国标</span>')}
  <div class="tabs">
    ${['四川血战','广东推倒胡','国标'].map((n,i)=>`<div class="tab ${i===0?'on':''}">${n}</div>`).join('')}
  </div>
  ${[['清一色','全部为同一花色','4 番'],['一条龙','同花色 1-9 各一张','2 番'],
     ['七对','7 个对子 + 1 将','4 番'],['十三幺','十三种幺九 + 一对','13 番'],
     ['大三元','中发白三刻','8 番'],['杠上开花','杠后补牌胡','+1 番'],
     ['海底捞月','摸最后一张牌胡','+1 番'],['抢杠胡','抢他人明杠','+2 番']]
    .map(([n,d,f])=>`
    <div class="card" style="padding:9px 12px;display:flex;gap:10px;align-items:center">
      <div style="flex:none;width:44px;text-align:center;font-size:12px;color:var(--gold2)">${f}</div>
      <div><div style="font-size:12px">${n}</div><div class="tiny">${d}</div></div>
    </div>`).join('')}
  <div class="tiny" style="text-align:center;margin-top:6px">番型可配置：ScriptableObject · 支持后台热更</div>
</div>`;

/* ===== screens_meta.js ===== */
/* ================= C · 养成 / 商业 / 社交 ================= */
Object.assign(SCREENS, {

bag() {
  const t = S.bagTab;
  const tabs = [['tile','牌面'],['back','牌背'],['cloth','桌布'],['effect','胡牌特效']];
  let body = '';
  if (t === 'tile') {
    body = `<div class="grid3">
      ${[['国潮金','传说',true],['象牙白','普通',false],['青玉','稀有',false],['朱砂','稀有',false],
         ['墨玉','史诗',false],['竹影','史诗',false],['赛博','限定',false],['新春','限定',false],['素胚','普通',false]]
        .map(([n,r,on])=>`
        <div class="item" ${on?'':'style="opacity:.78"'}>
          <span class="corner">${r}</span>
          <div class="thumb">${tileHTML('z5',{ w:34 })}</div>
          <div class="nm3">${n}</div>
          <div class="pr">${on?'使用中':'未装备'}</div>
        </div>`).join('')}
    </div>`;
  } else if (t === 'back') {
    body = `<div class="grid3">
      ${[['竹影绿','传说',true,''],['墨玉','史诗',false,'hue-rotate(45deg)'],['朱砂','稀有',false,'hue-rotate(-90deg)'],
         ['霜白','稀有',false,'saturate(.2) brightness(1.2)'],['金纹','限定',false,'sepia(.4)']]
        .map(([n,r,on,f])=>`
        <div class="item" ${on?'':'style="opacity:.8"'}>
          <span class="corner">${r}</span>
          <div class="thumb">${tileHTML('back',{ w:34, style:f?`filter:${f}`:'' })}</div>
          <div class="nm3">${n}</div>
          <div class="pr">${on?'使用中':'未装备'}</div>
        </div>`).join('')}
    </div>`;
  } else if (t === 'cloth') {
    body = `<div class="grid2">
      ${[['墨绿绒','传说',true],['深木纹','史诗',false],['青石','稀有',false],['雪原','限定',false]]
        .map(([n,r,on])=>`
        <div class="item" ${on?'':'style="opacity:.82"'}>
          <span class="corner">${r}</span>
          <div class="thumb" style="height:64px;background:url('${ART.cloth}') center/cover;border-radius:6px"></div>
          <div class="nm3">${n}</div><div class="pr">${on?'使用中':'点击预览'}</div>
        </div>`).join('')}
    </div>`;
  } else {
    body = `<div class="grid2">
      ${[['金印·胡','传说',true],['红霞','史诗',false],['墨竹','稀有',false],['雪花','限定',false]]
        .map(([n,r,on])=>`
        <div class="item" ${on?'':'style="opacity:.82"'}>
          <span class="corner">${r}</span>
          <div class="thumb" style="height:64px"><img src="${ART.hu}" style="max-height:64px"></div>
          <div class="nm3">${n}</div><div class="pr">${on?'使用中':'未装备'}</div>
        </div>`).join('')}
    </div>`;
  }
  return `${sbar}<div class="pagewrap">
    ${ph('背包','<span class="tiny">铜钱 8,820</span>')}
    <div class="tabs">
      ${tabs.map(([k,n])=>`<div class="tab ${t===k?'on':''}" data-tab="bagTab:${k}">${n}</div>`).join('')}
    </div>
    ${body}
    <div class="card" style="margin-top:10px">
      <h4>当前装备 · ${t==='tile'?'国潮金':t==='back'?'竹影绿':t==='cloth'?'墨绿绒':'金印·胡'}</h4>
      <div class="row between" style="font-size:11.5px"><span class="tiny">获取方式</span><span>活动 / 商城 / 段位奖励</span></div>
      <div class="row between" style="font-size:11.5px;padding-top:4px"><span class="tiny">收藏进度</span><span>7 / 34</span></div>
    </div>
  </div>${dock('bag')}`;
},

shop() {
  return `${sbar}<div class="pagewrap">
    ${ph('商店','<span class="tiny">铜钱 8,820</span>')}
    <div class="tabs">
      ${['推荐','铜钱','礼包','装扮'].map((n,i)=>`<div class="tab ${i===0?'on':''}">${n}</div>`).join('')}
    </div>
    <div class="card" style="border-color:rgba(224,180,99,.4)">
      <div class="row" style="gap:10px">
        <img src="${ART.medal}" style="width:52px;height:52px;object-fit:contain">
        <div style="flex:1">
          <div style="font-size:12px;color:var(--gold2)">每日看广告 · 领 500 铜钱</div>
          <div class="tiny">每日 3 次，间隔 5 分钟</div>
        </div>
        <span class="btn sm gold" data-act="toast:+500 铜钱已到账">领取</span>
      </div>
    </div>
    <div class="grid2">
      ${[['3,000 铜钱','¥6','',],['30,000 铜钱','¥30',''],['周卡 · 每日 1,000','¥18','hot'],
         ['新手礼包 · 牌背+桌布','¥12','hot'],['十连抽 · 必出史诗','¥68',''],['传说牌面 · 国潮金','¥128','']]
        .map(([n,p,tag])=>`
        <div class="card" style="margin:0;padding:10px;position:relative">
          ${tag?'<span class="corner" style="position:absolute;right:6px;top:6px;font-size:8.5px;color:#f0a091;border:1px solid rgba(209,88,74,.4);border-radius:3px;padding:0 4px">热卖</span>':''}
          <div style="height:46px;display:flex;align-items:center;justify-content:center">
            ${n.indexOf('铜钱')>=0?'<img src="'+ART.tileZhong+'" style="max-height:46px">':'<img src="'+ART.banner+'" style="max-height:40px;border-radius:4px">'}
          </div>
          <div class="nm3" style="margin-top:4px;white-space:normal;font-size:10.5px;line-height:1.35">${n}</div>
          <div class="row between" style="margin-top:5px"><span class="pr">${p}</span>
            <span class="btn sm gold" data-act="toast:调起支付（演示）">购买</span></div>
        </div>`).join('')}
    </div>
    <div class="tiny" style="text-align:center;margin-top:6px">全部商品由服务端下发，价格与库存可配置</div>
  </div>${dock('shop')}`;
},

chest() {
  return `${sbar}<div class="pagewrap">
    ${ph('宝箱与抽奖','<span class="tiny">钻石 66</span>')}
    <div class="card" style="text-align:center;padding:16px 12px">
      <div style="height:88px;display:flex;align-items:center;justify-content:center">
        <img src="${ART.tileFa}" style="max-height:88px">
      </div>
      <div style="font-size:12px;color:var(--gold2);margin-top:6px">雀神宝箱 · 必出 1 件史诗及以上</div>
      <div class="tiny" style="margin-top:3px">已抽 6 / 10 · 第 10 抽保底传说</div>
      <div class="row" style="gap:8px;margin-top:12px">
        <span class="btn wide" data-act="toast:单抽消耗 68 钻石">单抽 · 68 钻石</span>
        <span class="btn wide gold" data-act="toast:十连完成，获得「国潮金」">十连 · 588</span>
      </div>
    </div>
    <div class="card">
      <h4>奖池预览</h4>
      <div class="grid4">
        ${['牌面','牌背','桌布','特效','头像框','对话框','称号','铜钱'].map(x=>`
          <div class="item" style="padding:6px 4px"><div class="nm3">${x}</div>
            <div class="tiny" style="font-size:8.5px;margin-top:2px">史诗</div></div>`).join('')}
      </div>
    </div>
  </div>`;
},

signin() {
  const days = [['第1天','铜钱 500','done'],['第2天','钻石 10','done'],['第3天','牌背·竹影','done'],
                ['第4天','铜钱 1,000','today'],['第5天','抽奖券 ×1',''],['第6天','桌布·墨绿',''],
                ['第7天','传说牌面','big']];
  return `${sbar}<div class="pagewrap">
    ${ph('七日签到','<span class="tiny">本月已签 12 天</span>')}
    <div class="grid4" style="margin-bottom:10px">
      ${days.map(([d,r,st])=>`
        <div class="item" style="padding:8px 4px;${st==='big'?'grid-column:span 2':''}">
          <div class="tiny" style="font-size:9px">${d}</div>
          <div style="height:36px;display:flex;align-items:center;justify-content:center;margin:4px 0">
            ${st==='big'?`<img src="${ART.tileFa}" style="max-height:34px">`:
              st==='done'?`<span style="font-size:15px;color:var(--jade)">✓</span>`:
              st==='today'?`<span style="font-size:15px;color:var(--gold2)">▣</span>`:`<span style="font-size:14px">▢</span>`}
          </div>
          <div class="nm3" style="font-size:9px;white-space:normal">${r}</div>
        </div>`).join('')}
    </div>
    <div class="btn gold wide" data-act="toast:签到成功，获得 1,000 铜钱">签到领取</div>
    <div class="card" style="margin-top:10px">
      <h4>补签规则</h4>
      <div class="tiny">· 漏签每日可补签 1 次，消耗 50 钻石<br>· 连续签到 7 天额外获得「抽奖券」</div>
    </div>
  </div>`;
},

quest() {
  const list = [['每日 · 完成 3 局血战','2 / 3', 66, '铜钱 ×300'],
                ['每日 · 自摸 2 次','2 / 2', 100, '钻石 ×5'],
                ['每日 · 看 1 次广告','0 / 1', 0, '铜钱 ×500'],
                ['每周 · 胡牌 30 次','18 / 30', 60, '抽奖券 ×1'],
                ['成长 · 段位达到雀杰','雀士 II', 62, '牌背·竹影']];
  return `${sbar}<div class="pagewrap">
    ${ph('任务','<span class="tiny">今日 0/3 已领</span>')}
    <div class="tabs">${['每日','每周','成长'].map((n,i)=>`<div class="tab ${i===0?'on':''}">${n}</div>`).join('')}</div>
    ${list.map(([n,p,pct,rw])=>`
      <div class="card" style="padding:10px 12px">
        <div class="row between"><div style="font-size:11.5px">${n}</div><span class="tag gold">${rw}</span></div>
        <div class="statrow"><div class="bar2"><i style="width:${pct}%"></i></div><span class="tiny">${p}</span></div>
        <div class="row" style="justify-content:flex-end">
          <span class="btn sm ${pct>=100?'jade':''}" data-act="toast:${pct>=100?'奖励已领取':'任务未完成'}">
            ${pct>=100?'领取':'进行中'}</span>
        </div>
      </div>`).join('')}
  </div>${dock('quest')}`;
},

rank() {
  const tiers = [['雀王','★ × 30','传说',true],['雀圣','★ × 24','史诗',false],['雀豪','★ × 18','史诗',false],
                 ['雀杰','★ × 12','稀有',false],['雀士','★ × 6','稀有',false],['初心','★ × 0','普通',false]];
  return `${sbar}<div class="pagewrap">
    ${ph('段位','<span class="tiny">近 20 局 11 胜</span>')}
    <div class="card" style="text-align:center;padding:16px">
      <img src="${ART.medal}" style="width:92px;height:92px;object-fit:contain">
      <div style="font-size:15px;color:var(--gold2);margin-top:6px">雀士 II</div>
      <div class="tiny">段位分 1,240 / 1,600 · 再赢 2 局升段</div>
      <div class="exp" style="margin:10px 0 0"><i style="width:77%"></i></div>
    </div>
    ${tiers.map(([n,s,r,cur])=>`
      <div class="card" style="padding:9px 12px;${cur?'border-color:rgba(224,180,99,.45)':''}">
        <div class="row between"><div class="row" style="gap:8px">
          <span style="width:26px;height:26px;border-radius:50%;background:#1d3026;display:flex;align-items:center;
            justify-content:center;font-size:11px;color:var(--gold2)">${n.slice(0,1)}</span>
          <span style="font-size:12px">${n}</span></div>
          <span class="tiny">${s} · ${r}</span></div>
      </div>`).join('')}
    <div class="tiny" style="text-align:center;margin-top:8px">段位只升不降为王牌场；匹配按段位分区间</div>
  </div>`;
},

leaderboard() {
  return `${sbar}<div class="pagewrap">
    ${ph('排行榜','<span class="tiny">每周一 0 点结算</span>')}
    <div class="tabs">${['番数榜','胜率榜','连胜榜','魅力榜','好友榜','房间榜'].map((n,i)=>
      `<div class="tab ${i===0?'on':''}">${n}</div>`).join('')}</div>
    <div class="card" style="padding:12px">
      <div class="row" style="justify-content:center;gap:14px;align-items:flex-end">
        ${[['2','阿飞雀','9,820'],['1','南风知我','12,640'],['3','小满','8,600']].map(([r,n,v])=>`
          <div style="text-align:center">
            <div class="avt" style="width:${r==='1'?58:46}px;height:${r==='1'?58:46}px;margin:0 auto">
              ${n.slice(0,1)}</div>
            <div class="tiny" style="margin-top:4px">${n}</div>
            <div style="font-size:11px;color:var(--gold2)">${v}</div>
          </div>`).join('')}
      </div>
    </div>
    ${[['4','老周','7,940','+2'],['5','雀友_77','7,120','-1'],['6','东风破','6,880','+1'],
       ['7','清一色狂魔','6,240','0'],['8','幺鸡爱好者','5,960','-2']]
      .map(([r,n,v,d])=>`
      <div class="row between" style="padding:7px 10px;border-bottom:1px solid rgba(255,255,255,.05);font-size:11.5px">
        <span style="width:22px;color:var(--muted)">${r}</span>
        <span style="flex:1">${n}</span>
        <span style="color:var(--gold2)">${v}</span>
        <span class="tiny" style="width:28px;text-align:right">${d}</span>
      </div>`).join('')}
  </div>`;
},

activity() {
  return `${sbar}<div class="pagewrap">
    ${ph('活动','')}
    <div style="border-radius:12px;overflow:hidden;border:1px solid var(--line);margin-bottom:10px">
      <img src="${ART.banner}" style="width:100%;display:block">
    </div>
    ${[['国潮雀神赛','11.18 - 11.30','报名参赛，按番数排名赢限定牌背与实物奖励','报名中'],
       ['七日半价礼','11.15 - 11.22','首充双倍 + 礼包 5 折','剩 3 天'],
       ['好友房加成','长期','好友房对局铜钱 +20%，每日上限 3,000','常驻']]
      .map(([n,t,d,st])=>`
      <div class="card" style="padding:10px 12px">
        <div class="row between"><div style="font-size:12px;color:var(--gold2)">${n}</div><span class="tag jade">${st}</span></div>
        <div class="tiny" style="margin:3px 0 5px">${t}</div>
        <div class="tiny" style="color:#c8d6c9">${d}</div>
        <div class="row" style="justify-content:flex-end;margin-top:7px">
          <span class="btn sm" data-act="toast:活动详情（演示）">查看</span></div>
      </div>`).join('')}
    <div class="tiny" style="text-align:center;margin-top:6px">活动配置走后台，支持 AB 实验与灰度</div>
  </div>`;
}
});

/* ===== framework.js ===== */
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

/* ===== docs.js ===== */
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



;

/* ---------- 事件 ---------- */
document.addEventListener('click', e => {
  const t = e.target.closest('[data-go],[data-tab],[data-back],[data-act],[data-crumb]');
  if (!t) return;
  if (t.dataset.tab) {
    const idx = t.dataset.tab.indexOf(':');
    S[t.dataset.tab.slice(0, idx)] = t.dataset.tab.slice(idx + 1);
    render();
    return;
  }
  if (t.dataset.act) {
    const a = t.dataset.act;
    if (a.indexOf('toast:') === 0) showToast(a.slice(6));
    return;
  }
  if (t.hasAttribute('data-back')) { back(); return; }
  if (t.dataset.go) { go(t.dataset.go); return; }
  if (t.dataset.crumb) { const v = t.dataset.crumb; if (v !== S.view) go(v); return; }
});

document.getElementById('btnHome').onclick = () => go('home');
document.getElementById('btnIndex').onclick = () => { buildIndex(); document.getElementById('mask').classList.add('show'); };
document.getElementById('btnClose').onclick = () => document.getElementById('mask').classList.remove('show');
document.getElementById('mask').addEventListener('click', e => {
  if (e.target.id === 'mask') e.currentTarget.classList.remove('show');
});
document.getElementById('btnFw').onclick = () => go('fwOverview');
document.getElementById('btnOri').onclick = () => {
  S.land = !S.land;
  render();
};

/* ---------- 支持 #页面名 直接打开（便于分享与验收） ---------- */
(function bootFromHash() {
  const h = decodeURIComponent((location.hash || '').replace('#', ''));
  if (h && (SCREENS[h] || WIDE.has(h))) {
    S.view = h;
    if (GAME_VIEWS.has(h)) S.land = true;
  }
})();

render();
