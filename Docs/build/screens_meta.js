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
