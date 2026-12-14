// MahjongGame.cs —— 单机可玩入口：程序化搭 UI + 驱动对局 + 3 个 AI
// 场景里只需一个挂本脚本的 GameObject；资源从 Resources 读取（TileSpriteLibrary / GameSkin / RuleSet_blood）

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TTMJ.Core;
using TTMJ.Config;
using TTMJ.AI;

namespace TTMJ.View
{
    public class MahjongGame : MonoBehaviour
    {
        // ---------- 资源 ----------
        TileSpriteLibrary _lib;
        GameSkin _skin;
        RuleSetAsset _ruleAsset;
        RuleConfig _rule;

        // ---------- 对局 ----------
        MahjongMatch _match;
        int _seed;
        bool _roundActive;
        bool _resultShown;
        bool _autoPlayer;
        Text _autoText;

        // ---------- UI ----------
        RectTransform _root;
        RectTransform _tableRoot;
        HandView _hand;
        TileView _tileTemplate;

        List<Image>[] _rivers = new List<Image>[4];
        List<Image>[] _melds = new List<Image>[4];
        List<RectTransform>[] _oppHands = new List<RectTransform>[4];

        Text _turnText;
        Text _wallText;
        Text _scoreText;
        Text _toastText;
        CanvasGroup _toastGroup;
        Text _seatDingque;

        Button _discardBtn;
        RectTransform _claimBar;
        Button _btnPeng;
        Button _btnGang;
        Button _btnHu;
        Button _btnPass;

        GameObject _resultRoot;
        Text _resultTitle;
        Text _resultBody;
        Button _againBtn;

        Coroutine _aiCo;
        Coroutine _claimCo;
        Coroutine _toastCo;
        Coroutine _selfHuCo;
        Coroutine _dingqueCo;

        int _lastWinner = -1;
        bool _lastSelfDraw;
        List<FanItem> _lastFans;

        static readonly string[] SeatNames = { "我", "下家", "对家", "上家" };
        static readonly Color Gold = new Color(0.85f, 0.72f, 0.42f, 1f);
        static readonly Color Ink = new Color(0.04f, 0.12f, 0.09f, 1f);
        static readonly Color Jade = new Color(0.08f, 0.30f, 0.23f, 1f);
        static readonly Color Dim = new Color(0.72f, 0.78f, 0.72f, 1f);

        // =====================================================================
        // 生命周期
        // =====================================================================
        void Start()
        {
            if (!LoadAssets()) return;
            BuildUI();
            StartRound();
        }

        bool LoadAssets()
        {
            _lib = Resources.Load<TileSpriteLibrary>("TileSpriteLibrary");
            _skin = Resources.Load<GameSkin>("GameSkin");
            _ruleAsset = Resources.Load<RuleSetAsset>("RuleSet_blood");

            if (_lib == null || _lib.faces == null || _lib.faces.Length < 34 || _lib.faces[0] == null)
            {
                Debug.LogError("[TTMJ] 缺少 TileSpriteLibrary 资产（请先执行菜单 TTMJ/Setup/Run All）");
                return false;
            }
            if (_ruleAsset == null)
            {
                Debug.LogWarning("[TTMJ] 缺少 RuleSet_blood，使用内置血战配置");
            }
            _rule = _ruleAsset != null ? _ruleAsset.ToConfig() : RuleConfig.Blood();
            _rule.DiscardSeconds = Mathf.Max(12f, _rule.DiscardSeconds);
            _rule.ClaimSeconds = Mathf.Max(12f, _rule.ClaimSeconds);
            _rule.AutoHostAfterTimeout = true;

            for (int i = 0; i < 4; i++)
            {
                _rivers[i] = new List<Image>(32);
                _melds[i] = new List<Image>(16);
                _oppHands[i] = new List<RectTransform>(16);
            }
            return true;
        }

        // 防御：脚本热重载/域重载后，非序列化容器可能被清空，这里补齐，避免 ClearTable 空引用
        void EnsureBuffers()
        {
            if (_rivers == null) _rivers = new List<Image>[4];
            if (_melds == null) _melds = new List<Image>[4];
            if (_oppHands == null) _oppHands = new List<RectTransform>[4];
            for (int i = 0; i < 4; i++)
            {
                if (_rivers[i] == null) _rivers[i] = new List<Image>(32);
                if (_melds[i] == null) _melds[i] = new List<Image>(16);
                if (_oppHands[i] == null) _oppHands[i] = new List<RectTransform>(16);
            }
        }

        // =====================================================================
        // 界面搭建
        // =====================================================================
        void BuildUI()
        {
            var rt = GetComponent<RectTransform>();
            if (rt == null) rt = gameObject.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            _root = rt;

            var scaler = GetComponentInParent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1600, 900);
                scaler.matchWidthOrHeight = 1f;   // 以高度为准，超宽屏不再上下裁切
            }

            // 背景
            NewImage("BG", _root, Vector2.zero, Vector2.zero, null, new Color(0.035f, 0.09f, 0.07f, 1f))
                .rectTransform.anchorMin = Vector2.zero;
            var bg = _root.Find("BG").GetComponent<Image>();
            bg.rectTransform.anchorMax = Vector2.one;
            bg.rectTransform.offsetMin = Vector2.zero;
            bg.rectTransform.offsetMax = Vector2.zero;

            // 桌台
            _tableRoot = NewRect("Table", _root, new Vector2(1440, 780), Vector2.zero);
            var felt = NewImage("Felt", _tableRoot, new Vector2(1440, 780), Vector2.zero, null, new Color(0.055f, 0.20f, 0.15f, 1f));
            if (_skin != null && _skin.tableCloth != null)
            {
                var cloth = NewImage("Cloth", _tableRoot, new Vector2(1440, 780), Vector2.zero, _skin.tableCloth, new Color(1f, 1f, 1f, 0.22f));
                cloth.raycastTarget = false;
            }
            GoldFrame(_tableRoot, 1440, 780, 3f);
            NewImage("FeltInner", _tableRoot, new Vector2(1330, 670), Vector2.zero, null, new Color(0.02f, 0.08f, 0.06f, 0.35f)).raycastTarget = false;

            // 中央牌徽
            if (_skin != null && _skin.centerEmblem != null)
            {
                var emblem = NewImage("Emblem", _tableRoot, new Vector2(110, 150), new Vector2(0, 0), _skin.centerEmblem, new Color(1, 1, 1, 0.92f));
                emblem.raycastTarget = false;
            }

            // 标题 / 余牌
            var title = NewText("Title", _root, new Vector2(620, 56), new Vector2(-470, 408), "一起胡牌", 38, Gold, TextAnchor.MiddleLeft);
            title.fontStyle = FontStyle.Bold;
            NewText("SubTitle", _root, new Vector2(620, 34), new Vector2(-470, 372), "血战到底 · 单机 1v3", 20, Dim, TextAnchor.MiddleLeft);

            var autoBtn = NewButton("Auto", _root, new Vector2(120, 38), new Vector2(700, 360), "托管：关", 17, Gold, new Color(0.10f, 0.20f, 0.15f, 1f), out _autoText);
            autoBtn.onClick.AddListener(ToggleAuto);

            _wallText = NewText("Wall", _root, new Vector2(300, 40), new Vector2(640, 408), "余牌 --", 24, Gold, TextAnchor.MiddleRight);
            NewImage("TurnBG", _root, new Vector2(560, 46), new Vector2(0, 372), null, new Color(0.01f, 0.05f, 0.03f, 0.42f));
            _turnText = NewText("Turn", _root, new Vector2(600, 44), new Vector2(0, 372), "", 26, Color.white, TextAnchor.MiddleCenter);

            _scoreText = NewText("Score", _root, new Vector2(400, 140), new Vector2(-580, -300), "", 18, Dim, TextAnchor.UpperLeft);

            // 四家座位标签
            SeatPlate(0, new Vector2(-500, -390), "我（庄）");
            SeatPlate(1, new Vector2(664, 250), "下家");
            SeatPlate(2, new Vector2(0, 330), "对家");
            SeatPlate(3, new Vector2(-664, 250), "上家");

            // 我的定缺提示
            _seatDingque = NewText("Dingque", _root, new Vector2(420, 32), new Vector2(0, -318), "", 18, Dim, TextAnchor.MiddleCenter);

            // 手牌模板 + 手牌容器（每局重建，避免残留已销毁的 TileView）
            var template = NewRect("TileTemplate", _root, new Vector2(78, 107), Vector2.zero);
            var timg = template.gameObject.AddComponent<Image>();
            timg.raycastTarget = true;
            var tv = template.gameObject.AddComponent<TileView>();
            var forward = template.gameObject.AddComponent<TileClickForwarder>();
            forward.game = this;
            template.gameObject.SetActive(false);
            _tileTemplate = tv;
            RebuildHand();

            // 出牌按钮
            _discardBtn = NewButton("Discard", _root, new Vector2(180, 64), new Vector2(620, -340), "出牌 (Space)", 22, Gold, Ink, out _);
            _discardBtn.onClick.AddListener(TryDiscardSelected);

            // 重开
            NewButton("Restart", _root, new Vector2(110, 40), new Vector2(690, -400), "重开", 16, Dim, new Color(0, 0, 0, 0.35f), out _)
                .onClick.AddListener(RestartRound);

            // 副露 + 牌河容器
            EnsureSeatDecor();

            // 提示文字
            _toastText = NewText("Toast", _root, new Vector2(760, 60), new Vector2(0, 150), "", 26, Gold, TextAnchor.MiddleCenter);
            _toastGroup = _toastText.gameObject.AddComponent<CanvasGroup>();
            _toastGroup.alpha = 0f;

            BuildClaimBar();
            BuildResultPanel();
        }

        void EnsureSeatDecor()
        {
            for (int s = 1; s <= 3; s++)
            {
                if (_oppHands[s].Count > 0) continue;
                // 对手手牌用背面牌表示，位置按座位分布
                Vector2 basePos = s == 2 ? new Vector2(0, 300) : s == 1 ? new Vector2(662, -10) : new Vector2(-662, -10);
                for (int i = 0; i < 14; i++)
                {
                    var img = NewImage($"back_{s}_{i}", _tableRoot, new Vector2(36, 49), basePos, _lib.back, Color.white);
                    img.raycastTarget = false;
                    img.rectTransform.localRotation = s == 1 ? Quaternion.Euler(0, 0, -90) : s == 3 ? Quaternion.Euler(0, 0, 90) : Quaternion.identity;
                    _oppHands[s].Add(img.rectTransform);
                }
            }
        }

        void SeatPlate(int seat, Vector2 pos, string label)
        {
            var plate = NewImage($"Plate{seat}", _root, new Vector2(136, 38), pos, null, new Color(0.02f, 0.10f, 0.07f, 0.85f));
            plate.raycastTarget = false;
            if (_skin != null && _skin.avatarFrame != null)
            {
                var avatar = NewImage($"Avatar{seat}", plate.rectTransform, new Vector2(34, 34), new Vector2(-46, 0), _skin.avatarFrame, Color.white);
                avatar.raycastTarget = false;
                NewText($"AvatarT{seat}", avatar.rectTransform, new Vector2(30, 30), Vector2.zero, label.Substring(0, 1), 14, Gold, TextAnchor.MiddleCenter);
            }
            NewText($"Name{seat}", plate.rectTransform, new Vector2(86, 30), new Vector2(12, 0), label, 18, Gold, TextAnchor.MiddleCenter);
        }

        void BuildClaimBar()
        {
            _claimBar = NewRect("ClaimBar", _root, new Vector2(640, 74), new Vector2(0, -250));
            _btnPeng = NewButton("Peng", _claimBar, new Vector2(118, 60), new Vector2(-190, 0), "碰", 24, Gold, Ink, out _);
            _btnGang = NewButton("Gang", _claimBar, new Vector2(118, 60), new Vector2(-62, 0), "杠", 24, Gold, Ink, out _);
            _btnHu = NewButton("Hu", _claimBar, new Vector2(118, 60), new Vector2(66, 0), "胡", 24, Color.white, new Color(0.62f, 0.16f, 0.10f, 1f), out _);
            _btnPass = NewButton("Pass", _claimBar, new Vector2(118, 60), new Vector2(194, 0), "过", 24, Dim, new Color(0.12f, 0.16f, 0.13f, 1f), out _);

            _btnPeng.onClick.AddListener(() => PlayerClaim(MeldType.Peng));
            _btnGang.onClick.AddListener(() => PlayerClaim(MeldType.Gang));
            _btnHu.onClick.AddListener(PlayerHu);
            _btnPass.onClick.AddListener(PlayerPass);
            _claimBar.gameObject.SetActive(false);
        }

        void BuildResultPanel()
        {
            var dim = NewImage("Result", _root, Vector2.zero, Vector2.zero, null, new Color(0, 0, 0, 0.78f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = Vector2.zero;
            dim.rectTransform.offsetMax = Vector2.zero;
            _resultRoot = dim.gameObject;

            var panel = NewImage("Panel", dim.rectTransform, new Vector2(540, 700), Vector2.zero, _skin != null ? _skin.resultPanel : null,
                _skin != null && _skin.resultPanel != null ? Color.white : new Color(0.03f, 0.12f, 0.09f, 0.95f));
            panel.raycastTarget = true;

            _resultTitle = NewText("RTitle", panel.rectTransform, new Vector2(460, 56), new Vector2(0, 210), "本局结束", 32, Gold, TextAnchor.MiddleCenter);
            _resultTitle.fontStyle = FontStyle.Bold;
            var titleOutline = _resultTitle.gameObject.AddComponent<Outline>();
            titleOutline.effectColor = new Color(0.02f, 0.06f, 0.04f, 0.95f);
            titleOutline.effectDistance = new Vector2(2f, -2f);

            _resultBody = NewText("RBody", panel.rectTransform, new Vector2(440, 360), new Vector2(0, 0), "", 20, new Color(1f, 0.97f, 0.88f, 1f), TextAnchor.UpperCenter);
            var bodyOutline = _resultBody.gameObject.AddComponent<Outline>();
            bodyOutline.effectColor = new Color(0.01f, 0.05f, 0.03f, 0.95f);
            bodyOutline.effectDistance = new Vector2(1.5f, -1.5f);
            _againBtn = NewButton("Again", panel.rectTransform, new Vector2(240, 64), new Vector2(0, -270), "再来一局", 22, Gold, Ink, out _);
            _againBtn.onClick.AddListener(RestartRound);

            _resultRoot.SetActive(false);
        }

        // ---------- UI 工具 ----------
        RectTransform NewRect(string name, Transform parent, Vector2 size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            return rt;
        }

        Image NewImage(string name, Transform parent, Vector2 size, Vector2 pos, Sprite sprite, Color color)
        {
            var rt = NewRect(name, parent, size, pos);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        Text NewText(string name, Transform parent, Vector2 size, Vector2 pos, string text, int fontSize, Color color, TextAnchor anchor)
        {
            var rt = NewRect(name, parent, size, pos);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = GetFont();
            t.text = text;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        Button NewButton(string name, Transform parent, Vector2 size, Vector2 pos, string label, int fontSize, Color fg, Color bg, out Text text)
        {
            var img = NewImage(name, parent, size, pos, null, bg);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.highlightedColor = Color.Lerp(bg, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(bg, Color.black, 0.18f);
            colors.disabledColor = new Color(bg.r, bg.g, bg.b, 0.35f);
            btn.colors = colors;
            text = NewText(name + "_t", img.rectTransform, size, Vector2.zero, label, fontSize, fg, TextAnchor.MiddleCenter);
            return btn;
        }

        static Font _font;
        static Font GetFont()
        {
            if (_font != null) return _font;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return _font;
        }

        void GoldFrame(Transform parent, float w, float h, float thickness)
        {
            NewImage("FrameT", parent, new Vector2(w, thickness), new Vector2(0, h * 0.5f), null, Gold);
            NewImage("FrameB", parent, new Vector2(w, thickness), new Vector2(0, -h * 0.5f), null, Gold);
            NewImage("FrameL", parent, new Vector2(thickness, h), new Vector2(-w * 0.5f, 0), null, Gold);
            NewImage("FrameR", parent, new Vector2(thickness, h), new Vector2(w * 0.5f, 0), null, Gold);
        }

        // =====================================================================
        // 开局 / 事件
        // =====================================================================
        void StartRound()
        {
            StopAllCoroutines();
            EnsureBuffers();
            if (_tableRoot != null) EnsureSeatDecor();
            if (_match != null) Unsubscribe();
            ClearTable();
            RebuildHand();
            _hand.gameObject.SetActive(true);
            _discardBtn.gameObject.SetActive(true);
            _toastGroup.alpha = 0f;

            _match = new MahjongMatch();
            _match.StateChanged += OnStateChanged;
            _match.TileDrawn += OnTileDrawn;
            _match.TileDiscarded += OnTileDiscarded;
            _match.HuDeclared += OnHuDeclared;
            _match.Settled += OnSettled;

            _roundActive = true;
            _resultShown = false;
            _lastWinner = -1;
            _lastFans = null;
            _lastSelfDraw = false;
            _seed = Random.Range(1, int.MaxValue);

            _resultRoot.SetActive(false);
            _claimBar.gameObject.SetActive(false);
            _discardBtn.interactable = false;
            _hand.ClearSelection();

            Debug.Log($"[TTMJ] 开局 seed={_seed} 规则={_rule.DisplayName}");
            _match.Start(_rule, _seed, 0);
            _hand.Render(_match.Hands[0].TileIds);
        }

        void Unsubscribe()
        {
            if (_match == null) return;
            _match.StateChanged -= OnStateChanged;
            _match.TileDrawn -= OnTileDrawn;
            _match.TileDiscarded -= OnTileDiscarded;
            _match.HuDeclared -= OnHuDeclared;
            _match.Settled -= OnSettled;
        }

        void OnDestroy()
        {
            Unsubscribe();
        }

        void Update()
        {
            if (_match == null || !_roundActive) return;
            _match.Tick(Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.Space)) TryDiscardSelected();
            if (Input.GetKeyDown(KeyCode.R)) RestartRound();

            UpdateHud();
        }

        void OnStateChanged(MatchState from, MatchState to)
        {
            if (!_roundActive) return;
            if (to != MatchState.Claim) _claimBar.gameObject.SetActive(false);

            switch (to)
            {
                case MatchState.Dingque:
                    if (_dingqueCo != null) StopCoroutine(_dingqueCo);
                    _dingqueCo = StartCoroutine(DingqueFlow());
                    break;
                case MatchState.Discard:
                    OnDiscardPhase();
                    break;
                case MatchState.Claim:
                    OnClaimPhase();
                    break;
                case MatchState.Settle:
                    ShowResult();
                    break;
            }
            RefreshOppHands();
            RefreshMelds();
        }

        IEnumerator DingqueFlow()
        {
            yield return new WaitForSeconds(1.1f);
            if (!_roundActive || _match.State != MatchState.Dingque) yield break;
            _match.AutoDingque();
            string s = "";
            for (int i = 0; i < 4; i++)
                s += $"{SeatNames[i]} {SuitName(_match.Hands[i].MissSuit)}  ";
            ShowToast("自动定缺：" + s, 2.2f);
            if (_seatDingque != null)
                _seatDingque.text = $"我定缺：{SuitName(_match.Hands[0].MissSuit)}";
            Debug.Log("[TTMJ] 定缺完成 " + s);
        }

        static string SuitName(TileSuit s)
        {
            switch (s) { case TileSuit.Wan: return "万"; case TileSuit.Tong: return "筒"; case TileSuit.Tiao: return "条"; default: return "字"; }
        }

        void OnDiscardPhase()
        {
            RefreshOppHands();
            RefreshMelds();
            _hand.Render(_match.Hands[0].TileIds);

            int seat = _match.CurrentSeat;
            if (seat == 0 && !_autoPlayer)
            {
                _discardBtn.interactable = true;
                ShowToast("轮到你出牌", 1.2f);
            }
            else
            {
                _discardBtn.interactable = false;
                if (_aiCo != null) StopCoroutine(_aiCo);
                _aiCo = StartCoroutine(AIDiscardFlow(seat, 0.55f));
            }
        }

        IEnumerator AIDiscardFlow(int seat, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match.State != MatchState.Discard || _match.CurrentSeat != seat) yield break;

            var hand = _match.Hands[seat];
            int tile = MahjongAI.ChooseDiscard(hand, _match.VisibleCounts(), 2,
                hand.HasDingque ? hand.MissSuit : (TileSuit?)null);
            if (tile < 0 && hand.TileIds.Count > 0) tile = hand.TileIds[0];
            if (tile >= 0) _match.Discard(seat, tile);
        }

        void OnTileDrawn(int seat, int tileId)
        {
            if (!_roundActive) return;
            if (seat == 0) _hand.Render(_match.Hands[0].TileIds, tileId);
            RefreshOppHands();
            UpdateHud();

            if (_selfHuCo != null) StopCoroutine(_selfHuCo);
            _selfHuCo = StartCoroutine(CheckSelfHu(seat, 0.4f));
        }

        IEnumerator CheckSelfHu(int seat, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match.State != MatchState.Discard || _match.CurrentSeat != seat) yield break;
            var hand = _match.Hands[seat];
            if (hand.Total % 3 != 2) yield break;
            if (!HuChecker.CanHu(hand.Counts, _rule.SevenPairsAllowed)) yield break;

            var fans = FanCalculator.Calculate(hand.Counts, hand.Melds, true, false, _match.WallRemaining == 0, hand.Melds.Count == 0);
            _lastWinner = seat;
            _lastSelfDraw = true;
            _lastFans = fans;
            int total = FanCalculator.TotalFan(fans);
            Debug.Log($"[TTMJ] {SeatNames[seat]} 自摸，番数 {total}");
            ShowToast($"{SeatNames[seat]} 自摸！", 1.6f);
            _match.SettleHu(seat, total);
        }

        void OnTileDiscarded(int seat, int tileId)
        {
            if (!_roundActive) return;
            if (seat == 0) _hand.Render(_match.Hands[0].TileIds);
            AddRiverTile(seat, tileId, _match.Rivers[seat].Count - 1);
            RefreshOppHands();
            UpdateHud();
        }

        void OnHuDeclared(int seat, List<FanItem> fans)
        {
            _lastWinner = seat;
            _lastSelfDraw = false;
            _lastFans = fans;
            int total = FanCalculator.TotalFan(fans);
            Debug.Log($"[TTMJ] {SeatNames[seat]} 胡牌，番数 {total}");
            _match.SettleHu(seat, total);
        }

        void OnSettled()
        {
            ShowResult();
        }

        // =====================================================================
        // 鸣牌
        // =====================================================================
        void OnClaimPhase()
        {
            int code = _match.PendingTile / 4;
            int from = _match.PendingFrom;

            bool meHu = CanSeatHu(0, code);
            bool meGang = CanSeatGang(0, code);
            bool mePeng = CanSeatPeng(0, code);

            if (_autoPlayer)
            {
                if (_claimCo != null) StopCoroutine(_claimCo);
                _claimCo = StartCoroutine(AutoPlayerClaimFlow(0.5f));
                return;
            }

            if (meHu)
            {
                ShowClaimBar(hu: true, gang: false, peng: false);
                ShowToast("可以胡牌！", 1.2f);
                return;
            }
            if (TryRivalHuNow()) return;

            if (meGang || mePeng)
            {
                ShowClaimBar(hu: false, gang: meGang, peng: mePeng);
                return;
            }

            if (_claimCo != null) StopCoroutine(_claimCo);
            _claimCo = StartCoroutine(RivalClaimFlow(0.6f));
        }

        void ShowClaimBar(bool hu, bool gang, bool peng)
        {
            _claimBar.gameObject.SetActive(true);
            _btnHu.gameObject.SetActive(hu);
            _btnGang.gameObject.SetActive(gang);
            _btnPeng.gameObject.SetActive(peng);
            _btnPass.gameObject.SetActive(true);

            // 按当前可见按钮数量居中排布
            var shown = new List<Button>(4);
            if (peng) shown.Add(_btnPeng);
            if (gang) shown.Add(_btnGang);
            if (hu) shown.Add(_btnHu);
            shown.Add(_btnPass);
            for (int i = 0; i < shown.Count; i++)
                shown[i].GetComponent<RectTransform>().anchoredPosition = new Vector2((i - (shown.Count - 1) * 0.5f) * 128f, 0);

            _discardBtn.interactable = false;
        }

        void PlayerClaim(MeldType type)
        {
            if (_match.State != MatchState.Claim) return;
            int from = _match.PendingFrom;
            bool ok = type == MeldType.Gang ? _match.ClaimGang(0) : _match.ClaimPeng(0);
            if (ok) RemoveLastRiverVisual(from);
            else ShowToast("鸣牌失败（牌已被处理）", 1f);
            _claimBar.gameObject.SetActive(false);
        }

        void PlayerHu()
        {
            if (_match.State != MatchState.Claim) return;
            if (!_match.ClaimHu(0)) ShowToast("不能胡", 1f);
            _claimBar.gameObject.SetActive(false);
        }

        void PlayerPass()
        {
            _claimBar.gameObject.SetActive(false);
            if (_match.State != MatchState.Claim) return;
            if (TryRivalHuNow()) return;
            if (TryRivalGangPengNow()) return;
            _match.ResolveClaim();
        }

        bool TryRivalHuNow()
        {
            int code = _match.PendingTile / 4;
            for (int s = 1; s <= 3; s++)
            {
                if (s == _match.PendingFrom) continue;
                if (!CanSeatHu(s, code)) continue;
                var hand = _match.Hands[s];
                hand.Counts[code]++;
                var fans = FanCalculator.Calculate(hand.Counts, hand.Melds, false, false, _match.WallRemaining == 0, hand.Melds.Count == 0);
                hand.Counts[code]--;
                _lastWinner = s; _lastSelfDraw = false; _lastFans = fans;
                if (_match.ClaimHu(s)) return true;
            }
            return false;
        }

        bool TryRivalGangPengNow()
        {
            int code = _match.PendingTile / 4;
            int from = _match.PendingFrom;
            for (int s = 1; s <= 3; s++)
            {
                if (s == _match.PendingFrom) continue;
                if (CanSeatGang(s, code) && _match.ClaimGang(s)) { RemoveLastRiverVisual(from); return true; }
            }
            for (int s = 1; s <= 3; s++)
            {
                if (s == _match.PendingFrom) continue;
                if (CanSeatPeng(s, code) && MahjongAI.ShouldPeng(_match.Hands[s], code, 2) && _match.ClaimPeng(s)) { RemoveLastRiverVisual(from); return true; }
            }
            return false;
        }

        void RemoveLastRiverVisual(int seat)
        {
            if (seat < 0 || seat > 3) return;
            var list = _rivers[seat];
            if (list.Count == 0) return;
            var img = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
            if (img != null) Destroy(img.gameObject);
        }

        IEnumerator RivalClaimFlow(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match.State != MatchState.Claim) yield break;
            if (TryRivalHuNow()) yield break;
            if (TryRivalGangPengNow()) yield break;
            _match.ResolveClaim();
        }

        IEnumerator AutoPlayerClaimFlow(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match.State != MatchState.Claim) yield break;
            int code = _match.PendingTile / 4;

            if (CanSeatHu(0, code))
            {
                var hand = _match.Hands[0];
                hand.Counts[code]++;
                var fans = FanCalculator.Calculate(hand.Counts, hand.Melds, false, false, _match.WallRemaining == 0, hand.Melds.Count == 0);
                hand.Counts[code]--;
                _lastWinner = 0; _lastSelfDraw = false; _lastFans = fans;
                if (_match.ClaimHu(0)) yield break;
            }

            if (TryRivalHuNow()) yield break;

            int from = _match.PendingFrom;
            if (CanSeatGang(0, code) && _match.ClaimGang(0)) { RemoveLastRiverVisual(from); yield break; }
            if (CanSeatPeng(0, code) && _match.ClaimPeng(0)) { RemoveLastRiverVisual(from); yield break; }
            if (TryRivalGangPengNow()) yield break;
            _match.ResolveClaim();
        }

        public void ToggleAuto()
        {
            _autoPlayer = !_autoPlayer;
            if (_autoText != null) _autoText.text = _autoPlayer ? "托管：开" : "托管：关";
            ShowToast(_autoPlayer ? "托管已开启" : "托管已关闭", 1.2f);
            if (_autoPlayer && _match != null && _match.State == MatchState.Discard && _match.CurrentSeat == 0)
            {
                if (_aiCo != null) StopCoroutine(_aiCo);
                _aiCo = StartCoroutine(AIDiscardFlow(0, 0.3f));
            }
        }

        bool CanSeatHu(int seat, int code)
        {
            if (seat == _match.PendingFrom) return false;
            var h = _match.Hands[seat];
            if (h.CountOf(code) >= 4) return false;
            h.Counts[code]++;
            bool ok = HuChecker.CanHu(h.Counts, _rule.SevenPairsAllowed);
            h.Counts[code]--;
            return ok;
        }

        bool CanSeatPeng(int seat, int code)
        {
            if (seat == _match.PendingFrom) return false;
            return _match.Hands[seat].CountOf(code) >= 2;
        }

        bool CanSeatGang(int seat, int code)
        {
            if (seat == _match.PendingFrom) return false;
            return _match.Hands[seat].CountOf(code) >= 3;
        }

        // =====================================================================
        // 渲染
        // =====================================================================
        void AddRiverTile(int seat, int tileId, int index)
        {
            if (index < 0) return;
            var pos = RiverPos(seat, index);
            var img = NewImage($"river_{seat}_{index}", _tableRoot, new Vector2(48, 66), pos, _lib.FaceOf(tileId / 4), Color.white);
            img.raycastTarget = false;
            img.rectTransform.localRotation = Quaternion.Euler(0, 0, SeatRot(seat));
            _rivers[seat].Add(img);
        }

        static Vector2 RiverPos(int seat, int index)
        {
            int col = index % 8, row = index / 8;
            switch (seat)
            {
                case 0: return new Vector2(-196 + col * 56, -240 + row * 72);
                case 2: return new Vector2(196 - col * 56, 240 - row * 72);
                case 1: return new Vector2(560 - row * 72, -182 + col * 56);
                default: return new Vector2(-560 + row * 72, 182 - col * 56);
            }
        }

        static float SeatRot(int seat)
        {
            switch (seat) { case 1: return -90f; case 2: return 180f; case 3: return 90f; default: return 0f; }
        }

        void ClearTable()
        {
            for (int s = 0; s < 4; s++)
            {
                foreach (var img in _rivers[s]) if (img) Destroy(img.gameObject);
                foreach (var img in _melds[s]) if (img) Destroy(img.gameObject);
                _rivers[s].Clear();
                _melds[s].Clear();
            }
        }

        void RebuildHand()
        {
            if (_hand != null) Destroy(_hand.gameObject);
            var handRt = NewRect("Hand", _root, new Vector2(1240, 150), new Vector2(0, -352));
            _hand = handRt.gameObject.AddComponent<HandView>();
            _hand.library = _lib;
            _hand.tileWidth = 78;
            _hand.overlap = 58;
            _hand.drawnGap = 26;
            _hand.maxWidth = 1240;
            if (_tileTemplate != null) _hand.tilePrefab = _tileTemplate;
            _hand.transform.SetSiblingIndex(2);   // 保持在桌面之上、HUD/结算之下
        }

        void RefreshOppHands()
        {
            if (_match == null) return;
            for (int s = 1; s <= 3; s++)
            {
                int count = _match.Hands[s].Total;
                var list = _oppHands[s];
                if (list.Count == 0) continue;
                for (int i = 0; i < list.Count; i++)
                {
                    bool show = i < count;
                    list[i].gameObject.SetActive(show);
                    if (!show) continue;
                    if (s == 2)
                        list[i].anchoredPosition = new Vector2(-(count - 1) * 19f + i * 38f, 300);
                    else if (s == 1)
                        list[i].anchoredPosition = new Vector2(662, -10 + (i - (count - 1) * 0.5f) * 38f);
                    else
                        list[i].anchoredPosition = new Vector2(-662, -10 + (i - (count - 1) * 0.5f) * 38f);
                }
            }
        }

        void RefreshMelds()
        {
            if (_match == null) return;
            for (int s = 0; s < 4; s++)
            {
                foreach (var img in _melds[s]) if (img) Destroy(img.gameObject);
                _melds[s].Clear();

                var hand = _match.Hands[s];
                if (hand.Melds.Count == 0) continue;
                Vector2 anchor = s == 0 ? new Vector2(-520, -300) : s == 2 ? new Vector2(500, 300) : s == 1 ? new Vector2(612, -310) : new Vector2(-612, 310);
                Vector2 step = s == 0 ? new Vector2(44, 0) : s == 2 ? new Vector2(-44, 0) : s == 1 ? new Vector2(0, 44) : new Vector2(0, -44);
                int cursor = 0;
                foreach (var m in hand.Melds)
                {
                    foreach (var id in m.Ids)
                    {
                        var img = NewImage($"meld_{s}_{cursor}", _tableRoot, new Vector2(42, 58),
                            anchor + step * cursor, _lib.FaceOf(id / 4), Color.white);
                        img.raycastTarget = false;
                        img.rectTransform.localRotation = Quaternion.Euler(0, 0, SeatRot(s));
                        _melds[s].Add(img);
                        cursor++;
                    }
                    cursor++;
                }
            }
        }

        void UpdateHud()
        {
            if (_match == null) return;
            _wallText.text = $"余牌 {_match.WallRemaining}";

            if (_match.State == MatchState.Discard)
            {
                if (_match.CurrentSeat == 0)
                {
                    float left = Mathf.Max(0, _rule.DiscardSeconds - _match.Timer);
                    _turnText.text = $"轮到你出牌   {left:0}s";
                    _turnText.color = left < 8 ? new Color(0.95f, 0.55f, 0.35f) : Gold;
                }
                else
                {
                    _turnText.text = $"{SeatNames[_match.CurrentSeat]} 思考中…";
                    _turnText.color = Dim;
                }
            }
            else if (_match.State == MatchState.Claim)
            {
                _turnText.text = "等待鸣牌判定…";
                _turnText.color = Gold;
            }
            else if (_match.State == MatchState.Dingque)
            {
                _turnText.text = "定缺中…";
                _turnText.color = Dim;
            }
            else if (_match.State == MatchState.Settle)
            {
                _turnText.text = "本局结束";
                _turnText.color = Gold;
            }

            int[] sc = _match.Scores;
            _scoreText.text = $"<color=#D9B45B>积分</color>\n我 {sc[0]}\n下家 {sc[1]}\n对家 {sc[2]}\n上家 {sc[3]}";
        }

        void TryDiscardSelected()
        {
            if (_match == null || _match.State != MatchState.Discard || _match.CurrentSeat != 0) return;
            int id = _hand.SelectedTileId;
            if (id < 0) { ShowToast("先点一张牌", 0.8f); return; }
            if (_match.Discard(0, id))
            {
                _hand.ClearSelection();
                _discardBtn.interactable = false;
            }
        }

        public void OnTileClicked(TileView tile)
        {
            if (_match == null || _match.State != MatchState.Discard || _match.CurrentSeat != 0) return;
            _hand.Select(tile);
        }

        // =====================================================================
        // 提示 / 结算
        // =====================================================================
        void ShowToast(string msg, float duration)
        {
            _toastText.text = msg;
            if (_toastCo != null) StopCoroutine(_toastCo);
            _toastCo = StartCoroutine(ToastFlow(duration));
        }

        IEnumerator ToastFlow(float duration)
        {
            _toastGroup.alpha = 1f;
            yield return new WaitForSeconds(duration);
            for (float t = 0; t < 0.35f; t += Time.deltaTime)
            {
                _toastGroup.alpha = 1f - t / 0.35f;
                yield return null;
            }
            _toastGroup.alpha = 0f;
        }

        void ShowResult()
        {
            if (_resultShown) return;
            _resultShown = true;
            _roundActive = false;
            if (_turnText != null) _turnText.text = "本局结束";
            _claimBar.gameObject.SetActive(false);
            _discardBtn.gameObject.SetActive(false);
            if (_hand != null) _hand.gameObject.SetActive(false);
            _resultRoot.SetActive(true);
            _resultRoot.transform.SetAsLastSibling();

            string title;
            string body = "";
            if (_lastWinner >= 0)
            {
                title = _lastSelfDraw ? $"{SeatNames[_lastWinner]} 自摸！" : $"{SeatNames[_lastWinner]} 胡牌！";
                int totalFan = _lastFans != null ? FanCalculator.TotalFan(_lastFans) : 0;
                body += $"<color=#D9B45B>番型</color>\n";
                if (_lastFans != null && _lastFans.Count > 0)
                {
                    foreach (var f in _lastFans) body += $"{f.Name} +{f.Fan}\n";
                }
                else body += "平胡\n";
                body += $"\n合计 {totalFan} 番\n\n";
            }
            else
            {
                title = "流局";
                body += "牌墙已摸完，本局无人胡牌\n\n";
            }

            var sc = _match.Scores;
            body += "<color=#D9B45B>本局积分</color>\n";
            for (int i = 0; i < 4; i++)
                body += $"{SeatNames[i]}   {sc[i]}\n";

            _resultTitle.text = title;
            _resultBody.text = body;
            Debug.Log($"[TTMJ] 结算 {title}\n{body}");
        }

        void RestartRound()
        {
            Debug.Log("[TTMJ] 重新开局");
            StartRound();
        }
    }

    /// <summary>把牌的点击转发给 MahjongGame（TileView 本身不处理输入）</summary>
    public class TileClickForwarder : MonoBehaviour, IPointerClickHandler
    {
        public MahjongGame game;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (game != null) game.OnTileClicked(GetComponent<TileView>());
        }
    }
}
