using System;
using System.Collections.Generic;
using TTMJ.Core;
using TTMJ.AI;

class Program
{
    static byte[] Hand(params int[] codes)
    {
        var h = new byte[34];
        foreach (var c in codes) h[c]++;
        return h;
    }

    static void Main()
    {
        int pass = 0, fail = 0;
        void Check(string name, bool cond)
        {
            Console.WriteLine((cond ? "[OK]   " : "[FAIL] ") + name);
            if (cond) pass++; else fail++;
        }

        // 1. 标准胡：123456789万 + 123筒 + 55筒
        var h1 = Hand(0,1,2,3,4,5,6,7,8, 9,10,11, 13,13);
        Check("标准胡 3n+2", HuChecker.CanHu(h1));

        // 2. 七对
        var h2 = Hand(0,0,1,1,9,9,10,10,18,18,19,19,27,27);
        Check("七对", HuChecker.CanHu(h2));

        // 3. 十三幺
        var h3 = Hand(0,8,9,17,18,26,27,28,29,30,31,32,33,0);
        Check("十三幺", HuChecker.CanHu(h3));

        // 4. 未成型不该胡
        var h4 = Hand(0,3,6,9,12,15,18,21,24,27,28,29,31);
        Check("散牌不胡", !HuChecker.CanHu(h4));

        // 5. 听牌：h4 里只有万/筒/条各隔三张，应能算出听口或空
        var ting = TingCalculator.GetTing(h4);
        Console.WriteLine("    听口数量=" + ting.Count + " -> " + string.Join(",", ting));

        // 6. 13 张单钓：123456789万 + 123筒 + 5筒
        var h5 = Hand(0,1,2,3,4,5,6,7,8, 9,10,11, 13);
        var t5 = TingCalculator.GetTing(h5);
        Check("单钓 5筒", t5.Contains(13));

        // 7. 向听：h5 已经听牌 → 0
        Check("听牌向听=0", TingCalculator.Shanten(h5) == 0);

        // 8. 番型：清一色 + 碰碰胡
        var h8 = Hand(0,0,0,1,1,1,2,2,2,3,3,3,4,4);
        var fans = FanCalculator.Calculate(h8, new List<Meld>(), false, false, false, true);
        foreach (var f in fans) Console.WriteLine("    番型: " + f.Name + " " + f.Fan);
        Check("清一色被识别", fans.Exists(f => f.Name == "清一色"));

        // 9. 整局模拟：血战，自动定缺 + AI 出牌
        var m = new MahjongMatch();
        m.Start(RuleConfig.Blood(), 20261119, 0);
        m.AutoDingque();
        int steps = 0;
        while (m.State != MatchState.Settle && m.State != MatchState.End && steps < 400)
        {
            steps++;
            if (m.State == MatchState.Discard)
            {
                var id = MahjongAI.ChooseDiscard(m.Hands[m.CurrentSeat], m.VisibleCounts(), 2);
                if (id >= 0) m.Discard(m.CurrentSeat, id);
                else m.DrawFor(m.CurrentSeat);
            }
            else if (m.State == MatchState.Claim) m.ResolveClaim();
            else break;
        }
        Console.WriteLine("    模拟步数=" + steps + " 状态=" + m.State + " 余牌=" + m.WallRemaining);
        Check("整局能推进到结算/流局", m.State == MatchState.Settle || m.State == MatchState.Hu || m.State == MatchState.End);


        // 10. 癞子（红中=31）：123456789万 + 123筒 + 5筒 + 中
        var h10 = Hand(0,1,2,3,4,5,6,7,8, 9,10,11, 13, 31);
        Check("癞子补将（红中当5筒）", LaiziResolver.CanHu(h10, 31));

        // 11. 癞子七对：6 对 + 1 单 + 1 癞子
        var h11 = Hand(0,0,1,1,2,2,9,9,10,10,18,18, 27, 31);
        Check("癞子七对", LaiziResolver.CanHu(h11, 31));

        // 12. 癞子听牌
        var h12 = Hand(0,1,2,3,4,5,6,7,8, 9,10,11, 31);
        var t12 = LaiziResolver.GetTing(h12, 31);
        Check("癞子听牌非空", t12.Count > 0);

        // 13. 算分：自摸 2 番 = 4 倍 × 3000，三家各 4000
        var fans13 = new List<FanItem> { new FanItem("清一色", 4) };
        var rule = RuleConfig.Blood();
        var res = Scoring.Settle(rule, 0, fans13, -1);
        Console.WriteLine("    倍数=" + res.Multiplier + " 赢家=" + res.Delta[0] + " 输家=" + res.Delta[1]);
        Check("自摸分数守恒", Scoring.IsZeroSum(res.Delta));
        Check("封顶生效", res.Multiplier <= rule.MaxMultiplier);

        // 14. 算分：点炮独付
        var res2 = Scoring.Settle(rule, 1, fans13, 2);
        Check("点炮独付", res2.Delta[2] == -res2.Delta[1] && res2.Delta[0] == 0);

        // 15. 回放：录制 + 校验
        var m2 = new MahjongMatch();
        m2.Start(RuleConfig.Blood(), 777, 0);
        m2.AutoDingque();
        var rec = new ReplayRecorder();
        rec.Attach(m2, "blood", 777, 0);
        for (int i = 0; i < 30 && m2.State == MatchState.Discard; i++)
        {
            var id = MahjongAI.ChooseDiscard(m2.Hands[m2.CurrentSeat], m2.VisibleCounts(), 2);
            if (id >= 0) m2.Discard(m2.CurrentSeat, id);
        }
        Check("回放有记录", rec.Log.Steps.Count > 0);
        Console.WriteLine($"\n通过 {pass} / 失败 {fail}");
        Environment.Exit(fail == 0 ? 0 : 1);
    }
}

