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
