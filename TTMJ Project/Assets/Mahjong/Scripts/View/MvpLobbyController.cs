// MvpLobbyController.cs —— 1600×900 横屏 MVP 大厅
// 首页 / 玩法 / 好友房 / 任务 / 商城 / 设置 / 个人 / 规则，全部由代码构建，避免场景预制体依赖。
using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class MvpLobbyController : MonoBehaviour
    {
        [Header("资源")]
        public GameSkin skin;
        public Font uiFont;
        public TTMJAudio audio;

        [Header("参考分辨率")]
        public Vector2 reference = new Vector2(1600, 900);

        RectTransform _root;
        RectTransform _page;
        const string BrandName = "一起胡牌";
        const string BrandTagline = "一桌老友，慢慢打";
        CanvasGroup _pageGroup;
        string _pageId = "home";
        string _selectedMode = "blood";
        bool _transitioning;

        static readonly Color Gold = new Color(0.88f, 0.74f, 0.46f, 1f);
        static readonly Color GoldSoft = new Color(0.98f, 0.84f, 0.52f, 1f);
        static readonly Color Ink = new Color(0.015f, 0.045f, 0.034f, 1f);
        static readonly Color Panel = new Color(0.035f, 0.095f, 0.072f, 0.96f);
        static readonly Color PanelSoft = new Color(0.06f, 0.145f, 0.108f, 0.90f);
        static readonly Color Cream = new Color(0.94f, 0.91f, 0.80f, 1f);
        static readonly Color Hint = new Color(0.64f, 0.74f, 0.66f, 1f);
        static readonly Color Red = new Color(0.82f, 0.28f, 0.20f, 1f);
        static readonly Color Green = new Color(0.32f, 0.72f, 0.46f, 1f);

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
        // 框架
        // =================================================================
        void BuildChrome()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (!canvas)
            {
                var go = new GameObject("Canvas_Mvp", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvas = go.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                go.transform.SetParent(transform, false);
            }
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (!scaler) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = reference;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _root = MetaUI.Rect("MvpRoot", canvas.transform, reference, Vector2.zero);
            MetaUI.Full(_root);
            BuildBackdrop();

            _page = MetaUI.Rect("PageRoot", _root, reference, Vector2.zero);
            MetaUI.Full(_page);
            _pageGroup = _page.gameObject.AddComponent<CanvasGroup>();
        }

        void BuildBackdrop()
        {
            var bg = MetaUI.Image("Backdrop", _root, reference, Vector2.zero,
                skin && skin.background ? Color.white : Ink, skin ? skin.background : null);
            bg.type = UnityEngine.UI.Image.Type.Simple;
            bg.preserveAspect = false;

            var shade = MetaUI.Image("Shade", _root, reference, Vector2.zero,
                new Color(0.01f, 0.045f, 0.034f, 0.70f), null);
            shade.type = UnityEngine.UI.Image.Type.Simple;

            var left = MetaUI.Image("LeftVeil", _root, new Vector2(760, 900), new Vector2(-420, 0),
                new Color(0.015f, 0.06f, 0.045f, 0.78f), MetaUI.Rounded);
            left.type = UnityEngine.UI.Image.Type.Sliced;

            MetaUI.Line(_root, new Vector2(1, 660), new Vector2(-760, 0), new Color(0.88f, 0.74f, 0.46f, 0.18f));
            MetaUI.Line(_root, new Vector2(1500, 1), new Vector2(0, 315), new Color(0.88f, 0.74f, 0.46f, 0.22f));

            var mark = MetaUI.Label("Watermark", _root, new Vector2(300, 300), new Vector2(-640, -250),
                "萬", 190, new Color(0.88f, 0.74f, 0.46f, 0.075f));
            mark.fontStyle = FontStyle.Bold;
            var mark2 = MetaUI.Label("Watermark2", _root, new Vector2(220, 220), new Vector2(630, 250),
                "發", 130, new Color(0.88f, 0.74f, 0.46f, 0.055f));
            mark2.fontStyle = FontStyle.Bold;
        }

        void ShowHome()
        {
            if (_transitioning) return;
            _pageId = "home";
            MetaUI.Clear(_page);
            BuildHome();
            FadePage();
        }

        void SetPage(string id)
        {
            if (_transitioning) return;
            _pageId = id;
            MetaUI.Clear(_page);
            switch (id)
            {
                case "modes": BuildModes(); break;
                case "friend": BuildFriend(); break;
                case "tasks": BuildTasks(); break;
                case "shop": BuildShop(); break;
                case "settings": BuildSettings(); break;
                case "profile": BuildProfile(); break;
                case "rules": BuildRules(); break;
                default: BuildHome(); break;
            }
            FadePage();
            Play("click");
        }

        void FadePage()
        {
            _pageGroup.DOKill();
            _pageGroup.alpha = 0f;
            _pageGroup.DOFade(1f, 0.18f).SetEase(Ease.OutQuad);
        }

        void Play(string key)
        {
            if (audio) audio.Play(key);
        }

        void Update()
        {
            // 键盘备用入口，方便桌面端验收
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                if (_pageId == "home") StartSelected();
                else ShowHome();
            }
        }

        // =================================================================
        // 首页
        // =================================================================
        void BuildHome()
        {
            BuildTopBar();
            BuildBrand();
            BuildHero();
            BuildSideCards();
            BuildBottomNav();
            BuildFooter();
        }

        void BuildTopBar()
        {
            var d = MetaProfile.Data;

            var avatar = MetaUI.CircleImage("Avatar", _page, new Vector2(86, 86), new Vector2(-710, 360),
                new Color(0.12f, 0.26f, 0.20f, 1f));
            if (skin && skin.avatarFrame)
            {
                var frame = MetaUI.Image("AvatarFrame", avatar.transform, new Vector2(96, 96), Vector2.zero,
                    Color.white, skin.avatarFrame);
                frame.type = UnityEngine.UI.Image.Type.Simple;
                frame.preserveAspect = true;
                frame.raycastTarget = false;
            }
            MetaUI.Label("AvatarInitial", avatar.transform, new Vector2(80, 80), Vector2.zero,
                "巷", 30, Gold, TextAnchor.MiddleCenter).fontStyle = FontStyle.Bold;

            MetaUI.Label("PlayerName", _page, new Vector2(300, 28), new Vector2(-610, 378),
                d.playerName, 24, Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("PlayerSub", _page, new Vector2(340, 22), new Vector2(-610, 346),
                "Lv." + d.level + " · " + d.rankName, 16, Hint, TextAnchor.MiddleLeft);

            BuildCurrency(275, "铜钱", d.coins, "钱");
            BuildCurrency(545, "钻石", d.diamonds, "钻");

            var settings = MetaUI.Button("Settings", _page, new Vector2(60, 60), new Vector2(720, 360),
                "设", () => SetPage("settings"), 22, false, new Color(0.06f, 0.15f, 0.11f, 0.96f));
            MetaUI.Label("SettingsTip", _page, new Vector2(120, 18), new Vector2(720, 320),
                "设置", 12, Hint);
        }

        void BuildCurrency(float x, string name, int amount, string icon)
        {
            var pill = MetaUI.Panel(name + "Pill", _page, new Vector2(240, 44), new Vector2(x, 360),
                new Color(0.02f, 0.07f, 0.052f, 0.92f));
            MetaUI.CircleImage("Icon", pill.transform, new Vector2(28, 28), new Vector2(-98, 0),
                new Color(0.18f, 0.32f, 0.24f, 1f));
            MetaUI.Label("IconText", pill.transform, new Vector2(28, 28), new Vector2(-98, 0), icon, 14, Gold);
            MetaUI.Label("Amount", pill.transform, new Vector2(160, 30), new Vector2(5, 0),
                name + " " + MetaUI.Num(amount), 17, Cream, TextAnchor.MiddleLeft);
            MetaUI.Button("Plus", pill.transform, new Vector2(34, 30), new Vector2(105, 0), "＋",
                () => SetPage("shop"), 18, true);
        }

        void BuildBrand()
        {
            var title = MetaUI.Label("Brand", _page, new Vector2(500, 70), new Vector2(-550, 245),
                BrandName, 54, Gold, TextAnchor.MiddleLeft);
            title.fontStyle = FontStyle.Bold;
            MetaUI.Label("Tagline", _page, new Vector2(500, 28), new Vector2(-550, 198),
                BrandTagline, 20, Hint, TextAnchor.MiddleLeft);
            MetaUI.Line(_page, new Vector2(500, 1), new Vector2(-550, 172), new Color(0.88f, 0.74f, 0.46f, 0.28f));
        }

        void BuildHero()
        {
            var card = MetaUI.Panel("HeroCard", _page, new Vector2(780, 420), new Vector2(-300, -6),
                new Color(0.025f, 0.085f, 0.062f, 0.96f));
            if (skin && skin.tableCloth)
            {
                var art = MetaUI.Image("HeroArt", card.transform, new Vector2(760, 400), Vector2.zero,
                    new Color(1f, 1f, 1f, 0.28f), skin.tableCloth);
                art.type = UnityEngine.UI.Image.Type.Simple;
                art.preserveAspect = false;
            }
            var heroShade = MetaUI.Image("HeroShade", card.transform, new Vector2(760, 400), Vector2.zero,
                new Color(0.015f, 0.06f, 0.045f, 0.36f), null);
            heroShade.type = UnityEngine.UI.Image.Type.Simple;
            MetaUI.Border(card.transform, new Vector2(780, 420), Vector2.zero, 1.5f, new Color(0.88f, 0.74f, 0.46f, 0.32f));

            MetaUI.Label("HeroKicker", card.transform, new Vector2(560, 24), new Vector2(-70, 158),
                "今日推荐 · 经典血战", 15, Gold, TextAnchor.MiddleLeft);
            var heroTitle = MetaUI.Label("HeroTitle", card.transform, new Vector2(520, 76), new Vector2(-90, 108),
                "血战到底", 54, Cream, TextAnchor.MiddleLeft);
            heroTitle.fontStyle = FontStyle.Bold;
            MetaUI.Label("HeroDesc", card.transform, new Vector2(560, 28), new Vector2(-70, 62),
                "四人 · 定缺 · 三家胡牌或摸完牌结束", 18, Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("HeroBadge", card.transform, new Vector2(220, 28), new Vector2(210, 160),
                "单机 AI 补位", 14, Gold, TextAnchor.MiddleRight);
            MetaUI.Label("HeroMark", card.transform, new Vector2(130, 130), new Vector2(290, 65),
                "萬", 94, new Color(0.88f, 0.74f, 0.46f, 0.30f), TextAnchor.MiddleCenter).fontStyle = FontStyle.Bold;

            MetaUI.Line(card.transform, new Vector2(660, 1), new Vector2(0, 20), new Color(0.88f, 0.74f, 0.46f, 0.24f));
            MetaUI.Button("QuickStart", card.transform, new Vector2(250, 62), new Vector2(-228, -132),
                "开局", StartSelected, 26, true);
            MetaUI.Button("HeroRules", card.transform, new Vector2(160, 62), new Vector2(-32, -132),
                "玩法", () => SetPage("rules"), 19, false, new Color(0.08f, 0.20f, 0.15f, 0.95f));
            MetaUI.Button("HeroFriend", card.transform, new Vector2(170, 62), new Vector2(165, -132),
                "好友房", () => SetPage("friend"), 19, false, new Color(0.08f, 0.20f, 0.15f, 0.95f));
            MetaUI.Label("HeroFoot", card.transform, new Vector2(660, 20), new Vector2(0, -185),
                "本局为单机练习 · 不涉及现金奖励", 13, Hint);
        }

        void BuildSideCards()
        {
            var modes = TTMJModeCatalog.All;
            float[] ys = { 128f, -2f, -132f };
            for (int i = 1; i < modes.Length && i - 1 < ys.Length; i++)
                ModeTile(_page, modes[i], new Vector2(460, 120), new Vector2(440, ys[i - 1]));

            var friend = MetaUI.Panel("FriendCard", _page, new Vector2(460, 100), new Vector2(440, -282),
                new Color(0.04f, 0.12f, 0.09f, 0.92f));
            MetaUI.Label("FriendTitle", friend.transform, new Vector2(300, 28), new Vector2(-60, 22),
                "好友房", 24, Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("FriendDesc", friend.transform, new Vector2(300, 22), new Vector2(-60, -8),
                "本地房号 · AI 补位", 14, Hint, TextAnchor.MiddleLeft);
            MetaUI.Button("FriendGo", friend.transform, new Vector2(110, 44), new Vector2(145, 0),
                "进入", () => SetPage("friend"), 17, false, new Color(0.10f, 0.24f, 0.18f, 1f));
        }

        void ModeTile(Transform parent, ModeInfo m, Vector2 size, Vector2 pos)
        {
            bool selected = m.id == _selectedMode;
            var b = MetaUI.Button("Mode_" + m.id, parent, size, pos, "", () => StartGame(m.id), 18, false,
                selected ? new Color(0.10f, 0.22f, 0.16f, 0.98f) : new Color(0.045f, 0.12f, 0.09f, 0.92f));
            if (selected)
                MetaUI.Border(b.transform, size, Vector2.zero, 1.2f, new Color(0.88f, 0.74f, 0.46f, 0.42f));

            var mark = MetaUI.CircleImage("Mark", b.transform, new Vector2(44, 44),
                new Vector2(-size.x * 0.5f + 34, 22), new Color(0.16f, 0.30f, 0.22f, 1f));
            MetaUI.Label("MarkText", mark.transform, new Vector2(44, 44), Vector2.zero, m.mark, 20, Gold);
            MetaUI.Label("Title", b.transform, new Vector2(240, 30),
                new Vector2(-54, 24), m.title, 24,
                selected ? GoldSoft : Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("Desc", b.transform, new Vector2(280, 24),
                new Vector2(-44, -8), m.subtitle, 14, Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("Tag", b.transform, new Vector2(80, 22),
                new Vector2(size.x * 0.5f - 52, 24), m.tag, 13, Gold, TextAnchor.MiddleRight);
        }

        void BuildBottomNav()
        {
            MetaUI.Line(_page, new Vector2(1460, 1), new Vector2(0, -350), new Color(0.88f, 0.74f, 0.46f, 0.18f));
            string[] labels = { "玩法", "好友房", "任务", "商城" };
            string[] icons = { "局", "友", "任", "商" };
            Action[] acts = { () => SetPage("modes"), () => SetPage("friend"), () => SetPage("tasks"), () => SetPage("shop") };
            for (int i = 0; i < labels.Length; i++)
            {
                var b = MetaUI.Button("Nav_" + i, _page, new Vector2(220, 64), new Vector2(-600 + i * 400, -395),
                    "", acts[i], 16, false, new Color(0.025f, 0.08f, 0.06f, 0.86f));
                MetaUI.CircleImage("NIcon", b.transform, new Vector2(32, 32), new Vector2(-72, 0),
                    new Color(0.11f, 0.25f, 0.18f, 1f));
                MetaUI.Label("NIconText", b.transform, new Vector2(32, 32), new Vector2(-72, 0), icons[i], 15, Gold);
                MetaUI.Label("NLabel", b.transform, new Vector2(140, 26), new Vector2(24, 0), labels[i], 18,
                    Cream, TextAnchor.MiddleLeft);
            }
        }

        void BuildFooter()
        {
            MetaUI.Label("Footer", _page, new Vector2(1100, 24), new Vector2(0, -432),
                "单机 AI 对局 · 无现金奖励 · 适度游戏，享受生活", 13, new Color(0.58f, 0.68f, 0.61f, 0.82f));
        }

        // =================================================================
        // 子页面
        // =================================================================
        void PageHeader(string title, string subtitle = "")
        {
            MetaUI.Button("Back", _page, new Vector2(58, 50), new Vector2(-730, 378),
                "‹", ShowHome, 32, false, new Color(0.06f, 0.15f, 0.11f, 0.95f));
            var t = MetaUI.Label("PageTitle", _page, new Vector2(400, 52), new Vector2(-490, 378),
                title, 38, Gold, TextAnchor.MiddleLeft);
            t.fontStyle = FontStyle.Bold;
            if (!string.IsNullOrEmpty(subtitle))
                MetaUI.Label("PageSub", _page, new Vector2(1200, 24), new Vector2(-90, 342),
                    subtitle, 16, Hint, TextAnchor.MiddleLeft);
            MetaUI.Line(_page, new Vector2(1460, 1), new Vector2(0, 315), new Color(0.88f, 0.74f, 0.46f, 0.22f));
        }

        void BuildModes()
        {
            PageHeader("玩法", "四种节奏，同一套血战规则；先选一桌，再开局");
            var modes = TTMJModeCatalog.All;
            for (int i = 0; i < modes.Length; i++)
            {
                float x = i % 2 == 0 ? -380 : 380;
                float y = i < 2 ? 100 : -100;
                ModeBigCard(modes[i], new Vector2(700, 170), new Vector2(x, y));
            }
            MetaUI.Label("ModeTip", _page, new Vector2(1200, 24), new Vector2(0, -250),
                "玩法均为单机 AI 对局，底分与出牌时限不同；不涉及现金或实物奖励。", 15, Hint);
            MetaUI.Button("ModeStart", _page, new Vector2(300, 60), new Vector2(0, -335),
                "从当前玩法开局", StartSelected, 22, true);
        }

        void ModeBigCard(ModeInfo m, Vector2 size, Vector2 pos)
        {
            bool selected = m.id == _selectedMode;
            var b = MetaUI.Button("Big_" + m.id, _page, size, pos, "", () => SelectMode(m.id), 18, false,
                selected ? new Color(0.10f, 0.22f, 0.16f, 0.98f) : new Color(0.04f, 0.115f, 0.085f, 0.94f));
            if (selected) MetaUI.Border(b.transform, size, Vector2.zero, 1.4f, new Color(0.88f, 0.74f, 0.46f, 0.44f));

            var mark = MetaUI.CircleImage("Mark", b.transform, new Vector2(54, 54), new Vector2(-300, 52),
                new Color(0.16f, 0.30f, 0.22f, 1f));
            MetaUI.Label("MarkText", mark.transform, new Vector2(54, 54), Vector2.zero, m.mark, 24, Gold);
            MetaUI.Label("Title", b.transform, new Vector2(400, 34), new Vector2(-50, 52), m.title, 28,
                selected ? GoldSoft : Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("Tag", b.transform, new Vector2(100, 24), new Vector2(280, 52), m.tag, 15, Gold, TextAnchor.MiddleRight);
            MetaUI.Label("Desc", b.transform, new Vector2(520, 24), new Vector2(-50, 10), m.subtitle, 16, Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("Action", b.transform, new Vector2(180, 24), new Vector2(240, 10),
                selected ? "已选 · 点此开局" : "点此选择", 14, selected ? Gold : Hint, TextAnchor.MiddleRight);
        }

        void SelectMode(string id)
        {
            _selectedMode = id;
            TTMJModeCatalog.SelectedId = id;
            SetPage("modes");
        }

        void BuildFriend()
        {
            PageHeader("好友房", "本地房号，三位 AI 补位；先把一桌凑起来");
            var panel = MetaUI.Panel("FriendPanel", _page, new Vector2(1100, 430), new Vector2(0, 35),
                new Color(0.035f, 0.095f, 0.072f, 0.96f));
            MetaUI.Border(panel.transform, new Vector2(1100, 430), Vector2.zero, 1.4f, new Color(0.88f, 0.74f, 0.46f, 0.30f));

            MetaUI.Label("RoomKicker", panel.transform, new Vector2(900, 24), new Vector2(0, 160),
                "房号", 16, Hint);
            var room = MetaUI.Label("RoomCode", panel.transform, new Vector2(900, 70), new Vector2(0, 105),
                "8821 4470", 52, GoldSoft, TextAnchor.MiddleCenter);
            room.fontStyle = FontStyle.Bold;
            MetaUI.Label("RoomDesc", panel.transform, new Vector2(900, 28), new Vector2(0, 55),
                "本地好友房 · 三位 AI 补位 · 不联网", 17, Hint);
            MetaUI.Line(panel.transform, new Vector2(900, 1), new Vector2(0, 15), new Color(0.88f, 0.74f, 0.46f, 0.22f));
            MetaUI.Button("CopyRoom", panel.transform, new Vector2(220, 56), new Vector2(-130, -70),
                "复制房号", () =>
                {
                    GUIUtility.systemCopyBuffer = "88214470";
                    ShowToast("房号已复制：8821 4470", Gold);
                }, 19, false, new Color(0.08f, 0.20f, 0.15f, 0.95f));
            MetaUI.Button("StartRoom", panel.transform, new Vector2(240, 56), new Vector2(130, -70),
                "开始牌局", () => StartGame(_selectedMode), 20, true);
            MetaUI.Label("RoomTip", panel.transform, new Vector2(900, 24), new Vector2(0, -145),
                "好友房当前为单机演示；正式联机需要服务端与房卡系统。", 14, Hint);
        }

        void BuildTasks()
        {
            PageHeader("任务", "每日三件事，做完就收手");
            TaskRow(0, "完成 1 局血战", "任意玩法打完一局", Mathf.Clamp(TTMJStats.Games, 0, 1), 1, "500 铜钱", 500, 0);
            TaskRow(1, "赢下 1 局对战", "结算时分数为正", Mathf.Clamp(MetaProfile.Data.recentWin, 0, 1), 1, "10 钻石", 0, 10);
            TaskRow(2, "自摸 1 次", "自己摸到胡牌张", Mathf.Clamp(MetaProfile.Data.selfDraws, 0, 1), 1, "200 铜钱", 200, 0);
            MetaUI.Label("TaskTip", _page, new Vector2(1200, 24), new Vector2(0, -320),
                "任务奖励仅用于单机养成演示，不涉及提现、话费或实物兑换。", 14, Hint);
        }

        void TaskRow(int index, string title, string desc, int progress, int max, string reward, int coins, int diamonds)
        {
            bool claimed = MetaProfile.IsTaskClaimed(index);
            float y = 150 - index * 120;
            var row = MetaUI.Panel("Task" + index, _page, new Vector2(1120, 98), new Vector2(0, y),
                new Color(0.04f, 0.115f, 0.085f, 0.94f));
            MetaUI.Label("Title", row.transform, new Vector2(420, 28), new Vector2(-300, 22),
                title, 22, Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("Desc", row.transform, new Vector2(520, 22), new Vector2(-250, -10),
                desc, 14, Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("Progress", row.transform, new Vector2(140, 24), new Vector2(90, 22),
                progress + " / " + max, 16, progress >= max ? Green : Hint, TextAnchor.MiddleRight);
            MetaUI.Label("Reward", row.transform, new Vector2(160, 24), new Vector2(235, 22),
                reward, 16, Gold, TextAnchor.MiddleRight);
            if (claimed)
                MetaUI.Button("Claim", row.transform, new Vector2(130, 44), new Vector2(450, 0),
                    "已领取", null, 16, false, new Color(0.05f, 0.10f, 0.08f, 0.8f));
            else if (progress >= max)
                MetaUI.Button("Claim", row.transform, new Vector2(130, 44), new Vector2(450, 0),
                    "领取", () => ClaimTask(index, coins, diamonds), 17, true);
            else
                MetaUI.Button("Claim", row.transform, new Vector2(130, 44), new Vector2(450, 0),
                    "未完成", null, 16, false, new Color(0.05f, 0.10f, 0.08f, 0.8f));
        }

        void ClaimTask(int index, int coins, int diamonds)
        {
            if (!MetaProfile.ClaimTask(index, coins, diamonds)) return;
            ShowToast("已领取任务奖励", Gold);
            SetPage("tasks");
        }

        void BuildShop()
        {
            PageHeader("商城", "只卖外观和便利，不卖输赢");
            MetaUI.Label("Wallet", _page, new Vector2(1200, 28), new Vector2(0, 270),
                "铜钱 " + MetaUI.Num(MetaProfile.Data.coins) + "    钻石 " + MetaProfile.Data.diamonds, 18, Gold, TextAnchor.MiddleLeft);
            ShopCard(0, "3,000 铜钱", "日常对局用", "6 钻石", 6, 3000, 0);
            ShopCard(1, "30,000 铜钱", "大桌备用", "30 钻石", 30, 30000, 0);
            ShopCard(2, "房卡 ×1", "好友房演示", "12 钻石", 12, 0, 1);
            MetaUI.Button("FreeCoins", _page, new Vector2(340, 50), new Vector2(0, -300),
                "看广告领 500 铜钱（演示）", () =>
                {
                    MetaProfile.AddCoins(500);
                    ShowToast("已领取 500 铜钱（演示）", Gold);
                    SetPage("shop");
                }, 16, false, new Color(0.08f, 0.20f, 0.15f, 0.95f));
            MetaUI.Label("ShopTip", _page, new Vector2(1200, 24), new Vector2(0, -360),
                "演示版不接支付；仅展示单机养成与外观消费路径。", 14, Hint);
        }

        void ShopCard(int index, string title, string desc, string cost, int diamonds, int coins, int roomCards)
        {
            float x = -380 + index * 380;
            var card = MetaUI.Panel("Shop" + index, _page, new Vector2(340, 260), new Vector2(x, 40),
                new Color(0.04f, 0.115f, 0.085f, 0.94f));
            MetaUI.Border(card.transform, new Vector2(340, 260), Vector2.zero, 1.2f, new Color(0.88f, 0.74f, 0.46f, 0.24f));
            MetaUI.CircleImage("Icon", card.transform, new Vector2(72, 72), new Vector2(0, 72),
                new Color(0.16f, 0.30f, 0.22f, 1f));
            MetaUI.Label("IconText", card.transform, new Vector2(72, 72), new Vector2(0, 72), "礼", 28, Gold);
            MetaUI.Label("Title", card.transform, new Vector2(300, 28), new Vector2(0, 12), title, 22, Cream);
            MetaUI.Label("Desc", card.transform, new Vector2(300, 22), new Vector2(0, -14), desc, 14, Hint);
            MetaUI.Label("Cost", card.transform, new Vector2(300, 24), new Vector2(0, -48), cost, 16, Gold);
            MetaUI.Button("Buy", card.transform, new Vector2(220, 44), new Vector2(0, -95), "兑换", () =>
            {
                if (!MetaProfile.SpendDiamonds(diamonds))
                {
                    ShowToast("钻石不足", Red);
                    return;
                }
                if (coins > 0) MetaProfile.AddCoins(coins);
                if (roomCards > 0) MetaProfile.AddRoomCards(roomCards);
                ShowToast("兑换成功", Gold);
                SetPage("shop");
            }, 17, true);
        }

        void BuildSettings()
        {
            PageHeader("设置", "安静一点，也可以热闹一点");
            ToggleRow(0, "音效 / 音乐", "操作音与背景音", MetaProfile.Data.soundOn, () =>
            {
                MetaProfile.Data.soundOn = !MetaProfile.Data.soundOn;
                MetaProfile.Save();
                if (audio) audio.muted = !MetaProfile.Data.soundOn;
                SetPage("settings");
            });
            ToggleRow(1, "自动托管", "超时后自动出牌", MetaProfile.Data.autoTrustee, () =>
            {
                MetaProfile.Data.autoTrustee = !MetaProfile.Data.autoTrustee;
                MetaProfile.Save();
                SetPage("settings");
            });
            ToggleRow(2, "震动反馈", "手机端轻微震动", MetaProfile.Data.vibrateOn, () =>
            {
                MetaProfile.Data.vibrateOn = !MetaProfile.Data.vibrateOn;
                MetaProfile.Save();
                SetPage("settings");
            });
            ToggleRow(3, "高帧率", "优先流畅度", MetaProfile.Data.highFps, () =>
            {
                MetaProfile.Data.highFps = !MetaProfile.Data.highFps;
                MetaProfile.Save();
                SetPage("settings");
            });
            MetaUI.Button("ProfileGo", _page, new Vector2(260, 52), new Vector2(-145, -330),
                "个人资料", () => SetPage("profile"), 18, false, new Color(0.08f, 0.20f, 0.15f, 0.95f));
            MetaUI.Button("RulesGo", _page, new Vector2(260, 52), new Vector2(145, -330),
                "玩法规则", () => SetPage("rules"), 18, false, new Color(0.08f, 0.20f, 0.15f, 0.95f));
        }

        void ToggleRow(int index, string title, string desc, bool on, Action toggle)
        {
            float y = 170 - index * 92;
            var row = MetaUI.Panel("Toggle" + index, _page, new Vector2(1120, 74), new Vector2(0, y),
                new Color(0.04f, 0.115f, 0.085f, 0.94f));
            MetaUI.Label("Title", row.transform, new Vector2(420, 26), new Vector2(-300, 14),
                title, 20, Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("Desc", row.transform, new Vector2(520, 20), new Vector2(-250, -14),
                desc, 13, Hint, TextAnchor.MiddleLeft);
            MetaUI.Button("Toggle", row.transform, new Vector2(120, 40), new Vector2(450, 0),
                on ? "开" : "关", toggle, 16, on, on ? (Color?)null : new Color(0.06f, 0.12f, 0.09f, 0.95f));
        }

        void BuildProfile()
        {
            PageHeader("个人", "本机档案 · 不联网");
            var d = MetaProfile.Data;
            var panel = MetaUI.Panel("ProfilePanel", _page, new Vector2(1120, 300), new Vector2(0, 140),
                new Color(0.04f, 0.115f, 0.085f, 0.94f));
            var avatar = MetaUI.CircleImage("BigAvatar", panel.transform, new Vector2(120, 120), new Vector2(-430, 40),
                new Color(0.16f, 0.30f, 0.22f, 1f));
            MetaUI.Label("Initial", avatar.transform, new Vector2(120, 120), Vector2.zero, "巷", 42, Gold);
            MetaUI.Label("Name", panel.transform, new Vector2(400, 32), new Vector2(-300, 82), d.playerName, 30,
                Cream, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            MetaUI.Label("Sub", panel.transform, new Vector2(420, 24), new Vector2(-290, 46),
                "Lv." + d.level + " · " + d.rankName + " · ID " + d.playerId, 16, Hint, TextAnchor.MiddleLeft);
            MetaUI.Label("Stats", panel.transform, new Vector2(500, 70), new Vector2(-250, -35),
                "对局 " + TTMJStats.Games + "     胜场 " + d.wins + "     自摸 " + d.selfDraws + "\n最高番 " + d.bestFan + "     平均番 " + d.avgFan, 18, Cream, TextAnchor.MiddleLeft);

            MetaUI.Label("RecentTitle", _page, new Vector2(1100, 26), new Vector2(0, -40),
                "最近三局", 18, Gold, TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            for (int i = 0; i < 3; i++)
            {
                float y = -85 - i * 58;
                var row = MetaUI.Panel("Recent" + i, _page, new Vector2(1100, 48), new Vector2(0, y),
                    new Color(0.04f, 0.10f, 0.075f, 0.86f));
                MetaUI.Label("Mode", row.transform, new Vector2(400, 24), new Vector2(-320, 0),
                    d.recentModes[i], 16, Cream, TextAnchor.MiddleLeft);
                MetaUI.Label("Detail", row.transform, new Vector2(300, 24), new Vector2(120, 0),
                    d.recentDetails[i], 14, Hint, TextAnchor.MiddleLeft);
                MetaUI.Label("Value", row.transform, new Vector2(160, 24), new Vector2(440, 0),
                    (d.recentValues[i] >= 0 ? "+" : "") + MetaUI.Num(d.recentValues[i]), 16,
                    d.recentValues[i] >= 0 ? Green : Red, TextAnchor.MiddleRight);
            }
        }

        void BuildRules()
        {
            PageHeader("玩法", "血战到底 · 单机练习版");
            var panel = MetaUI.Panel("RulesPanel", _page, new Vector2(1200, 420), new Vector2(0, 45),
                new Color(0.035f, 0.095f, 0.072f, 0.96f));
            MetaUI.Label("RulesText", panel.transform, new Vector2(1080, 370), new Vector2(0, 0),
                "定缺\n起手先定一门缺；缺门牌要先打光，才能胡牌。\n\n" +
                "胡牌\n4 组面子 + 1 对将；支持七对。点炮、自摸都算胡。\n\n" +
                "血战\n一家胡牌后继续打；三家胡牌或牌墙摸完，本局结束。\n\n" +
                "计分\n底分 × 番型倍数；本演示为单机练习，不涉及现金、话费或实物兑换。",
                19, Cream, TextAnchor.UpperLeft);
            MetaUI.Label("RulesFoot", _page, new Vector2(1200, 24), new Vector2(0, -220),
                "当前玩法：" + TTMJModeCatalog.Get(_selectedMode).title + " · 单机 1v3", 15, Gold);
            MetaUI.Button("RulesStart", _page, new Vector2(280, 56), new Vector2(0, -315),
                "按当前玩法开局", StartSelected, 20, true);
        }

        // =================================================================
        // 开局 / 过渡
        // =================================================================
        void StartSelected()
        {
            StartGame(_selectedMode);
        }

        void StartGame(string id)
        {
            if (_transitioning) return;
            var mode = TTMJModeCatalog.Get(id);
            _selectedMode = mode.id;
            TTMJModeCatalog.SelectedId = mode.id;
            GameSession.AutoStart = true;
            GameSession.UseSceneFlow = true;
            Play("whoosh");
            _transitioning = true;
            var fade = MetaUI.Image("SceneFade", _root, reference, Vector2.zero, new Color(0f, 0f, 0f, 0f), null);
            fade.type = UnityEngine.UI.Image.Type.Simple;
            fade.raycastTarget = true;
            var group = fade.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = true;
            group.DOFade(1f, 0.20f).SetEase(Ease.OutQuad).OnComplete(() => SceneManager.LoadScene("Main"));
        }

        void ShowToast(string text, Color? color = null)
        {
            var old = _root.Find("MvpToast");
            if (old) Destroy(old.gameObject);
            var root = MetaUI.Rect("MvpToast", _root, reference, Vector2.zero);
            MetaUI.Full(root);
            var panel = MetaUI.Panel("ToastBg", root, new Vector2(620, 58), new Vector2(0, -380),
                new Color(0.02f, 0.06f, 0.05f, 0.96f));
            MetaUI.Border(panel.transform, new Vector2(620, 58), Vector2.zero, 1f, new Color(0.88f, 0.74f, 0.46f, 0.28f));
            MetaUI.Label("ToastText", root, new Vector2(580, 40), new Vector2(0, -380),
                text, 20, color ?? Cream);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            root.gameObject.AddComponent<DestroyAfter>().delay = 2.1f;
            var fade = root.gameObject.AddComponent<MetaToastFade>();
            fade.group = group;
        }
    }
}
