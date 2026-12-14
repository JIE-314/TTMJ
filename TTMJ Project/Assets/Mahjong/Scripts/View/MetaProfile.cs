// MetaProfile.cs —— 原型中的玩家资料、货币、签到、任务与装扮（本地持久化）
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TTMJ.View
{
    [Serializable]
    public class MetaProfileData
    {
        public string playerName = "阿飞";
        public string playerId = "88234412";
        public int level = 18;
        public int exp = 460;
        public int expMax = 1000;
        public int coins = 8820;
        public int diamonds = 66;
        public int roomCards = 12;
        public string rankName = "雀士 II";
        public int rankStars = 2;
        public int wins = 214;
        public int selfDraws = 96;
        public int bestFan = 48;
        public float avgFan = 1.8f;
        public int recentWin = 11;
        public int recentLose = 9;

        public int signinMask = 7;          // 已领取第 1~3 天
        public string lastSigninDate = "";
        public int taskMask = 0;
        public string lastTaskDate = "";
        public int chestCount = 6;

        public string equipTile = "国潮金";
        public string equipBack = "竹影绿";
        public string equipCloth = "墨绿绒";
        public string equipEffect = "金印·胡";

        public bool soundOn = true;
        public bool musicOn = true;
        public bool voiceOn = true;
        public bool autoTrustee = false;
        public bool vibrateOn = true;
        public bool highFps = true;
        public bool wifiOnly = false;

        public string[] recentModes = { "血战到底 · 中级场", "血流成河 · 初级场", "血战到底 · 初级场" };
        public string[] recentDetails = { "自摸 · 清一色", "点炮 · 断幺九", "胡牌 · 一条龙" };
        public int[] recentValues = { 38000, -6000, 12000 };
        public int[] recentWins = { 1, 0, 1 };
    }

    public static class MetaProfile
    {
        const string Key = "TTMJ.Meta.Profile.v1";
        static MetaProfileData _data;

        public static MetaProfileData Data
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        public static void Load()
        {
            string json = PlayerPrefs.GetString(Key, "");
            if (!string.IsNullOrEmpty(json))
            {
                try { _data = JsonUtility.FromJson<MetaProfileData>(json); }
                catch { _data = null; }
            }
            if (_data == null) _data = new MetaProfileData();
            SyncWithStats();
        }

        public static void SyncWithStats()
        {
            // 让原型首页的“最近战绩”与实战记录至少保持同一份底层统计。
            int games = TTMJStats.Games;
            if (games > 0 && games > _data.wins - 20)
            {
                _data.recentWin = Mathf.Clamp(_data.recentWin, 0, 20);
                _data.recentLose = Mathf.Clamp(20 - _data.recentWin, 0, 20);
            }
        }

        public static void Save()
        {
            if (_data == null) return;
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(_data));
            PlayerPrefs.Save();
        }

        public static bool SpendCoins(int amount)
        {
            if (Data.coins < amount) return false;
            Data.coins -= amount;
            Save();
            return true;
        }

        public static bool SpendDiamonds(int amount)
        {
            if (Data.diamonds < amount) return false;
            Data.diamonds -= amount;
            Save();
            return true;
        }

        public static void AddCoins(int amount) { Data.coins = Mathf.Max(0, Data.coins + amount); Save(); }
        public static void AddDiamonds(int amount) { Data.diamonds = Mathf.Max(0, Data.diamonds + amount); Save(); }
        public static void AddRoomCards(int amount) { Data.roomCards = Mathf.Max(0, Data.roomCards + amount); Save(); }

        public static string TodayKey()
        {
            return DateTime.Now.ToString("yyyyMMdd");
        }

        public static void ResetDailyIfNeeded()
        {
            string today = TodayKey();
            if (Data.lastTaskDate != today)
            {
                Data.lastTaskDate = today;
                Data.taskMask = 0;
                Save();
            }
            if (Data.lastSigninDate != today)
            {
                Data.lastSigninDate = today;
            }
        }

        public static bool IsSigninClaimed(int day)
        {
            return (Data.signinMask & (1 << day)) != 0;
        }

        public static bool ClaimSignin(int day, out int rewardCoins, out int rewardDiamonds)
        {
            rewardCoins = 0; rewardDiamonds = 0;
            if (IsSigninClaimed(day)) return false;
            Data.signinMask |= (1 << day);
            switch (day)
            {
                case 0: rewardCoins = 500; break;
                case 1: rewardDiamonds = 10; break;
                case 2: Data.equipBack = "竹影绿"; rewardCoins = 0; break;
                case 3: rewardCoins = 1000; break;
                case 4: rewardCoins = 200; rewardDiamonds = 5; break;
                case 5: rewardCoins = 300; break;
                default: rewardCoins = 500; rewardDiamonds = 15; break;
            }
            Data.coins += rewardCoins;
            Data.diamonds += rewardDiamonds;
            Save();
            return true;
        }

        public static int FirstUnclaimedSigninDay()
        {
            for (int i = 0; i < 7; i++) if (!IsSigninClaimed(i)) return i;
            return -1;
        }

        public static bool IsTaskClaimed(int index)
        {
            return (Data.taskMask & (1 << index)) != 0;
        }

        public static bool ClaimTask(int index, int coins, int diamonds)
        {
            if (IsTaskClaimed(index)) return false;
            Data.taskMask |= (1 << index);
            Data.coins += coins;
            Data.diamonds += diamonds;
            Save();
            return true;
        }
    }
}
