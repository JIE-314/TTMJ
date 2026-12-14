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
