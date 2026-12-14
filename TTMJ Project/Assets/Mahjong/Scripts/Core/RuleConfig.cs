// RuleConfig.cs —— 玩法规则（纯 C# 的 POCO，服务端与客户端共用）
// 换玩法只换配置，不改代码

using System;

namespace TTMJ.Core
{
    [Serializable]
    public class RuleConfig
    {
        public string Id = "blood";
        public string DisplayName = "血战到底";

        // 玩法开关
        public bool AllowChi = false;          // 四川麻将不吃
        public bool NeedDingque = true;        // 定缺
        public bool ExchangeThree = false;     // 换三张
        public int LaiziCount = 0;             // 癞子（红中血流 = 6）
        public bool MultiHu = false;           // 血流：可多次胡
        public bool SevenPairsAllowed = true;
        public bool CanPassClaim = true;

        // 经济
        public int BaseScore = 3000;
        public int MaxMultiplier = 300;
        public int ServiceFeePercent = 5;

        // 时间（秒）
        public float DiscardSeconds = 15f;
        public float ClaimSeconds = 12f;
        public bool AutoHostAfterTimeout = true;

        public static RuleConfig Blood() => new RuleConfig
        {
            Id = "blood", DisplayName = "血战到底",
            AllowChi = false, NeedDingque = true, MultiHu = false, BaseScore = 3000
        };

        public static RuleConfig Flow() => new RuleConfig
        {
            Id = "flow", DisplayName = "血流成河",
            AllowChi = false, NeedDingque = true, MultiHu = true, BaseScore = 2000
        };

        public static RuleConfig HongZhong() => new RuleConfig
        {
            Id = "hong", DisplayName = "红中血流",
            AllowChi = false, NeedDingque = true, MultiHu = true, LaiziCount = 6, BaseScore = 5000
        };

        public static RuleConfig Exchange() => new RuleConfig
        {
            Id = "exchange", DisplayName = "换三张",
            AllowChi = false, NeedDingque = true, ExchangeThree = true, BaseScore = 3000
        };
    }
}
