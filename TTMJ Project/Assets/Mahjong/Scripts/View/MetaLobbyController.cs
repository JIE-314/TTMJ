#if UNITY_EDITOR
// MetaLobbyController.cs —— 按原型重做的竖屏大厅：首页 / 个人 / 设置 / 玩法 / 商城 / 背包 /
// 签到 / 任务 / 段位 / 排行 / 活动 / 番型 / 好友房 / 匹配 / 换三张 / 定缺
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class MetaLobbyController : MonoBehaviour
    {
        [Header("资源")]
        public GameSkin skin;
        public Font uiFont;
        public TTMJAudio audio;

        [Header("参考分辨率")]
        public Vector2 reference = new Vector2(900, 1600);

        Transform _page;
        Transform _dock;
        string _pageId = "home";
        string _selectedMode = "blood";
        string _selectedRoom = "初级场";
        bool _matching;
        Coroutine _matchCo;

        static readonly string[] ModeTitles = { "血战到底", "血流成河", "红中血流", "换三张", "推倒胡" };
        static readonly string[] ModeIds = { "blood", "fast", "high", "practice", "blood" };
        static readonly string[] ModeDescs =
        {
            "4 人 · 定缺 · 三家胡牌或摸完牌结束",
            "4 人 · 胡后继续摸打 · 血流成河",
            "红中癞子 · 快节奏 · 高倍率",
            "换三张 · 清一色更容易成型",
            "推倒胡 · 无番也能胡 · 轻松局"
        };
        static readonly string[] RoomNames = { "新手场", "初级场", "中级场", "高级场" };
        static readonly int[] RoomCosts = { 1000, 3000, 30000, 300000 };
        static readonly int[] RoomLevels = { 0, 0, 15, 30 };

        void Start()
        {
            if (!skin) skin = Resources.Load<GameSkin>("GameSkin");
            if (!uiFont) uiFont = Resources.Load<Font>("SimHei");
            if (uiFont) MetaUI.Font = uiFont;
            MetaProfile.Load();
            MetaProfile.ResetDailyIfNeeded();
            _selectedMode = TTMJModeCatalog.SelectedId;
            if (audio) audio.muted = !MetaProfile.Data.soundOn;
            BuildChrome();
            ShowHome();
        }

        // =================================================================
        // 基础框架
        // =================================================================
        void BuildChrome()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (!canvas)
            {
                var go = new GameObject("Canvas_Meta", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvas = go.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                go.transform.SetParent(transform, false);
            }
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (!scaler) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = reference;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            // 根节点铺满
            var root = MetaUI.Rect("MetaRoot", canvas.transform, reference, Vector2.zero);
            MetaUI.Full(root);
            _page = MetaUI.Rect("PageRoot", root, reference, Vector2.zero);
            MetaUI.Full((RectTransform)_page);
            _dock = MetaUI.Rect("DockRoot", root, new Vector2(900, 110), new Vector2(0, -745));
        }

        void ClearPage()
        {
            if (_matching) StopMatching();
            MetaUI.Clear(_page);
        }

        void SetPage(string id)
        {
            _pageId = id;
            ClearPage();
            switch (id)
            {
                case "profile": BuildProfile(); break;
                case "settings": BuildSettings(); break;
                case "mode": BuildModeSelect(); break;
                case "matching": BuildMatching(); break;
                case "exchange": BuildExchange(); break;
                case "dingque": BuildDingque(); break;
                case "bag": BuildBag(); break;
                case "shop": BuildShop(); break;
                case "chest": BuildChest(); break;
                case "signin": BuildSignin(); break;
                case "quest": BuildQuest(); break;
                case "rank": BuildRank(); break;
                case "leaderboard": BuildLeaderboard(); break;
                case "activity": BuildActivity(); break;
                case "fanlist": BuildFanList(); break;
                case "friend": BuildFriendRoom(); break;
                default: BuildHome(); break;
            }
            BuildDock();
            Play("click");
        }

        void Play(string key)
        {
            if (audio) audio.Play(key);
        }

        void BuildDock()
        {
            MetaUI.Clear(_dock);
            var bar = MetaUI.Image("DockBg", _dock, new Vector2(900, 110), Vector2.zero,
                new Color(0.025f, 0.075f, 0.060f, 0.98f), MetaUI.Rounded);
            bar.type = UnityEngine.UI.Image.Type.Sliced;
            MetaUI.Line(_dock.transform, new Vector2(860, 2), new Vector2(0, 55), new Color(0.98f, 0.83f, 0.45f, 0.32f));
            string[] ids = { "home", "shop", "bag", "quest", "profile" };
            string[] icons = { "馆", "商", "包", "任", "我" };
            string[] labels = { "麻将馆", "商城", "背包", "任务", "我的" };
            for (int i = 0; i < 5; i++)
            {
                string id = ids[i];
                bool active = _pageId == id || (id == "home" && _pageId == "home");
                var color = active ? MetaUI.Gold : MetaUI.Hint;
                var b = MetaUI.Button("Dock_" + id, _dock, new Vector2(170, 96), new Vector2(-360 + i * 180, 0),
                    "", () => SetPage(id), 1, false, new Color(0, 0, 0, 0));
                var img = b.GetComponent<Image>(); img.color = new Color(0, 0, 0, 0);
                var icon = MetaUI.Label("Icon", b.transform, new Vector2(60, 46), new Vector2(0, 18), icons[i], 30, color);
                icon.fontStyle = active ? FontStyle.Bold : FontStyle.Normal;
                MetaUI.Label("Label", b.transform, new Vector2(150, 26), new Vector2(0, -26), labels[i], 17, color);
                if (active && id == "home")
                    MetaUI.Line(b.transform, new Vector2(80, 3), new Vector2(0, -48), MetaUI.Gold);
            }
        }

        void PageHeader(string title, string subtitle = "")
        {
            MetaUI.Button("Back", _page, new Vector2(72, 64), new Vector2(-390, 726), "‹", () => SetPage("home"), 42,
                false, new Color(0.08f, 0.22f, 0.17f, 0.95f));
            var t = MetaUI.Label("PageTitle", _page, new Vector2(500, 52), new Vector2(0, 735), title, 40,
                MetaUI.Gold, TextAnchor.MiddleCenter);
            t.fontStyle = FontStyle.Bold;
            if (!string.IsNullOrEmpty(subtitle))
                MetaUI.Label("PageSub", _page, new Vector2(620, 28), new Vector2(0, 696), subtitle, 18, MetaUI.Hint);
            MetaUI.Line(_page, new Vector2(780, 2), new Vector2(0, 668), new Color(0.98f, 0.83f, 0.45f, 0.36f));
        }

        RectTransform PageScroll(string title, string subtitle = "")
        {
            PageHeader(title, subtitle);
            RectTransform content;
            MetaUI.Scroll("PageScroll", _page, new Vector2(900, 1240), new Vector2(0, 20), out content);
            return content;
        }

        void Row(Transform content, float height, string name = "Row", float spacing = 10f)
        {
            var row = MetaUI.Rect(name, content, new Vector2(820, height), Vector2.zero);
            MetaUI.AddToVertical(content, row, height, spacing);
        }

        void HomeBackground()
        {
            var bg = MetaUI.Image("HomeBg", _page, new Vector2(900, 1600), Vector2.zero,
                skin && skin.background ? Color.white : new Color(0.04f, 0.12f, 0.09f),
                skin ? skin.background : null);
            bg.type = UnityEngine.UI.Image.Type.Simple;
            bg.preserveAspect = false;
            var top = MetaUI.Image("TopShade", _page, new Vector2(900, 700), new Vector2(0, 450),
                new Color(0.008f, 0.035f, 0.026f, 0.80f), MetaUI.Rounded);
            top.type = UnityEngine.UI.Image.Type.Simple;
            var bottom = MetaUI.Image("BottomShade", _page, new Vector2(900, 700), new Vector2(0, -450),
                new Color(0.008f, 0.035f, 0.026f, 0.82f), MetaUI.Rounded);
            bottom.type = UnityEngine.UI.Image.Type.Simple;
            if (skin && skin.background)
            {
                var gl = MetaUI.Image("ArtGlow", _page, new Vector2(620, 620), new Vector2(0, 250),
                    new Color(1f, 0.94f, 0.72f, 0.06f), MetaUI.Circle);
                gl.type = UnityEngine.UI.Image.Type.Simple;
            }
        }

        // =================================================================
        // 首页
        // =================================================================
        void ShowHome()
        {
            _pageId = "home";
            ClearPage();
            BuildHome();
            BuildDock();
        }

        void BuildHome()
        {
            HomeBackground();
            var d = MetaProfile.Data;
            // 状态栏
            MetaUI.Label("Status", _page, new Vector2(250, 24), new Vector2(-330, 778), "9:41", 16,
                new Color(0.80f, 0.88f, 0.80f), TextAnchor.MiddleLeft);
            MetaUI.Label("StatusRight", _page, new Vector2(250, 24), new Vector2(330, 778),
                "5G   ▰▰▰   100%", 15, new Color(0.80f, 0.88f, 0.80f), TextAnchor.MiddleRight);

            // 玩家信息
            var avatar = MetaUI.Button("Avatar", _page, new Vector2(108, 108), new Vector2(-350, 690), "",
                () => SetPage("profile"), 1, false, new Color(0, 0, 0, 0));
            var ring = MetaUI.CircleImage("Ring", avatar.transform, new Vector2(106, 106), Vector2.zero,
                new Color(0.98f, 0.82f, 0.42f, 0.95f));
            var face = MetaUI.CircleImage("Face", avatar.transform, new Vector2(88, 88), Vector2.zero,
                new Color(0.10f, 0.28f, 0.22f, 1f));
            MetaUI.Label("Initial", avatar.transform, new Vector2(80, 70), Vector2.zero, "飞", 42, MetaUI.Gold);
            var lv = MetaUI.Panel("LvBadge", avatar.transform, new Vector2(72, 28), new Vector2(0, -50),
                new Color(0.08f, 0.14f, 0.11f, 0.96f));
            MetaUI.Label("LvText", lv.transform, new Vector2(70, 24), Vector2.zero, "Lv.18", 16, MetaUI.Gold);

            var name = MetaUI.Label("PlayerName", _page, new Vector2(330, 40), new Vector2(-150, 720),
                d.playerName, 32, MetaUI.Cream, TextAnchor.MiddleLeft);
            name.fontStyle = FontStyle.Bold;
            MetaUI.Label("Rank", _page, new Vector2(320, 28), new Vector2(-155, 686),
                "♛  " + d.rankName + "   ·   今日 +38 番", 17, MetaUI.Gold, TextAnchor.MiddleLeft);
            MetaUI.Bar(_page, new Vector2(340, 8), new Vector2(-160, 660), (float)d.exp / Mathf.Max(1, d.expMax),
                new Color(0.98f, 0.80f, 0.38f, 1f));
            MetaUI.Label("Exp", _page, new Vector2(340, 20), new Vector2(-160, 640),
                "经验 " + d.exp + " / " + d.expMax + "   ·   距雀杰还差 2★", 14, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.IconButton("Gear", _page, new Vector2(64, 64), new Vector2(376, 694), "⚙", () => SetPage("settings"));

            // 资源栏
            BuildCurrency(-282, "铜钱", d.coins, () => SetPage("shop"), "＋");
            BuildCurrency(0, "钻石", d.diamonds, () => SetPage("shop"), "＋");
            BuildCurrency(282, "房卡", d.roomCards, () => SetPage("friend"), "＋");

            // 玩法主卡
            var main = MetaUI.Panel("ModeMain", _page, new Vector2(820, 262), new Vector2(0, 430),
                new Color(0.035f, 0.105f, 0.080f, 0.94f), true);
            MetaUI.Border(main.transform, new Vector2(820, 262), Vector2.zero, 2f,
                new Color(0.98f, 0.83f, 0.45f, 0.52f));
            MetaUI.Label("MainKicker", main.transform, new Vector2(300, 24), new Vector2(-260, 105),
                "本周主推 · 四川麻将", 16, MetaUI.GoldSoft, TextAnchor.MiddleLeft);
            var mt = MetaUI.Label("MainTitle", main.transform, new Vector2(400, 58), new Vector2(-200, 60),
                "血战到底", 48, MetaUI.Cream, TextAnchor.MiddleLeft);
            mt.fontStyle = FontStyle.Bold;
            MetaUI.Label("MainDesc", main.transform, new Vector2(560, 30), new Vector2(-170, 20),
                "4 人 · 定缺 · 三家胡牌或摸完牌结束", 18, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("MainTag", main.transform, new Vector2(150, 30), new Vector2(320, 90),
                "国潮 · 墨玉金", 16, MetaUI.Gold, TextAnchor.MiddleRight);
            // 胶囊
            string[] chips = { "血流成河", "红中血流", "换三张", "推倒胡", "好友房" };
            for (int i = 0; i < chips.Length; i++)
            {
                int idx = i;
                var chip = MetaUI.Button("Chip" + i, main.transform, new Vector2(136, 38),
                    new Vector2(-302 + i * 146, -52), chips[i], () =>
                    {
                        if (idx == 4) SetPage("friend");
                        else { _selectedMode = ModeIds[idx]; StartMatching(ModeTitles[idx] + " · 初级场"); }
                    }, 16, false, new Color(0.12f, 0.30f, 0.23f, 0.95f));
            }
            MetaUI.Button("QuickStart", main.transform, new Vector2(360, 66), new Vector2(185, -105),
                "快速开始 · 初级场 3,000", () => StartMatching("血战到底 · 初级场"), 24, true);

            // 三个场次
            BuildRoomCard(_page, -270, 250, "初级场", "3,000", "底分 1,000 · 随时开", false, "初级场");
            BuildRoomCard(_page, 0, 250, "中级场", "30,000", "需 Lv.15 · 底分 10,000", false, "中级场");
            BuildRoomCard(_page, 270, 250, "高级场", "300,000", "Lv.30 解锁", true, "高级场");

            // 活动横幅
            var banner = MetaUI.Panel("ActivityBanner", _page, new Vector2(820, 166), new Vector2(0, 75),
                new Color(0.04f, 0.12f, 0.09f, 0.92f), true);
            var art = MetaUI.Image("Art", banner.transform, new Vector2(820, 166), Vector2.zero,
                new Color(1f, 1f, 1f, 0.48f), skin ? skin.background : null);
            art.type = UnityEngine.UI.Image.Type.Simple;
            art.preserveAspect = false;
            MetaUI.Label("Kicker", banner.transform, new Vector2(300, 24), new Vector2(-240, 50),
                "限时活动 · 11.20 - 12.04", 15, MetaUI.GoldSoft, TextAnchor.MiddleLeft);
            MetaUI.Label("Title", banner.transform, new Vector2(600, 42), new Vector2(-80, 12),
                "国潮雀神赛 · 赢限定牌背", 30, MetaUI.Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("Sub", banner.transform, new Vector2(600, 24), new Vector2(-80, -24),
                "每日完成 3 局即可参与抽奖", 15, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Button("Enter", banner.transform, new Vector2(130, 42), new Vector2(330, 0), "去参赛",
                () => SetPage("activity"), 17, true);

            // 六宫格
            BuildGridItem(-280, -140, "任", "任务", "3 个可领", () => SetPage("quest"), true);
            BuildGridItem(0, -140, "签", "签到", "第 4 天", () => SetPage("signin"), false);
            BuildGridItem(280, -140, "段", "段位", "雀士 II", () => SetPage("rank"), false);
            BuildGridItem(-280, -245, "榜", "排行", "本周第 8", () => SetPage("leaderboard"), false);
            BuildGridItem(0, -245, "友", "好友房", "邀请开黑", () => SetPage("friend"), false);
            BuildGridItem(280, -245, "赛", "活动", "雀神赛", () => SetPage("activity"), false);

            // 段位卡
            var rank = MetaUI.Panel("RankCard", _page, new Vector2(820, 126), new Vector2(0, -365),
                new Color(0.035f, 0.105f, 0.080f, 0.94f), true);
            MetaUI.CircleImage("Medal", rank.transform, new Vector2(82, 82), new Vector2(-350, 0),
                new Color(0.98f, 0.82f, 0.42f, 0.95f));
            MetaUI.Label("MedalTxt", rank.transform, new Vector2(76, 70), new Vector2(-350, 0), "雀", 30, MetaUI.Gold);
            MetaUI.Label("RankTitle", rank.transform, new Vector2(300, 30), new Vector2(-210, 28),
                "当前段位  " + d.rankName, 20, MetaUI.Cream, TextAnchor.MiddleLeft);
            MetaUI.Label("RankStats", rank.transform, new Vector2(450, 24), new Vector2(-180, -8),
                "距雀杰还差 2★   ·   近20局 " + d.recentWin + "胜" + d.recentLose + "负   ·   场均 " + d.avgFan + "番",
                15, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Bar(rank.transform, new Vector2(330, 8), new Vector2(-210, -44), 0.62f, MetaUI.Gold);
            MetaUI.Button("RankGo", rank.transform, new Vector2(120, 42), new Vector2(330, 0), "查看",
                () => SetPage("rank"), 16, true);

            // 底部提示
            MetaUI.Label("FootHint", _page, new Vector2(700, 24), new Vector2(0, -590),
                "点击底部五签浏览完整系统 · 所有数据保存在本机", 14, new Color(0.58f, 0.68f, 0.60f));
        }

        void BuildCurrency(float x, string label, int value, Action onClick, string plus)
        {
            var pill = MetaUI.Button("Cur_" + label, _page, new Vector2(264, 54), new Vector2(x, 580), "",
                onClick, 1, false, new Color(0.035f, 0.105f, 0.080f, 0.92f));
            MetaUI.Label("Name", pill.transform, new Vector2(84, 24), new Vector2(-82, 10), label, 14, MetaUI.Hint);
            MetaUI.Label("Num", pill.transform, new Vector2(130, 30), new Vector2(-6, -10), MetaUI.Num(value), 21,
                MetaUI.Cream);
            MetaUI.Label("Plus", pill.transform, new Vector2(40, 40), new Vector2(105, 1), plus, 26, MetaUI.Gold);
        }

        void BuildRoomCard(Transform parent, float x, float y, string title, string cost, string sub, bool locked, string room)
        {
            var card = MetaUI.Panel("Room_" + title, parent, new Vector2(260, 96), new Vector2(x, y),
                new Color(0.035f, 0.10f, 0.078f, 0.92f), true);
            MetaUI.Label("Title", card.transform, new Vector2(240, 26), new Vector2(0, 26), title, 21, MetaUI.Cream);
            MetaUI.Label("Cost", card.transform, new Vector2(240, 28), new Vector2(0, 0), "底分 " + cost, 18,
                MetaUI.Gold);
            MetaUI.Label("Sub", card.transform, new Vector2(240, 22), new Vector2(0, -28), sub, 14,
                locked ? new Color(0.70f, 0.48f, 0.36f) : MetaUI.Hint);
            var btn = card.gameObject.AddComponent<Button>();
            btn.targetGraphic = card.GetComponent<Image>();
            if (!locked)
            {
                btn.onClick.AddListener(() =>
                {
                    _selectedRoom = room;
                    StartMatching("血战到底 · " + room);
                });
            }
            else
            {
                btn.onClick.AddListener(() => MetaUI.Toast("高级场需要 Lv.30，当前 Lv." + MetaProfile.Data.level, MetaUI.Gold));
            }
        }

        void BuildGridItem(float x, float y, string icon, string title, string sub, Action action, bool dot)
        {
            var cell = MetaUI.Button("Grid_" + title, _page, new Vector2(260, 88), new Vector2(x, y), "",
                action, 1, false, new Color(0.035f, 0.105f, 0.080f, 0.92f));
            var ic = MetaUI.Label("Icon", cell.transform, new Vector2(54, 54), new Vector2(-86, 0), icon, 28, MetaUI.Gold);
            ic.fontStyle = FontStyle.Bold;
            MetaUI.Label("Title", cell.transform, new Vector2(150, 26), new Vector2(20, 16), title, 20, MetaUI.Cream, TextAnchor.MiddleLeft);
            MetaUI.Label("Sub", cell.transform, new Vector2(150, 22), new Vector2(20, -14), sub, 14, MetaUI.Hint, TextAnchor.MiddleLeft);
            if (dot)
                MetaUI.CircleImage("RedDot", cell.transform, new Vector2(12, 12), new Vector2(110, 28), MetaUI.Red);
        }

        // =================================================================
        // 个人主页
        // =================================================================
        void BuildProfile()
        {
            HomeBackground();
            var c = PageScroll("个人主页", "人设 · 战绩 · 装扮 · 称号");
            var d = MetaProfile.Data;
            var head = MetaUI.Rect("Head", c, new Vector2(820, 210), Vector2.zero);
            MetaUI.AddToVertical(c, head, 210);
            MetaUI.Panel("HeadBg", head, new Vector2(820, 190), new Vector2(0, 0), new Color(0.035f, 0.105f, 0.080f, 0.92f));
            MetaUI.CircleImage("AvatarRing", head, new Vector2(126, 126), new Vector2(-300, 20), new Color(0.98f, 0.82f, 0.42f, 0.9f));
            MetaUI.CircleImage("Avatar", head, new Vector2(108, 108), new Vector2(-300, 20), new Color(0.10f, 0.28f, 0.22f, 1f));
            MetaUI.Label("Face", head, new Vector2(100, 80), new Vector2(-300, 20), "飞", 46, MetaUI.Gold);
            MetaUI.Label("Name", head, new Vector2(380, 44), new Vector2(-150, 45), d.playerName, 34, MetaUI.Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("Meta", head, new Vector2(480, 25), new Vector2(-100, 10),
                "ID " + d.playerId + "   ·   珠海   ·   加入 286 天", 15, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("Tags", head, new Vector2(450, 28), new Vector2(-110, -24),
                "♛ " + d.rankName + "    胜率 58%    魅力 1,240", 17, MetaUI.Gold, TextAnchor.MiddleLeft);
            MetaUI.Label("Exp", head, new Vector2(460, 20), new Vector2(-100, -58),
                "Lv." + d.level + "  经验 " + d.exp + "/" + d.expMax, 14, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Bar(head, new Vector2(430, 7), new Vector2(-90, -76), (float)d.exp / Mathf.Max(1, d.expMax));

            // 四格
            var stats = MetaUI.Rect("Stats", c, new Vector2(820, 100), Vector2.zero);
            MetaUI.AddToVertical(c, stats, 100);
            string[] labels = { "胜局", "自摸", "最高番", "场均" };
            string[] values = { d.wins.ToString(), d.selfDraws.ToString(), d.bestFan + "番", d.avgFan + "番" };
            for (int i = 0; i < 4; i++)
            {
                var box = MetaUI.Panel("Stat" + i, stats, new Vector2(192, 84), new Vector2(-309 + i * 206, 0),
                    new Color(0.035f, 0.105f, 0.080f, 0.92f));
                MetaUI.Label("V", box.transform, new Vector2(170, 40), new Vector2(0, 11), values[i], 27, MetaUI.Gold);
                MetaUI.Label("L", box.transform, new Vector2(170, 22), new Vector2(0, -26), labels[i], 14, MetaUI.Hint);
            }

            SectionTitle(c, "最近战绩");
            var recent = MetaUI.Rect("Recent", c, new Vector2(820, 250), Vector2.zero);
            MetaUI.AddToVertical(c, recent, 250);
            MetaUI.Panel("RecentBg", recent, new Vector2(820, 238), Vector2.zero);
            for (int i = 0; i < d.recentModes.Length && i < 3; i++)
            {
                float y = 78 - i * 72;
                MetaUI.Label("Mode" + i, recent, new Vector2(500, 26), new Vector2(-120, y + 12), d.recentModes[i], 18,
                    MetaUI.Cream, TextAnchor.MiddleLeft);
                MetaUI.Label("Detail" + i, recent, new Vector2(500, 22), new Vector2(-120, y - 16), d.recentDetails[i], 14,
                    MetaUI.Hint, TextAnchor.MiddleLeft);
                int val = d.recentValues[i];
                MetaUI.Label("Val" + i, recent, new Vector2(160, 32), new Vector2(310, y),
                    (val >= 0 ? "+" : "") + MetaUI.Num(val), 20, val >= 0 ? MetaUI.Green : MetaUI.Red, TextAnchor.MiddleRight);
                if (i < 2) MetaUI.Line(recent, new Vector2(740, 1), new Vector2(0, y - 38), new Color(0.6f, 0.72f, 0.60f, 0.18f));
            }

            SectionTitle(c, "当前装扮");
            var dress = MetaUI.Rect("Dress", c, new Vector2(820, 116), Vector2.zero);
            MetaUI.AddToVertical(c, dress, 116);
            string[] dLabels = { "牌面", "牌背", "桌布", "胡牌特效" };
            string[] dValues = { d.equipTile, d.equipBack, d.equipCloth, d.equipEffect };
            for (int i = 0; i < 4; i++)
            {
                var box = MetaUI.Panel("Dress" + i, dress, new Vector2(192, 100), new Vector2(-309 + i * 206, 0));
                MetaUI.Label("T", box.transform, new Vector2(170, 22), new Vector2(0, 28), dLabels[i], 13, MetaUI.Hint);
                MetaUI.Label("V", box.transform, new Vector2(170, 28), new Vector2(0, 0), dValues[i], 18, MetaUI.Gold);
                MetaUI.Label("Lv", box.transform, new Vector2(170, 20), new Vector2(0, -26), "已装备", 13, MetaUI.Hint);
            }
            MetaUI.Button("ToBag", c, new Vector2(300, 58), Vector2.zero, "去背包更换装扮", () => SetPage("bag"), 20, true);
        }

        // =================================================================
        // 设置
        // =================================================================
        void BuildSettings()
        {
            HomeBackground();
            var c = PageScroll("设置", "音效 · 操作 · 账号与缓存");
            var d = MetaProfile.Data;
            ToggleRow(c, "音效总开关", d.soundOn, v => { d.soundOn = v; if (audio) audio.muted = !v; Save(); });
            ToggleRow(c, "背景音乐", d.musicOn, v => { d.musicOn = v; Save(); });
            ToggleRow(c, "语音报牌", d.voiceOn, v => { d.voiceOn = v; Save(); });
            ToggleRow(c, "自动托管", d.autoTrustee, v => { d.autoTrustee = v; Save(); });
            ToggleRow(c, "震动反馈", d.vibrateOn, v => { d.vibrateOn = v; Save(); });
            ToggleRow(c, "高帧率模式", d.highFps, v => { d.highFps = v; Application.targetFrameRate = v ? 60 : 30; Save(); });
            ToggleRow(c, "仅 Wi-Fi 下载资源", d.wifiOnly, v => { d.wifiOnly = v; Save(); });

            SectionTitle(c, "账号与缓存");
            var info = MetaUI.Rect("Account", c, new Vector2(820, 170), Vector2.zero);
            MetaUI.AddToVertical(c, info, 170);
            MetaUI.Panel("InfoBg", info, new Vector2(820, 160), Vector2.zero);
            MetaUI.Label("Account", info, new Vector2(760, 26), new Vector2(0, 52), "账号：" + d.playerName + " · ID " + d.playerId, 17, MetaUI.Cream, TextAnchor.MiddleLeft);
            MetaUI.Label("Cache", info, new Vector2(760, 26), new Vector2(0, 20), "资源缓存  412 MB   ·   版本 1.0.0", 16, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("Server", info, new Vector2(760, 26), new Vector2(0, -12), "服务：抖音小游戏 · 单机 AI 对局", 15, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Button("Clear", info, new Vector2(210, 44), new Vector2(-190, -60), "清理缓存", () =>
            {
                Caching.ClearCache();
                MetaUI.Toast("缓存已清理，资源将在下次进入时重建", MetaUI.Gold);
            }, 17, false);
            MetaUI.Button("Copy", info, new Vector2(180, 44), new Vector2(20, -60), "复制 ID", () =>
            {
                GUIUtility.systemCopyBuffer = d.playerId;
                MetaUI.Toast("已复制玩家 ID：" + d.playerId, MetaUI.Gold);
            }, 17, false);
            MetaUI.Button("Logout", info, new Vector2(180, 44), new Vector2(230, -60), "退出登录", () =>
            {
                MetaUI.Toast("单机版本：已保留本地资料，退出仅返回大厅", MetaUI.Gold);
            }, 17, false);

            SectionTitle(c, "规则与数据");
            MetaUI.Button("Rules", c, new Vector2(820, 58), Vector2.zero, "打开玩法说明与番型图鉴", () => SetPage("fanlist"), 20, false);
            MetaUI.Button("Reset", c, new Vector2(820, 58), Vector2.zero, "重置本机战绩（不影响货币）", () =>
            {
                TTMJStats.Reset();
                MetaUI.Toast("本机战绩已重置", MetaUI.Gold);
            }, 20, false);
        }

        void ToggleRow(Transform content, string label, bool initial, Action<bool> onChange)
        {
            var row = MetaUI.Rect("Toggle_" + label, content, new Vector2(820, 82), Vector2.zero);
            MetaUI.AddToVertical(content, row, 82);
            var bg = MetaUI.Panel("Bg", row, new Vector2(820, 72), Vector2.zero);
            MetaUI.Label("Label", row, new Vector2(560, 28), new Vector2(-110, 0), label, 20, MetaUI.Cream, TextAnchor.MiddleLeft);
            var pill = MetaUI.Panel("Pill", row, new Vector2(96, 44), new Vector2(330, 0),
                new Color(0.12f, 0.30f, 0.23f, 0.95f), true);
            var knob = MetaUI.CircleImage("Knob", pill.transform, new Vector2(36, 36),
                new Vector2(initial ? 22 : -22, 0), initial ? MetaUI.Gold : new Color(0.52f, 0.60f, 0.54f));
            var state = initial;
            var btn = pill.gameObject.AddComponent<Button>();
            btn.targetGraphic = pill.GetComponent<Image>();
            btn.onClick.AddListener(() =>
            {
                state = !state;
                knob.rectTransform.anchoredPosition = new Vector2(state ? 22 : -22, 0);
                knob.color = state ? MetaUI.Gold : new Color(0.52f, 0.60f, 0.54f);
                pill.color = state ? new Color(0.12f, 0.30f, 0.23f, 0.95f) : new Color(0.10f, 0.14f, 0.12f, 0.9f);
                onChange(state);
                Play("click");
            });
        }

        // =================================================================
        // 玩法 / 匹配
        // =================================================================
        void BuildModeSelect()
        {
            HomeBackground();
            PageHeader("玩法与场次", "血战 · 血流 · 红中 · 换三张 · 推倒胡");
            var content = MetaUI.Rect("Content", _page, new Vector2(900, 1240), new Vector2(0, 20));
            var scroll = content.gameObject.AddComponent<ScrollRect>();
            var viewport = MetaUI.Rect("Viewport", content, new Vector2(900, 1240), Vector2.zero);
            viewport.gameObject.AddComponent<Image>().color = new Color(1, 1, 1, 0.002f);
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var list = MetaUI.Rect("List", viewport, new Vector2(860, 1240), Vector2.zero);
            list.anchorMin = new Vector2(0.5f, 1); list.anchorMax = new Vector2(0.5f, 1); list.pivot = new Vector2(0.5f, 1);
            var v = list.gameObject.AddComponent<VerticalLayoutGroup>();
            v.childAlignment = TextAnchor.UpperCenter; v.spacing = 8; v.padding = new RectOffset(0, 0, 0, 20);
            v.childControlWidth = true; v.childControlHeight = false; v.childForceExpandWidth = true;
            var fit = list.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport; scroll.content = list; scroll.horizontal = false; scroll.vertical = true;

            // 大玩法卡
            var hero = MetaUI.Rect("Hero", list, new Vector2(820, 210), Vector2.zero);
            MetaUI.AddToVertical(list, hero, 210);
            var heroBg = MetaUI.Panel("Bg", hero, new Vector2(820, 200), Vector2.zero, new Color(0.035f, 0.105f, 0.080f, 0.96f));
            MetaUI.Label("Kicker", hero, new Vector2(300, 24), new Vector2(-250, 76), "玩法主推", 15, MetaUI.GoldSoft, TextAnchor.MiddleLeft);
            MetaUI.Label("Title", hero, new Vector2(400, 52), new Vector2(-150, 35), "血战到底", 42, MetaUI.Cream, TextAnchor.MiddleLeft);
            MetaUI.Label("Desc", hero, new Vector2(620, 28), new Vector2(-80, -8), "4 人 · 定缺 · 三家胡牌或摸完牌结束 · 一炮多响", 17, MetaUI.Hint, TextAnchor.MiddleLeft);
            MetaUI.Button("Start", hero, new Vector2(250, 54), new Vector2(245, -55), "快速开始", () => StartMatching("血战到底 · 初级场"), 22, true);

            // Tab
            var tabs = MetaUI.Rect("Tabs", list, new Vector2(820, 54), Vector2.zero);
            MetaUI.AddToVertical(list, tabs, 54);
            string[] tabNames = { "血战到底", "血流成河", "红中血流", "换三张", "推倒胡" };
            for (int i = 0; i < tabNames.Length; i++)
            {
                int idx = i;
                var b = MetaUI.Button("Tab" + i, tabs, new Vector2(154, 48), new Vector2(-328 + i * 164, 0), tabNames[i],
                    () => { _selectedMode = ModeIds[idx]; BuildModeSelect(); }, 17, i == 0, i == 0 ? MetaUI.Gold : new Color(0.10f, 0.24f, 0.18f, 0.94f));
            }

            // 场次
            SectionTitleIn(list, "选择场次 · 血战到底", 48);
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                bool locked = RoomLevels[i] > MetaProfile.Data.level;
                var row = MetaUI.Rect("Room" + i, list, new Vector2(820, 92), Vector2.zero);
                MetaUI.AddToVertical(list, row, 92);
                var bg = MetaUI.Panel("Bg", row, new Vector2(820, 84), Vector2.zero, locked ? new Color(0.05f, 0.08f, 0.07f, 0.85f) : new Color(0.035f, 0.105f, 0.080f, 0.92f), true);
                MetaUI.Label("Title", row, new Vector2(280, 32), new Vector2(-190, 12), RoomNames[i], 23, MetaUI.Cream, TextAnchor.MiddleLeft);
                MetaUI.Label("Desc", row, new Vector2(380, 24), new Vector2(-70, -20), "底分 " + MetaUI.Num(RoomCosts[i]) + " · 人数 4 / 4 · 奖池 " + MetaUI.Num(RoomCosts[i] * 3), 14, MetaUI.Hint, TextAnchor.MiddleLeft);
                if (locked)
                {
                    MetaUI.Label("Lock", row, new Vector2(170, 28), new Vector2(310, 0), "Lv." + RoomLevels[i] + " 解锁", 17, new Color(0.76f, 0.52f, 0.38f), TextAnchor.MiddleRight);
                }
                else
                {
                    MetaUI.Button("Enter", row, new Vector2(126, 46), new Vector2(320, 0), "进入", () =>
                    {
                        _selectedRoom = RoomNames[idx];
                        StartMatching("血战到底 · " + RoomNames[idx]);
                    }, 17, true);
                }
            }

            // 底部两个入口
            var foot = MetaUI.Rect("Foot", list, new Vector2(820, 70), Vector2.zero);
            MetaUI.AddToVertical(list, foot, 70);
            MetaUI.Button("Exchange", foot, new Vector2(390, 56), new Vector2(-200, 0), "换三张设置", () => SetPage("exchange"), 18, false);
            MetaUI.Button("Dingque", foot, new Vector2(390, 56), new Vector2(200, 0), "定缺演示", () => SetPage("dingque"), 18, false);
        }

        void BuildMatching()
        {
            HomeBackground();
            _matching = true;
            var wrap = MetaUI.Panel("Matching", _page, new Vector2(820, 620), new Vector2(0, 40),
                new Color(0.025f, 0.08f, 0.06f, 0.94f), true);
            MetaUI.Border(wrap.transform, new Vector2(820, 620), Vector2.zero, 2f, new Color(0.98f, 0.83f, 0.45f, 0.55f));
            MetaUI.Label("Title", wrap.transform, new Vector2(700, 48), new Vector2(0, 230), "正在为你匹配牌友", 34, MetaUI.Gold).fontStyle = FontStyle.Bold;
            MetaUI.Label("Mode", wrap.transform, new Vector2(700, 30), new Vector2(0, 185), _selectedRoom + "   ·   血战到底", 20, MetaUI.Cream);
            // 转盘
            var ring = MetaUI.CircleImage("Ring", wrap.transform, new Vector2(150, 150), new Vector2(0, 50), new Color(0.98f, 0.82f, 0.42f, 0.95f));
            var inner = MetaUI.CircleImage("Inner", wrap.transform, new Vector2(130, 130), new Vector2(0, 50), new Color(0.04f, 0.14f, 0.10f, 1f));
            MetaUI.Label("Mark", wrap.transform, new Vector2(120, 100), new Vector2(0, 50), "萬", 60, MetaUI.Gold);
            var spin = wrap.gameObject.AddComponent<UISpin>();
            spin.target = ring.rectTransform;
            // 头像
            for (int i = 0; i < 3; i++)
            {
                var av = MetaUI.CircleImage("P" + i, wrap.transform, new Vector2(64, 64), new Vector2(-220 + i * 220, -90), new Color(0.12f, 0.30f, 0.23f, 1f));
                MetaUI.Label("N" + i, wrap.transform, new Vector2(120, 24), new Vector2(-220 + i * 220, -130), i == 0 ? "云隐·阿飞" : (i == 1 ? "牌友·小满" : "牌友·老K"), 14, MetaUI.Hint);
            }
            MetaUI.Label("Tip", wrap.transform, new Vector2(700, 26), new Vector2(0, -185), "预计 3 秒 · 匹配成功后自动进入牌桌", 16, MetaUI.Hint);
            MetaUI.Button("Cancel", wrap.transform, new Vector2(220, 52), new Vector2(0, -245), "取消匹配", () =>
            {
                StopMatching();
                SetPage("mode");
            }, 18, false);
            if (_matchCo != null) StopCoroutine(_matchCo);
            _matchCo = StartCoroutine(MatchRoutine());
        }

        void StartMatching(string title)
        {
            _selectedRoom = title.Contains("·") ? title.Split('·')[1].Trim() : "初级场";
            TTMJModeCatalog.SelectedId = _selectedMode;
            _pageId = "matching";
            ClearPage();
            BuildMatching();
            BuildDock();
            Play("whoosh");
        }

        void StopMatching()
        {
            _matching = false;
            if (_matchCo != null)
            {
                StopCoroutine(_matchCo);
                _matchCo = null;
            }
        }

        IEnumerator MatchRoutine()
        {
            float wait = 0f;
            while (wait < 2.4f)
            {
                if (!_matching) yield break;
                wait += Time.unscaledDeltaTime;
                yield return null;
            }
            if (!_matching) yield break;
            _matching = false;
            _matchCo = null;
            GameSession.AutoStart = true;
            GameSession.UseSceneFlow = true;
            if (audio) audio.Play("win");
            SceneManager.LoadScene("Main");
        }

        // =================================================================
        // 换三张 / 定缺
        // =================================================================
        void BuildExchange()
        {
            HomeBackground();
            var c = PageScroll("换三张设置", "选择同花色三张，与牌友交换");
            SectionTitle(c, "选择三张同花色牌");
            var slots = MetaUI.Rect("Slots", c, new Vector2(820, 120), Vector2.zero);
            MetaUI.AddToVertical(c, slots, 120);
            for (int i = 0; i < 3; i++)
            {
                var slot = MetaUI.Panel("Slot" + i, slots, new Vector2(120, 104), new Vector2(-140 + i * 140, 0),
                    new Color(0.08f, 0.22f, 0.17f, 0.95f), true);
                MetaUI.Label("T", slot.transform, new Vector2(100, 60), new Vector2(0, 0), i == 0 ? "五万" : (i == 1 ? "六万" : "七万"), 28, MetaUI.Gold);
                MetaUI.Label("L", slot.transform, new Vector2(100, 22), new Vector2(0, -34), "已选", 13, MetaUI.Hint);
            }
            SectionTitle(c, "可交换牌");
            var pool = MetaUI.Rect("Pool", c, new Vector2(820, 220), Vector2.zero);
            MetaUI.AddToVertical(c, pool, 220);
            MetaUI.Panel("PoolBg", pool, new Vector2(820, 210), Vector2.zero);
            string[] tiles = { "二万", "三万", "四万", "五万", "六万", "七万", "八万", "九万" };
            for (int i = 0; i < tiles.Length; i++)
            {
                int idx = i;
                MetaUI.Button("Tile" + i, pool, new Vector2(88, 88), new Vector2(-315 + (i % 4) * 210, 44 - (i / 4) * 104),
                    tiles[i], () => MetaUI.Toast("已选择 " + tiles[idx] + "（演示）", MetaUI.Gold), 16, false,
                    new Color(0.82f, 0.80f, 0.68f, 1f));
            }
            MetaUI.Label("Hint", c, new Vector2(820, 46), Vector2.zero, "换三张只在开局前生效；实战版会与对家随机交换，演示页用于确认交互。", 15, MetaUI.Hint);
            MetaUI.Button("Confirm", c, new Vector2(420, 60), Vector2.zero, "确认交换并开始", () =>
            {
                MetaUI.Toast("换三张完成，进入定缺", MetaUI.Gold);
                SetPage("dingque");
            }, 20, true);
        }

        void BuildDingque()
        {
            HomeBackground();
            var c = PageScroll("定缺演示", "选择一门不胡的牌，打光后才可胡牌");
            SectionTitle(c, "请选择定缺花色");
            var suits = MetaUI.Rect("Suits", c, new Vector2(820, 190), Vector2.zero);
            MetaUI.AddToVertical(c, suits, 190);
            string[] names = { "万", "条", "筒" };
            string[] desc = { "万子 · 108 张中的 36 张", "条子 · 顺子灵活", "筒子 · 刻子较多" };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var b = MetaUI.Button("Suit" + i, suits, new Vector2(250, 150), new Vector2(-270 + i * 270, 0), "", () =>
                {
                    MetaUI.Toast("已定缺 " + names[idx] + "，开局后自动生效", MetaUI.Gold);
                    _selectedMode = "blood";
                    StartMatching("血战到底 · 初级场");
                }, 1, false, new Color(0.035f, 0.10f, 0.078f, 0.95f));
                MetaUI.Label("Suit", b.transform, new Vector2(200, 60), new Vector2(0, 30), names[i], 46, MetaUI.Gold);
                MetaUI.Label("Desc", b.transform, new Vector2(220, 54), new Vector2(0, -40), desc[i], 13, MetaUI.Hint);
            }
            MetaUI.Label("Hint", c, new Vector2(820, 60), Vector2.zero, "当前对局已支持自动定缺；此处为原型交互页，选择后直接开局。", 16, MetaUI.Hint);
            MetaUI.Button("BackMode", c, new Vector2(420, 58), Vector2.zero, "返回玩法选择", () => SetPage("mode"), 18, false);
        }

        // =================================================================
        // 背包 / 商城 / 宝箱
        // =================================================================
        void BuildBag()
        {
            HomeBackground();
            var c = PageScroll("背包", "牌面 / 牌背 / 桌布 / 胡牌特效");
            var d = MetaProfile.Data;
            string[] tabs = { "牌面", "牌背", "桌布", "特效" };
            var tabRow = MetaUI.Rect("Tabs", c, new Vector2(820, 54), Vector2.zero);
            MetaUI.AddToVertical(c, tabRow, 54);
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                MetaUI.Button("Tab" + i, tabRow, new Vector2(195, 48), new Vector2(-300 + i * 200, 0), tabs[i],
                    () => MetaUI.Toast(tabs[idx] + "分类：" + (idx == 0 ? d.equipTile : idx == 1 ? d.equipBack : idx == 2 ? d.equipCloth : d.equipEffect), MetaUI.Gold),
                    17, i == 0, i == 0 ? MetaUI.Gold : new Color(0.10f, 0.24f, 0.18f, 0.94f));
            }
            MetaUI.Label("Progress", c, new Vector2(820, 28), Vector2.zero, "收藏进度 7 / 34   ·   已装备：" + d.equipTile, 15, MetaUI.Hint, TextAnchor.MiddleLeft);

            string[] items = { "国潮金", "竹影绿", "朱砂红", "月白", "墨玉", "青花", "鎏金", "云纹", "雀翎" };
            for (int row = 0; row < 3; row++)
            {
                var r = MetaUI.Rect("Items" + row, c, new Vector2(820, 132), Vector2.zero);
                MetaUI.AddToVertical(c, r, 132);
                for (int col = 0; col < 3; col++)
                {
                    int index = row * 3 + col;
                    var card = MetaUI.Panel("Item" + index, r, new Vector2(250, 118), new Vector2(-270 + col * 270, 0),
                        new Color(0.035f, 0.10f, 0.078f, 0.94f), true);
                    MetaUI.Panel("Swatch", card.transform, new Vector2(210, 58), new Vector2(0, 18),
                        index == 0 ? new Color(0.84f, 0.68f, 0.32f, 0.45f) : new Color(0.16f, 0.38f, 0.28f, 0.55f));
                    MetaUI.Label("Name", card.transform, new Vector2(220, 24), new Vector2(0, -20), items[index], 17, MetaUI.Cream);
                    MetaUI.Label("State", card.transform, new Vector2(220, 20), new Vector2(0, -43), index < 7 ? "已拥有" : "未解锁", 12, index < 7 ? MetaUI.Gold : MetaUI.Hint);
                    var b = card.gameObject.AddComponent<Button>();
                    b.targetGraphic = card.GetComponent<Image>();
                    b.onClick.AddListener(() => MetaUI.Toast(items[index] + " · 已设为当前牌面（演示）", MetaUI.Gold));
                }
            }
            MetaUI.Button("BackProfile", c, new Vector2(420, 58), Vector2.zero, "返回个人主页", () => SetPage("profile"), 18, false);
        }

        void BuildShop()
        {
            HomeBackground();
            var c = PageScroll("商城", "铜钱 / 钻石 / 礼包 / 装扮");
            var d = MetaProfile.Data;
            var top = MetaUI.Rect("Top", c, new Vector2(820, 82), Vector2.zero);
            MetaUI.AddToVertical(c, top, 82);
            MetaUI.Panel("TopBg", top, new Vector2(820, 72), Vector2.zero);
            MetaUI.Label("Coins", top, new Vector2(360, 28), new Vector2(-160, 0), "铜钱 " + MetaUI.Num(d.coins) + "    钻石 " + d.diamonds, 19, MetaUI.Gold, TextAnchor.MiddleLeft);
            MetaUI.Button("Free", top, new Vector2(220, 44), new Vector2(270, 0), "看广告领 500 铜钱", () =>
            {
                MetaProfile.AddCoins(500);
                MetaUI.Toast("已领取 500 铜钱（广告演示）", MetaUI.Gold);
                SetPage("shop");
            }, 15, true);

            SectionTitle(c, "推荐礼包");
            string[] names = { "3,000 铜钱", "30,000 铜钱", "周卡 · 每日领", "新手礼包", "十连抽", "传说牌面" };
            string[] prices = { "¥6", "¥30", "¥18", "¥12", "¥68", "¥128" };
            for (int row = 0; row < 3; row++)
            {
                var r = MetaUI.Rect("Products" + row, c, new Vector2(820, 150), Vector2.zero);
                MetaUI.AddToVertical(c, r, 150);
                for (int col = 0; col < 2; col++)
                {
                    int idx = row * 2 + col;
                    var card = MetaUI.Panel("P" + idx, r, new Vector2(395, 136), new Vector2(-205 + col * 410, 0),
                        new Color(0.035f, 0.10f, 0.078f, 0.94f), true);
                    MetaUI.Label("Name", card.transform, new Vector2(350, 26), new Vector2(-20, 38), names[idx], 18, MetaUI.Cream, TextAnchor.MiddleLeft);
                    MetaUI.Label("Desc", card.transform, new Vector2(350, 22), new Vector2(-20, 12), idx < 2 ? "即时到账 · 单机演示" : "限定装扮 · 收藏", 13, MetaUI.Hint, TextAnchor.MiddleLeft);
                    MetaUI.Button("Buy", card.transform, new Vector2(110, 42), new Vector2(130, -38), prices[idx], () =>
                    {
                        if (idx == 0) { MetaProfile.AddCoins(3000); MetaUI.Toast("已到账 3,000 铜钱（演示）", MetaUI.Gold); }
                        else if (idx == 1) { MetaProfile.AddCoins(30000); MetaUI.Toast("已到账 30,000 铜钱（演示）", MetaUI.Gold); }
                        else MetaUI.Toast("已记录购买：" + names[idx] + "（演示）", MetaUI.Gold);
                        SetPage("shop");
                    }, 16, true);
                }
            }
            MetaUI.Button("Chest", c, new Vector2(820, 58), Vector2.zero, "去雀神宝箱抽奖", () => SetPage("chest"), 20, false);
        }

        void BuildChest()
        {
            HomeBackground();
            var c = PageScroll("雀神宝箱", "限定牌面 · 牌背 · 特效");
            var d = MetaProfile.Data;
            var hero = MetaUI.Rect("Hero", c, new Vector2(820, 300), Vector2.zero);
            MetaUI.AddToVertical(c, hero, 300);
            var bg = MetaUI.Panel("Bg", hero, new Vector2(820, 290), Vector2.zero, new Color(0.05f, 0.14f, 0.10f, 0.95f));
            MetaUI.CircleImage("Chest", hero, new Vector2(160, 160), new Vector2(0, 42), new Color(0.88f, 0.66f, 0.28f, 0.95f));
            MetaUI.Label("ChestTxt", hero, new Vector2(150, 120), new Vector2(0, 42), "箱", 60, new Color(0.16f, 0.10f, 0.03f));
            MetaUI.Label("Title", hero, new Vector2(700, 32), new Vector2(0, -78), "雀神宝箱 · 第 " + d.chestCount + " 次开启", 22, MetaUI.Gold);
            MetaUI.Label("Tip", hero, new Vector2(700, 26), new Vector2(0, -110), "单抽 68 钻石 · 十连 588 钻石 · 必出未拥有", 15, MetaUI.Hint);
            var single = MetaUI.Button("Single", c, new Vector2(390, 58), Vector2.zero, "单抽 68 钻", () =>
            {
                if (!MetaProfile.SpendDiamonds(68)) { MetaUI.Toast("钻石不足，去商城看看", MetaUI.Red); return; }
                d.chestCount++;
                MetaProfile.Save();
                MetaUI.Toast("抽到：月白牌背（演示）", MetaUI.Gold);
                SetPage("chest");
            }, 18, true);
            var ten = MetaUI.Button("Ten", c, new Vector2(390, 58), Vector2.zero, "十连 588 钻", () =>
            {
                if (!MetaProfile.SpendDiamonds(588)) { MetaUI.Toast("钻石不足，十连需要 588 钻石", MetaUI.Red); return; }
                d.chestCount += 10;
                MetaProfile.Save();
                MetaUI.Toast("十连完成：3 个新装扮（演示）", MetaUI.Gold);
                SetPage("chest");
            }, 18, false);
            SectionTitle(c, "奖池预览");
            string[] pool = { "传说牌面 · 鎏金龙纹", "限定牌背 · 朱砂金", "胡牌特效 · 雀神金印", "桌布 · 月下竹影" };
            foreach (var p in pool)
                MetaUI.Label("Pool", c, new Vector2(820, 32), Vector2.zero, "· " + p, 16, MetaUI.Hint, TextAnchor.MiddleLeft);
        }

        // =================================================================
        // 签到 / 任务 / 段位 / 排行 / 活动 / 番型 / 好友房
        // =================================================================
        void BuildSignin()
        {
            HomeBackground();
            var c = PageScroll("七日签到", "每天登录领取资源，连续签到奖励更丰厚");
            var d = MetaProfile.Data;
            var grid = MetaUI.Rect("Grid", c, new Vector2(820, 430), Vector2.zero);
            MetaUI.AddToVertical(c, grid, 430);
            for (int i = 0; i < 7; i++)
            {
                int day = i;
                bool claimed = MetaProfile.IsSigninClaimed(i);
                bool today = MetaProfile.FirstUnclaimedSigninDay() == i;
                var cell = MetaUI.Panel("Day" + i, grid, new Vector2(250, 126),
                    new Vector2(-270 + (i % 3) * 270, 90 - (i / 3) * 140),
                    claimed ? new Color(0.10f, 0.20f, 0.15f, 0.75f) : (today ? new Color(0.20f, 0.30f, 0.15f, 0.95f) : new Color(0.035f, 0.10f, 0.078f, 0.94f)), true);
                MetaUI.Label("Day", cell.transform, new Vector2(220, 24), new Vector2(0, 38), "第 " + (i + 1) + " 天", 15, MetaUI.Hint);
                MetaUI.Label("Reward", cell.transform, new Vector2(220, 30), new Vector2(0, 8),
                    i == 1 ? "10 钻石" : i == 2 ? "竹影绿牌背" : i == 6 ? "15 钻 + 500 铜钱" : "500 铜钱", 17, MetaUI.Gold);
                MetaUI.Label("State", cell.transform, new Vector2(220, 22), new Vector2(0, -28), claimed ? "已领取" : (today ? "可领取" : "未开始"), 13,
                    claimed ? MetaUI.Hint : (today ? MetaUI.Green : MetaUI.Hint));
                var btn = cell.gameObject.AddComponent<Button>();
                btn.targetGraphic = cell.GetComponent<Image>();
                btn.onClick.AddListener(() =>
                {
                    if (!today) { MetaUI.Toast(claimed ? "今天已经领过啦" : "请先领取前面的签到", MetaUI.Gold); return; }
                    int cReward, dReward;
                    if (MetaProfile.ClaimSignin(day, out cReward, out dReward))
                    {
                        MetaUI.Toast("签到成功：+" + cReward + " 铜钱 +" + dReward + " 钻石", MetaUI.Gold);
                        SetPage("signin");
                    }
                });
            }
            MetaUI.Label("Tip", c, new Vector2(820, 60), Vector2.zero,
                "补签规则：每日 1 次免费补签，后续可用 20 钻石补签（演示版仅展示规则）。", 15, MetaUI.Hint);
        }

        void BuildQuest()
        {
            HomeBackground();
            var c = PageScroll("任务", "每日任务 · 红点提示 · 一键领取");
            var tasks = new[]
            {
                new { name = "完成 1 局血战到底", reward = "500 铜钱", progress = Mathf.Clamp(TTMJStats.Games, 0, 1), max = 1, coins = 500 },
                new { name = "赢下 1 局对战", reward = "10 钻石", progress = Mathf.Clamp(MetaProfile.Data.recentWin, 0, 1), max = 1, coins = 0 },
                new { name = "自摸 1 次", reward = "200 铜钱", progress = Mathf.Clamp(MetaProfile.Data.selfDraws, 0, 1), max = 1, coins = 200 }
            };
            for (int i = 0; i < tasks.Length; i++)
            {
                int idx = i;
                bool claimed = MetaProfile.IsTaskClaimed(i);
                bool done = tasks[i].progress >= tasks[i].max;
                var row = MetaUI.Rect("Task" + i, c, new Vector2(820, 108), Vector2.zero);
                MetaUI.AddToVertical(c, row, 108);
                var bg = MetaUI.Panel("Bg", row, new Vector2(820, 98), Vector2.zero);
                MetaUI.Label("Name", row, new Vector2(500, 28), new Vector2(-110, 22), tasks[i].name, 18, MetaUI.Cream, TextAnchor.MiddleLeft);
                MetaUI.Label("Reward", row, new Vector2(400, 22), new Vector2(-110, -8), "奖励：" + tasks[i].reward, 14, MetaUI.Gold, TextAnchor.MiddleLeft);
                MetaUI.Bar(row, new Vector2(300, 7), new Vector2(-120, -32), (float)tasks[i].progress / tasks[i].max);
                MetaUI.Button("Claim", row, new Vector2(130, 46), new Vector2(310, 0),
                    claimed ? "已领取" : (done ? "领取" : "进行中"), () =>
                    {
                        if (claimed) { MetaUI.Toast("该任务已领取", MetaUI.Gold); return; }
                        if (!done) { MetaUI.Toast("任务尚未完成，先去牌桌打一局吧", MetaUI.Gold); return; }
                        MetaProfile.ClaimTask(idx, tasks[idx].coins, tasks[idx].coins == 0 ? 10 : 0);
                        MetaUI.Toast("任务奖励已领取", MetaUI.Gold);
                        SetPage("quest");
                    }, 16, done && !claimed, done && !claimed ? MetaUI.Gold : new Color(0.10f, 0.24f, 0.18f, 0.94f));
            }
            MetaUI.Label("Tip", c, new Vector2(820, 40), Vector2.zero, "任务每自然日 0 点刷新，进度与本地战绩同步。", 15, MetaUI.Hint);
        }

        void BuildRank()
        {
            HomeBackground();
            var c = PageScroll("段位", "雀士 → 雀杰 → 雀豪 → 雀圣");
            var d = MetaProfile.Data;
            var hero = MetaUI.Rect("Hero", c, new Vector2(820, 260), Vector2.zero);
            MetaUI.AddToVertical(c, hero, 260);
            MetaUI.Panel("Bg", hero, new Vector2(820, 250), Vector2.zero, new Color(0.035f, 0.105f, 0.080f, 0.95f));
            MetaUI.CircleImage("Medal", hero, new Vector2(150, 150), new Vector2(0, 55), new Color(0.98f, 0.82f, 0.42f, 0.9f));
            MetaUI.Label("Mark", hero, new Vector2(130, 120), new Vector2(0, 55), "雀", 56, new Color(0.18f, 0.12f, 0.04f));
            MetaUI.Label("Rank", hero, new Vector2(700, 40), new Vector2(0, -50), d.rankName + "   ·   " + d.rankStars + "★", 30, MetaUI.Gold);
            MetaUI.Bar(hero, new Vector2(500, 10), new Vector2(0, -86), 0.62f, MetaUI.Gold);
            MetaUI.Label("Next", hero, new Vector2(700, 24), new Vector2(0, -108), "距雀杰还差 2★ · 再赢 2 局即可晋级", 15, MetaUI.Hint);

            SectionTitle(c, "段位阶梯");
            string[] tiers = { "雀士 I", "雀士 II", "雀士 III", "雀杰", "雀豪", "雀圣" };
            for (int i = 0; i < tiers.Length; i++)
            {
                var row = MetaUI.Rect("Tier" + i, c, new Vector2(820, 58), Vector2.zero);
                MetaUI.AddToVertical(c, row, 58);
                var bg = MetaUI.Panel("Bg", row, new Vector2(820, 50), Vector2.zero,
                    i == 1 ? new Color(0.18f, 0.26f, 0.12f, 0.95f) : MetaUI.PanelSoft);
                MetaUI.Label("Name", row, new Vector2(500, 28), new Vector2(-120, 0), tiers[i], 20, i == 1 ? MetaUI.Gold : MetaUI.Cream, TextAnchor.MiddleLeft);
                MetaUI.Label("Req", row, new Vector2(300, 24), new Vector2(350, 0), i == 0 ? "已达成" : (i == 1 ? "当前 · 2★" : "需 " + (i * 2) + "★"), 14, MetaUI.Hint, TextAnchor.MiddleRight);
            }
            MetaUI.Label("Tip", c, new Vector2(820, 50), Vector2.zero, "段位只升不降；每局按番型与名次结算段位积分。", 15, MetaUI.Hint);
        }

        void BuildLeaderboard()
        {
            HomeBackground();
            var c = PageScroll("排行榜", "本周 · 全国牌友");
            var tabs = MetaUI.Rect("Tabs", c, new Vector2(820, 54), Vector2.zero);
            MetaUI.AddToVertical(c, tabs, 54);
            string[] tabNames = { "番数榜", "胜率榜", "连胜榜", "好友榜" };
            for (int i = 0; i < tabNames.Length; i++)
            {
                int idx = i;
                MetaUI.Button("Tab" + i, tabs, new Vector2(195, 46), new Vector2(-300 + i * 200, 0), tabNames[i],
                    () => MetaUI.Toast(tabNames[idx] + "：本周数据已更新", MetaUI.Gold), 16, i == 0,
                    i == 0 ? MetaUI.Gold : new Color(0.10f, 0.24f, 0.18f, 0.94f));
            }
            string[] names = { "云隐·阿飞", "牌友·小满", "老K", "竹林客", "十三幺", "南风", "白板", "發财" };
            int[] scores = { 48, 42, 39, 36, 33, 31, 28, 26 };
            for (int i = 0; i < names.Length; i++)
            {
                var row = MetaUI.Rect("Rank" + i, c, new Vector2(820, 66), Vector2.zero);
                MetaUI.AddToVertical(c, row, 66);
                var bg = MetaUI.Panel("Bg", row, new Vector2(820, 58), Vector2.zero,
                    i < 3 ? new Color(0.18f, 0.22f, 0.12f, 0.88f) : MetaUI.PanelSoft);
                MetaUI.Label("No", row, new Vector2(70, 40), new Vector2(-360, 0), (i + 1).ToString(), 22,
                    i < 3 ? MetaUI.Gold : MetaUI.Hint);
                MetaUI.Label("Name", row, new Vector2(400, 26), new Vector2(-100, 0), names[i], 18, MetaUI.Cream, TextAnchor.MiddleLeft);
                MetaUI.Label("Score", row, new Vector2(200, 26), new Vector2(300, 0), scores[i] + " 番", 18, MetaUI.Gold, TextAnchor.MiddleRight);
            }
            MetaUI.Label("Me", c, new Vector2(820, 70), Vector2.zero, "我的本周排名：#8   ·   26 番   ·   再赢 2 局进入前 5", 16, MetaUI.Gold);
        }

        void BuildActivity()
        {
            HomeBackground();
            var c = PageScroll("活动", "国潮雀神赛 · 限时开启");
            string[] titles = { "国潮雀神赛", "每日首胜", "好友开黑季" };
            string[] descs = { "赢限定牌背 · 11.20 - 12.04", "每日首胜领 500 铜钱", "邀请好友组队，双方得房卡" };
            for (int i = 0; i < titles.Length; i++)
            {
                int idx = i;
                var card = MetaUI.Rect("Act" + i, c, new Vector2(820, 180), Vector2.zero);
                MetaUI.AddToVertical(c, card, 180);
                var bg = MetaUI.Panel("Bg", card, new Vector2(820, 170), Vector2.zero, new Color(0.035f, 0.105f, 0.080f, 0.94f), true);
                MetaUI.Label("Title", card, new Vector2(600, 34), new Vector2(-80, 50), titles[i], 27, MetaUI.Gold, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
                MetaUI.Label("Desc", card, new Vector2(650, 26), new Vector2(-30, 12), descs[i], 16, MetaUI.Hint, TextAnchor.MiddleLeft);
                MetaUI.Label("Date", card, new Vector2(600, 22), new Vector2(-80, -22), "进行中 · 剩余 14 天", 13, MetaUI.Green, TextAnchor.MiddleLeft);
                MetaUI.Button("Go", card, new Vector2(130, 44), new Vector2(320, 0), "去完成", () =>
                {
                    if (idx == 1) { MetaProfile.AddCoins(500); MetaUI.Toast("每日首胜奖励 +500 铜钱", MetaUI.Gold); }
                    else MetaUI.Toast("已打开活动：" + titles[idx], MetaUI.Gold);
                }, 16, true);
            }
            MetaUI.Label("Tip", c, new Vector2(820, 50), Vector2.zero, "活动数据由服务端下发；当前单机版使用本地活动表。", 15, MetaUI.Hint);
        }

        void BuildFanList()
        {
            HomeBackground();
            var c = PageScroll("番型图鉴", "四川血战 / 广东推倒胡 / 国标");
            var tabs = MetaUI.Rect("Tabs", c, new Vector2(820, 54), Vector2.zero);
            MetaUI.AddToVertical(c, tabs, 54);
            string[] tabNames = { "四川血战", "广东推倒胡", "国标" };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                MetaUI.Button("Tab" + i, tabs, new Vector2(260, 46), new Vector2(-270 + i * 270, 0), tabNames[i],
                    () => MetaUI.Toast(tabNames[idx] + " 番型表", MetaUI.Gold), 16, i == 0,
                    i == 0 ? MetaUI.Gold : new Color(0.10f, 0.24f, 0.18f, 0.94f));
            }
            string[] fNames = { "清一色", "一条龙", "七对", "十三幺", "大三元", "杠上开花", "海底捞月", "抢杠胡" };
            string[] fVals = { "4 番", "2 番", "4 番", "13 番", "8 番", "+1 番", "+1 番", "+2 番" };
            for (int i = 0; i < fNames.Length; i++)
            {
                var row = MetaUI.Rect("Fan" + i, c, new Vector2(820, 60), Vector2.zero);
                MetaUI.AddToVertical(c, row, 60);
                MetaUI.Panel("Bg", row, new Vector2(820, 52), Vector2.zero, MetaUI.PanelSoft);
                MetaUI.Label("N", row, new Vector2(600, 28), new Vector2(-100, 0), fNames[i], 19, MetaUI.Cream, TextAnchor.MiddleLeft);
                MetaUI.Label("V", row, new Vector2(160, 26), new Vector2(320, 0), fVals[i], 18, MetaUI.Gold, TextAnchor.MiddleRight);
            }
            MetaUI.Label("Tip", c, new Vector2(820, 58), Vector2.zero, "番型可配置：ScriptableObject · 支持后台热更。", 15, MetaUI.Hint);
        }

        void BuildFriendRoom()
        {
            HomeBackground();
            var c = PageScroll("好友房", "创建房间 · 邀请好友 · 单机演示");
            var d = MetaProfile.Data;
            var card = MetaUI.Rect("Room", c, new Vector2(820, 260), Vector2.zero);
            MetaUI.AddToVertical(c, card, 260);
            MetaUI.Panel("Bg", card, new Vector2(820, 250), Vector2.zero, new Color(0.035f, 0.105f, 0.080f, 0.95f));
            MetaUI.Label("Title", card, new Vector2(600, 40), new Vector2(0, 80), "房间号  824 167", 30, MetaUI.Gold).fontStyle = FontStyle.Bold;
            MetaUI.Label("Desc", card, new Vector2(700, 26), new Vector2(0, 36), "血战到底 · 4 人 · 定缺 · 房主：阿飞", 16, MetaUI.Hint);
            MetaUI.Label("Rule", card, new Vector2(700, 24), new Vector2(0, 4), "底分 3,000 · 8 局 · 超时 20s · 房卡 1 张", 14, MetaUI.Hint);
            MetaUI.Button("Copy", card, new Vector2(200, 46), new Vector2(-120, -70), "复制房间号", () =>
            {
                GUIUtility.systemCopyBuffer = "824167";
                MetaUI.Toast("房间号已复制：824167", MetaUI.Gold);
            }, 16, false);
            MetaUI.Button("Join", card, new Vector2(200, 46), new Vector2(120, -70), "加入房间", () =>
            {
                MetaUI.Toast("已加入好友房（单机演示）", MetaUI.Gold);
            }, 16, true);

            SectionTitle(c, "好友房设置");
            ToggleRow(c, "仅好友可加入", true, v => { });
            ToggleRow(c, "开启语音房", true, v => { });
            MetaUI.Button("Create", c, new Vector2(820, 60), Vector2.zero, "创建新房间（消耗 1 房卡）", () =>
            {
                if (d.roomCards <= 0) { MetaUI.Toast("房卡不足，去商城补充", MetaUI.Red); return; }
                d.roomCards--;
                MetaProfile.Save();
                MetaUI.Toast("已创建新房间：824 168", MetaUI.Gold);
                SetPage("friend");
            }, 20, true);
            MetaUI.Label("Tip", c, new Vector2(820, 60), Vector2.zero, "好友房需要联网服务；当前版本为单机 AI 对局，房间号仅用于交互演示。", 15, MetaUI.Hint);
        }

        // =================================================================
        // 辅助
        // =================================================================
        void SectionTitle(Transform content, string text)
        {
            SectionTitleIn(content, text, 40);
        }

        void SectionTitleIn(Transform content, string text, float height)
        {
            var row = MetaUI.Rect("Section", content, new Vector2(820, height), Vector2.zero);
            MetaUI.AddToVertical(content, row, height, 8);
            var t = MetaUI.Label("T", row, new Vector2(820, height), Vector2.zero, text, 18, MetaUI.Gold, TextAnchor.MiddleLeft);
            t.fontStyle = FontStyle.Bold;
        }

        void Save() { MetaProfile.Save(); }
    }

    public class UISpin : MonoBehaviour
    {
        public RectTransform target;
        void Update()
        {
            if (target) target.Rotate(0f, 0f, -70f * Time.unscaledDeltaTime);
        }
    }
}
#endif
