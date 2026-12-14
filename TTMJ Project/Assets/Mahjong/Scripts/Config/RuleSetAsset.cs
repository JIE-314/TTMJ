// RuleSetAsset.cs —— RuleConfig 的 Unity 资产壳，策划可在 Inspector 里配
using UnityEngine;
using TTMJ.Core;

namespace TTMJ.Config
{
    [CreateAssetMenu(fileName = "RuleSet", menuName = "TTMJ/RuleSet 玩法配置")]
    public class RuleSetAsset : ScriptableObject
    {
        [Header("标识")]
        public string id = "blood";
        public string displayName = "血战到底";

        [Header("玩法开关")]
        public bool allowChi = false;
        public bool needDingque = true;
        public bool exchangeThree = false;
        [Range(0, 8)] public int laiziCount = 0;
        public bool multiHu = false;
        public bool sevenPairsAllowed = true;

        [Header("经济")]
        public int baseScore = 3000;
        public int maxMultiplier = 300;
        [Range(0, 30)] public int serviceFeePercent = 5;

        [Header("时间")]
        public float discardSeconds = 15f;
        public float claimSeconds = 12f;

        public RuleConfig ToConfig()
        {
            return new RuleConfig
            {
                Id = id,
                DisplayName = displayName,
                AllowChi = allowChi,
                NeedDingque = needDingque,
                ExchangeThree = exchangeThree,
                LaiziCount = laiziCount,
                MultiHu = multiHu,
                SevenPairsAllowed = sevenPairsAllowed,
                BaseScore = baseScore,
                MaxMultiplier = maxMultiplier,
                ServiceFeePercent = serviceFeePercent,
                DiscardSeconds = discardSeconds,
                ClaimSeconds = claimSeconds
            };
        }
    }
}
