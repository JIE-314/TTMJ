// TTMJModeCatalog.cs —— 玩法目录 / 全局会话 / 本地战绩
using System;
using UnityEngine;
using TTMJ.Config;

namespace TTMJ.View
{
    [Serializable]
    public struct ModeInfo
    {
        public string id;
        public string title;
        public string subtitle;
        public string tag;
        public string mark;

        public ModeInfo(string id, string title, string subtitle, string tag, string mark)
        {
            this.id = id; this.title = title; this.subtitle = subtitle; this.tag = tag; this.mark = mark;
        }
    }

    public static class TTMJModeCatalog
    {
        public static readonly ModeInfo[] All =
        {
            new ModeInfo("blood", "血战到底", "经典四人 · 定缺 · 血战到底", "经典", "萬"),
            new ModeInfo("fast", "极速血战", "8 秒出牌 · 快节奏高刺激", "极速", "快"),
            new ModeInfo("practice", "新手练习", "45 秒思考 · 低底分 · 轻松上手", "练习", "学"),
            new ModeInfo("high", "高倍血战", "底分 10000 · 一把翻盘", "高倍", "金")
        };

        public static ModeInfo Get(string id)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].id == id) return All[i];
            return All[0];
        }

        public static string SelectedId
        {
            get
            {
                string v = PlayerPrefs.GetString("TTMJ.Mode", "blood");
                for (int i = 0; i < All.Length; i++) if (All[i].id == v) return v;
                return "blood";
            }
            set
            {
                PlayerPrefs.SetString("TTMJ.Mode", value);
                PlayerPrefs.Save();
            }
        }

        public static RuleSetAsset LoadRule()
        {
            var asset = Resources.Load<RuleSetAsset>("RuleSet_" + SelectedId);
            if (asset == null) asset = Resources.Load<RuleSetAsset>("RuleSet_blood");
            return asset;
        }
    }

    public static class GameSession
    {
        public static bool AutoStart;
        public static bool UseSceneFlow = true;
    }

    public static class TTMJStats
    {
        public static int Games
        {
            get { return PlayerPrefs.GetInt("TTMJ.Stats.Games", 0); }
        }

        public static int Best
        {
            get { return PlayerPrefs.GetInt("TTMJ.Stats.Best", 0); }
        }

        public static int Last
        {
            get { return PlayerPrefs.GetInt("TTMJ.Stats.Last", 0); }
        }

        public static void Record(int score)
        {
            PlayerPrefs.SetInt("TTMJ.Stats.Games", Games + 1);
            PlayerPrefs.SetInt("TTMJ.Stats.Last", score);
            if (score > Best) PlayerPrefs.SetInt("TTMJ.Stats.Best", score);
            PlayerPrefs.Save();
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey("TTMJ.Stats.Games");
            PlayerPrefs.DeleteKey("TTMJ.Stats.Best");
            PlayerPrefs.DeleteKey("TTMJ.Stats.Last");
            PlayerPrefs.Save();
        }
    }
}
