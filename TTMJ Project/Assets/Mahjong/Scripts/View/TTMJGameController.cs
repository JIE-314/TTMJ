// TTMJGameController.cs —— 预制体化牌桌控制器
// 职责：把 MahjongMatch 的状态/事件翻译成场景里的手牌、牌河、副露、座位、计时、动效与结算。
// 规则判断全部在 Core；本文件不做“能不能胡/碰”的规则计算，只调用 Core 的 API。
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TTMJ.AI;
using TTMJ.Config;
using TTMJ.Core;

namespace TTMJ.View
{
    public class TTMJGameController : MonoBehaviour
    {
        [Header("配置资产")]
        public RuleSetAsset ruleAsset;
        public TileSpriteLibrary tileLibrary;

        [Header("牌桌视图")]
        public RectTransform tableRoot;
        public RectTransform wallAnchor;
        public HandView handView;
        public TileView riverTilePrefab;
        public RectTransform[] riverRoots = new RectTransform[4];
        public RectTransform[] meldRoots = new RectTransform[4];
        public OpponentHandView[] opponentHands = new OpponentHandView[4];
        public SeatView[] seats = new SeatView[4];
        public VFXHuView huVfx;
        public UIParticleFx particles;

        [Header("HUD")]
        public Text turnText;
        public Text wallText;
        public Text roundText;
        public Text modeText;
        public Image timerFill;
        public Button discardButton;
        public Button autoButton;
        public Text autoText;
        public Button restartButton;
        public Button tingButton;
        public Button shareButton;

        [Header("面板")]
        public ClaimBarView claimBar;
        public ResultPanelView resultPanel;
        public ToastView toast;
        public CanvasGroup lobbyGroup;
        public CanvasGroup fadeGroup;
        public GameObject rulesRoot;
        public Button startButton;
        public Button rulesButton;
        public Button closeRulesButton;
        public Button againButton;
        public Button lobbyButton;

        [Header("服务")]
        public TTMJAudio audio;

        MahjongMatch _match;
        RuleConfig _rule;
        bool _roundActive;
        bool _resultShown;
        bool _resultPending;
        bool _autoPlayer;
        int _lastWinner = -1;
        bool _lastSelfDraw;
        List<FanItem> _lastFans;
        int _seed;
        int _roundNo;
        string _modeTitle = "血战到底";

        Coroutine _aiCo;
        Coroutine _selfHuCo;
        Coroutine _claimCo;
        Coroutine _dingqueCo;

        readonly List<TileView>[] _riverViews = new List<TileView>[4];
        readonly List<TileView>[] _meldViews = new List<TileView>[4];
        readonly int[] _meldSig = new int[4] { -1, -1, -1, -1 };

        static readonly string[] SeatNames = { "我", "下家", "对家", "上家" };
        static readonly string[] SeatInitials = { "我", "下", "对", "上" };
        static readonly Color[] SeatColors =
        {
            new Color(0.82f, 0.68f, 0.32f),
            new Color(0.28f, 0.62f, 0.50f),
            new Color(0.72f, 0.32f, 0.28f),
            new Color(0.30f, 0.50f, 0.72f)
        };

        void Awake()
        {
            for (int i = 0; i < 4; i++)
            {
                _riverViews[i] = new List<TileView>(24);
                _meldViews[i] = new List<TileView>(12);
            }
            var selectedRule = TTMJModeCatalog.LoadRule();
            if (selectedRule && (!ruleAsset || GameSession.AutoStart)) ruleAsset = selectedRule;
            if (ruleAsset) _rule = ruleAsset.ToConfig();
            else _rule = RuleConfig.Blood();
            BindButtons();
        }

        void Start()
        {
            DOTween.SetTweensCapacity(1500, 600);
            if (handView)
            {
                handView.library = tileLibrary;
                handView.TileClicked += OnHandTileClicked;
            }
            if (claimBar)
            {
                if (claimBar.pengButton) claimBar.pengButton.onClick.AddListener(() => PlayerClaim(MeldType.Peng));
                if (claimBar.gangButton) claimBar.gangButton.onClick.AddListener(() => PlayerClaim(MeldType.Gang));
                if (claimBar.huButton) claimBar.huButton.onClick.AddListener(PlayerHu);
                if (claimBar.passButton) claimBar.passButton.onClick.AddListener(PlayerPass);
            }
            if (resultPanel)
            {
                if (resultPanel.againButton) resultPanel.againButton.onClick.AddListener(RestartRound);
                if (resultPanel.lobbyButton) resultPanel.lobbyButton.onClick.AddListener(ShowLobby);
            }
            if (againButton) againButton.onClick.AddListener(RestartRound);
            if (lobbyButton) lobbyButton.onClick.AddListener(ShowLobby);

            for (int s = 0; s < 4; s++)
                if (seats[s]) seats[s].Bind(SeatNames[s], SeatInitials[s], 0, false, SeatColors[s]);

            if (modeText) modeText.text = _rule.DisplayName + " · 单机 1v3";
            if (wallText) wallText.text = "余牌 136";
            if (turnText) turnText.text = "点击「开始游戏」";
            if (GameSession.AutoStart)
            {
                GameSession.AutoStart = false;
                StartGame();
            }
            else
            {
                ShowLobbyImmediate();
            }
        }

        void OnDestroy()
        {
            Unsubscribe();
            if (handView) handView.TileClicked -= OnHandTileClicked;
        }

        void BindButtons()
        {
            if (startButton) startButton.onClick.AddListener(StartGame);
            if (rulesButton) rulesButton.onClick.AddListener(ShowRules);
            if (closeRulesButton) closeRulesButton.onClick.AddListener(HideRules);
            if (discardButton) discardButton.onClick.AddListener(TryDiscardSelected);
            if (autoButton) autoButton.onClick.AddListener(ToggleAuto);
            if (restartButton) restartButton.onClick.AddListener(RestartRound);
            if (tingButton) tingButton.onClick.AddListener(ShowTing);
            if (shareButton) shareButton.onClick.AddListener(ShareResult);
        }

        void Update()
        {
            if (lobbyGroup && lobbyGroup.gameObject.activeInHierarchy)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                    StartGame();
                return;
            }
            if (_match == null || !_roundActive)
            {
                if (_resultShown && resultPanel && resultPanel.gameObject.activeSelf)
                {
                    if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                        RestartRound();
                    else if (Input.GetKeyDown(KeyCode.Escape))
                        ShowLobby();
                }
                return;
            }

            _match.Tick(Time.deltaTime);
            if (_match.State == MatchState.Claim && Input.GetKeyDown(KeyCode.P)) PlayerPass();
            if (Input.GetKeyDown(KeyCode.A)) ToggleAuto();
            if (Input.GetKeyDown(KeyCode.Space)) TryDiscardSelected();
            if (Input.GetKeyDown(KeyCode.R)) RestartRound();
            UpdateHud();
        }

        // =====================================================================
        // 开局
        // =====================================================================
        void StartGame()
        {
            if (_roundActive) return;
            if (startButton) startButton.interactable = false;
            if (lobbyGroup)
            {
                lobbyGroup.DOKill();
                lobbyGroup.DOFade(0f, 0.25f).SetEase(Ease.OutQuad)
                    .OnComplete(() =>
                    {
                        lobbyGroup.gameObject.SetActive(false);
                        StartCoroutine(DelayedStart(0.12f));
                    });
            }
            else
            {
                StartCoroutine(DelayedStart(0.2f));
            }
        }

        IEnumerator DelayedStart(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive) StartRound();
        }

        void StartRound()
        {
            StopAllCoroutines();
            Unsubscribe();
            ClearTable();

            if (ruleAsset) _rule = ruleAsset.ToConfig();
            _modeTitle = TTMJModeCatalog.Get(TTMJModeCatalog.SelectedId).title;
            ReplaceLegacyBrand();
            _roundActive = true;
            _resultShown = false;
            _resultPending = false;
            _lastWinner = -1;
            _lastFans = null;
            _lastSelfDraw = false;
            _roundNo++;
            _seed = new System.Random(System.Environment.TickCount ^ _roundNo * 7919).Next(1, int.MaxValue);

            _match = new MahjongMatch();
            Subscribe();

            if (handView) handView.gameObject.SetActive(true);
            if (discardButton) { discardButton.gameObject.SetActive(true); discardButton.interactable = false; }
            if (autoButton) autoButton.gameObject.SetActive(true);
            if (restartButton) restartButton.gameObject.SetActive(true);
            if (claimBar) claimBar.Hide(true);
            if (resultPanel) resultPanel.Hide(true);
            if (toast) toast.Hide();

            _match.Start(_rule, _seed, 0);

            if (handView)
            {
                handView.Render(_match.Hands[0].TileIds);
                handView.PlayDeal(new Vector2(0f, 250f), 0.016f);
            }
            RefreshOpponents(true);
            RefreshSeats();
            UpdateHud();

            if (turnText) turnText.text = "发牌完成，自动定缺…";
            if (toast) toast.Show("开局 · " + _rule.DisplayName, 1.5f);
            if (audio) audio.Play("whoosh", 0.8f);
        }

        void ReplaceLegacyBrand()
        {
            foreach (var text in FindObjectsOfType<Text>())
            {
                if (!text) continue;
                if (text.text == "国潮麻将" || text.text == "巷口麻将") text.text = "一起胡牌";
                else if (text.text.Contains("巷口麻将")) text.text = text.text.Replace("巷口麻将", "一起胡牌");
                if (text.text.Contains("血流成河")) text.text = text.text.Replace("血流成河", _modeTitle);
            }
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

        void Subscribe()
        {
            _match.StateChanged += OnStateChanged;
            _match.TileDrawn += OnTileDrawn;
            _match.TileDiscarded += OnTileDiscarded;
            _match.HuDeclared += OnHuDeclared;
            _match.Settled += OnSettled;
        }

        void ClearTable()
        {
            if (_match != null)
            {
                for (int s = 0; s < 4; s++)
                {
                    for (int i = 0; i < _riverViews[s].Count; i++)
                        if (_riverViews[s][i]) Destroy(_riverViews[s][i].gameObject);
                    for (int i = 0; i < _meldViews[s].Count; i++)
                        if (_meldViews[s][i]) Destroy(_meldViews[s][i].gameObject);
                    _riverViews[s].Clear();
                    _meldViews[s].Clear();
                    _meldSig[s] = -1;
                }
            }
            if (handView) handView.ClearAll();
            for (int s = 1; s < 4; s++) if (opponentHands[s]) opponentHands[s].Clear();
            if (claimBar) claimBar.Hide(true);
            if (resultPanel) resultPanel.Hide(true);
            if (huVfx) huVfx.gameObject.SetActive(false);
        }

        // =====================================================================
        // 状态
        // =====================================================================
        void OnStateChanged(MatchState from, MatchState to)
        {
            if (!_roundActive) return;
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
                    if (discardButton) discardButton.interactable = false;
                    if (_lastWinner < 0) StartResultPending(0.35f);
                    break;
            }
            RefreshOpponents(false);
            RefreshSeats();
            UpdateHud();
        }

        IEnumerator DingqueFlow()
        {
            yield return new WaitForSeconds(1.0f);
            if (!_roundActive || _match == null || _match.State != MatchState.Dingque) yield break;
            _match.AutoDingque();
            string s = "";
            for (int i = 0; i < 4; i++)
                s += SeatNames[i] + " " + SuitName(_match.Hands[i].MissSuit) + "  ";
            if (toast) toast.Show("自动定缺：" + s, 2.3f);
            RefreshSeats();
            UpdateHud();
        }

        static string SuitName(TileSuit s)
        {
            switch (s)
            {
                case TileSuit.Wan: return "万";
                case TileSuit.Tong: return "筒";
                case TileSuit.Tiao: return "条";
                default: return "字";
            }
        }

        void OnDiscardPhase()
        {
            if (_match == null) return;
            RefreshOpponents(false);
            RefreshSeats();
            if (handView && _match.Hands[0] != null)
                handView.Render(_match.Hands[0].TileIds);

            int seat = _match.CurrentSeat;
            if (seat == 0 && !_autoPlayer)
            {
                if (discardButton) discardButton.interactable = true;
                if (toast) toast.Show("轮到你出牌", 1.1f);
            }
            else
            {
                if (discardButton) discardButton.interactable = false;
                if (_aiCo != null) StopCoroutine(_aiCo);
                _aiCo = StartCoroutine(AIDiscardFlow(seat, 0.55f));
            }
        }

        IEnumerator AIDiscardFlow(int seat, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match == null || _match.State != MatchState.Discard || _match.CurrentSeat != seat)
                yield break;

            var hand = _match.Hands[seat];
            int tile = MahjongAI.ChooseDiscard(hand, _match.VisibleCounts(), 2,
                hand.HasDingque ? hand.MissSuit : (TileSuit?)null);
            if (tile < 0 && hand.TileIds.Count > 0) tile = hand.TileIds[0];
            if (tile >= 0) _match.Discard(seat, tile);
        }

        // =====================================================================
        // 摸牌 / 出牌 / 自摸
        // =====================================================================
        void OnTileDrawn(int seat, int tileId)
        {
            if (!_roundActive || _match == null) return;
            if (seat == 0 && handView)
            {
                handView.Render(_match.Hands[0].TileIds, tileId);
                handView.PlayDraw(new Vector2(0f, 220f));
                if (audio) audio.Play("draw", 0.8f);
            }
            RefreshOpponents(false);
            RefreshSeats();
            UpdateHud();

            if (_selfHuCo != null) StopCoroutine(_selfHuCo);
            _selfHuCo = StartCoroutine(CheckSelfHu(seat, 0.36f));
        }

        IEnumerator CheckSelfHu(int seat, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match == null) yield break;
            if (_match.State != MatchState.Discard || _match.CurrentSeat != seat) yield break;

            var hand = _match.Hands[seat];
            if (hand.Total % 3 != 2) yield break;
            if (!HuChecker.CanHu(hand.Counts, _rule.SevenPairsAllowed)) yield break;

            var fans = FanCalculator.Calculate(hand.Counts, hand.Melds, true, false,
                _match.WallRemaining == 0, hand.Melds.Count == 0);
            _lastWinner = seat;
            _lastSelfDraw = true;
            _lastFans = fans;
            int total = FanCalculator.TotalFan(fans);
            if (toast) toast.Show(SeatNames[seat] + " 自摸！", 1.5f);
            if (audio) audio.Play("hu");
            if (huVfx) huVfx.Play();
            _match.SettleHu(seat, total);
        }

        void OnTileDiscarded(int seat, int tileId)
        {
            if (!_roundActive || _match == null) return;
            int index = _match.Rivers[seat].Count - 1;
            if (index < 0) return;

            TileView source = null;
            if (seat == 0 && handView) source = handView.GetView(tileId);
            SpawnRiverTile(seat, tileId, index, source);

            if (seat == 0 && handView) handView.Render(_match.Hands[0].TileIds);
            RefreshOpponents(false);
            RefreshMelds();
            RefreshSeats();
            UpdateHud();
            if (audio) audio.Play("discard", 0.9f);
            if (particles) particles.Burst(Vector2.zero, 8, new Color(0.95f, 0.82f, 0.46f, 1f), 70f, false);
        }

        void SpawnRiverTile(int seat, int tileId, int index, TileView source)
        {
            if (!riverTilePrefab || !riverRoots[seat]) return;
            var view = Instantiate(riverTilePrefab, riverRoots[seat]);
            var rt = view.Rect;
            view.Bind(tileId, tileLibrary, true);
            view.SetInteractable(false);
            rt.sizeDelta = new Vector2(52f, 72f);
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one * 0.72f;

            Vector2 target = RiverPos(index);
            Vector2 start = target + new Vector2(0f, 46f);
            if (source && source.Rect)
            {
                Vector3 world = source.Rect.position;
                start = riverRoots[seat].InverseTransformPoint(world);
            }
            rt.anchoredPosition = start;
            _riverViews[seat].Add(view);

            var seq = DOTween.Sequence().SetLink(view.gameObject);
            seq.Append(rt.DOAnchorPos(target, 0.18f).SetEase(Ease.OutCubic))
               .Join(rt.DOScale(0.72f, 0.18f).SetEase(Ease.OutBack))
               .OnComplete(() => { if (view && view.Rect) view.Rect.anchoredPosition = target; });
        }

        static Vector2 RiverPos(int index)
        {
            int col = index % 8;
            int row = index / 8;
            return new Vector2(-196f + col * 56f, 26f + row * 72f);
        }

        // =====================================================================
        // 鸣牌
        // =====================================================================
        void OnClaimPhase()
        {
            if (_match == null) return;
            RefreshOpponents(false);
            RefreshSeats();
            if (discardButton) discardButton.interactable = false;

            int code = _match.PendingTile / 4;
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
                if (claimBar) claimBar.Show(false, false, true);
                if (toast) toast.Show("可以胡牌！", 1.1f);
                return;
            }
            if (TryRivalHuNow()) return;

            if (meGang || mePeng)
            {
                if (claimBar) claimBar.Show(mePeng, meGang, false);
                if (toast) toast.Show(meGang ? "可以杠！" : "可以碰！", 1.0f);
                return;
            }

            if (_claimCo != null) StopCoroutine(_claimCo);
            _claimCo = StartCoroutine(RivalClaimFlow(0.55f));
        }

        void PlayerClaim(MeldType type)
        {
            if (_match == null || _match.State != MatchState.Claim) return;
            int from = _match.PendingFrom;
            bool ok = type == MeldType.Gang ? _match.ClaimGang(0) : _match.ClaimPeng(0);
            if (ok)
            {
                RemoveLastRiverVisual(from);
                RefreshMelds();
                RefreshOpponents(false);
                if (toast) toast.Show(type == MeldType.Gang ? "我 杠！" : "我 碰！", 1.2f);
                if (audio) audio.Play(type == MeldType.Gang ? "gang" : "peng");
                if (particles) particles.Burst(Vector2.zero, 18, new Color(1f, 0.8f, 0.36f, 1f), 140f, true);
            }
            else if (toast) toast.Show("鸣牌失败（牌已被处理）", 1.0f);
            if (claimBar) claimBar.Hide();
        }

        void PlayerHu()
        {
            if (_match == null || _match.State != MatchState.Claim) return;
            if (!_match.ClaimHu(0)) { if (toast) toast.Show("不能胡", 1.0f); return; }
            if (claimBar) claimBar.Hide();
        }

        void PlayerPass()
        {
            if (claimBar) claimBar.Hide();
            if (_match == null || _match.State != MatchState.Claim) return;
            if (TryRivalHuNow()) return;
            if (TryRivalGangPengNow()) return;
            _match.ResolveClaim();
        }

        bool TryRivalHuNow()
        {
            if (_match == null) return false;
            int code = _match.PendingTile / 4;
            for (int s = 1; s <= 3; s++)
            {
                if (s == _match.PendingFrom) continue;
                if (!CanSeatHu(s, code)) continue;
                if (_match.ClaimHu(s)) return true;
            }
            return false;
        }

        bool TryRivalGangPengNow()
        {
            if (_match == null) return false;
            int code = _match.PendingTile / 4;
            int from = _match.PendingFrom;
            for (int s = 1; s <= 3; s++)
            {
                if (s == from) continue;
                if (CanSeatGang(s, code) && _match.ClaimGang(s))
                {
                    RemoveLastRiverVisual(from);
                    if (toast) toast.Show(SeatNames[s] + " 杠！", 1.0f);
                    return true;
                }
            }
            for (int s = 1; s <= 3; s++)
            {
                if (s == from) continue;
                if (CanSeatPeng(s, code) && MahjongAI.ShouldPeng(_match.Hands[s], code, 2) && _match.ClaimPeng(s))
                {
                    RemoveLastRiverVisual(from);
                    if (toast) toast.Show(SeatNames[s] + " 碰！", 1.0f);
                    return true;
                }
            }
            return false;
        }

        IEnumerator RivalClaimFlow(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match == null || _match.State != MatchState.Claim) yield break;
            if (TryRivalHuNow()) yield break;
            if (TryRivalGangPengNow()) yield break;
            _match.ResolveClaim();
        }

        IEnumerator AutoPlayerClaimFlow(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_roundActive || _match == null || _match.State != MatchState.Claim) yield break;
            int code = _match.PendingTile / 4;

            if (CanSeatHu(0, code) && _match.ClaimHu(0)) yield break;
            if (TryRivalHuNow()) yield break;

            int from = _match.PendingFrom;
            if (CanSeatGang(0, code) && _match.ClaimGang(0))
            {
                RemoveLastRiverVisual(from);
                yield break;
            }
            if (CanSeatPeng(0, code) && _match.ClaimPeng(0))
            {
                RemoveLastRiverVisual(from);
                yield break;
            }
            if (TryRivalGangPengNow()) yield break;
            _match.ResolveClaim();
        }

        void RemoveLastRiverVisual(int seat)
        {
            if (seat < 0 || seat > 3 || _riverViews[seat].Count == 0) return;
            var list = _riverViews[seat];
            var view = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
            if (view) Destroy(view.gameObject);
        }

        bool CanSeatHu(int seat, int code)
        {
            if (_match == null || seat == _match.PendingFrom) return false;
            var h = _match.Hands[seat];
            if (h.CountOf(code) >= 4) return false;
            h.Counts[code]++;
            bool ok = HuChecker.CanHu(h.Counts, _rule.SevenPairsAllowed);
            h.Counts[code]--;
            return ok;
        }

        bool CanSeatPeng(int seat, int code)
        {
            if (_match == null || seat == _match.PendingFrom) return false;
            return _match.Hands[seat].CountOf(code) >= 2;
        }

        bool CanSeatGang(int seat, int code)
        {
            if (_match == null || seat == _match.PendingFrom) return false;
            return _match.Hands[seat].CountOf(code) >= 3;
        }

        // =====================================================================
        // 胡牌 / 结算
        // =====================================================================
        void OnHuDeclared(int seat, List<FanItem> fans)
        {
            if (!_roundActive || _match == null) return;
            _lastWinner = seat;
            _lastSelfDraw = false;
            _lastFans = fans;
            if (toast) toast.Show(SeatNames[seat] + " 胡牌！", 1.4f);
            if (audio) audio.Play("hu");
            if (huVfx) huVfx.Play();
            int total = FanCalculator.TotalFan(fans);
            _match.SettleHu(seat, total);
        }

        void OnSettled()
        {
            if (!_roundActive) return;
            if (discardButton) discardButton.interactable = false;
            StartResultPending(0.62f);
        }

        void StartResultPending(float delay)
        {
            if (_resultShown || _resultPending) return;
            _resultPending = true;
            StartCoroutine(ResultFlow(delay));
        }

        IEnumerator ResultFlow(float delay)
        {
            yield return new WaitForSeconds(delay);
            _resultPending = false;
            ShowResult();
        }

        void ShowResult()
        {
            if (_resultShown || _match == null) return;
            _resultShown = true;
            _roundActive = false;
            if (claimBar) claimBar.Hide(true);
            if (discardButton) discardButton.interactable = false;
            if (handView) handView.gameObject.SetActive(false);
            if (wallText) wallText.text = "余牌 " + _match.WallRemaining;
            if (turnText) turnText.text = "本局结束";

            string title;
            string subtitle;
            string fansText = "";
            if (_lastWinner >= 0)
            {
                title = _lastSelfDraw ? "自  摸" : "胡  牌";
                subtitle = SeatNames[_lastWinner] + (_lastSelfDraw ? " 自摸" : " 点炮胡");
                int totalFan = _lastFans != null ? FanCalculator.TotalFan(_lastFans) : 0;
                if (_lastFans != null && _lastFans.Count > 0)
                {
                    for (int i = 0; i < _lastFans.Count; i++)
                        fansText += _lastFans[i].Name + "   +" + _lastFans[i].Fan + "\n";
                }
                else fansText = "平胡\n";
                fansText += "\n合计  " + totalFan + " 番";
            }
            else
            {
                title = "流  局";
                subtitle = "牌墙已摸完，本局无人胡牌";
                fansText = "牌墙余 0\n\n下一局重新开始";
            }

            string scores = "";
            for (int i = 0; i < 4; i++)
            {
                int sc = _match.Scores[i];
                string col = sc >= 0 ? "#E8C77A" : "#D96A5A";
                scores += SeatNames[i] + "   <color=" + col + ">" + (sc > 0 ? "+" : "") + sc + "</color>\n";
            }

            if (resultPanel) resultPanel.Show(title, subtitle, fansText, scores, _lastWinner >= 0);
            TTMJStats.Record(_match.Scores[0]);
            if (audio) audio.Play(_lastWinner >= 0 ? "win" : "lose");
        }

        void RestartRound()
        {
            if (_match != null && _match.State == MatchState.Discard && _roundActive)
            {
                // 局中重开允许，直接清台
            }
            if (resultPanel) resultPanel.Hide(true);
            if (lobbyGroup) lobbyGroup.gameObject.SetActive(false);
            StartRound();
        }

        void ShowLobby()
        {
            if (GameSession.UseSceneFlow)
            {
                if (audio) audio.Play("whoosh");
                SceneManager.LoadScene("Lobby");
                return;
            }
            StopAllCoroutines();
            Unsubscribe();
            _roundActive = false;
            _resultShown = false;
            _resultPending = false;
            ClearTable();
            if (discardButton) discardButton.interactable = false;
            if (handView) handView.gameObject.SetActive(false);
            if (resultPanel) resultPanel.Hide(true);
            if (claimBar) claimBar.Hide(true);
            if (rulesRoot) rulesRoot.SetActive(false);
            if (lobbyGroup)
            {
                lobbyGroup.gameObject.SetActive(true);
                lobbyGroup.DOKill();
                lobbyGroup.alpha = 1f;
            }
            if (startButton) startButton.interactable = true;
            if (turnText) turnText.text = "点击「开始游戏」";
            if (wallText) wallText.text = "余牌 136";
            if (timerFill) timerFill.fillAmount = 1f;
            RefreshOpponents(false);
        }

        void ShowLobbyImmediate()
        {
            if (lobbyGroup)
            {
                lobbyGroup.gameObject.SetActive(true);
                lobbyGroup.alpha = 1f;
            }
            if (resultPanel) resultPanel.Hide(true);
            if (claimBar) claimBar.Hide(true);
            if (handView) handView.gameObject.SetActive(false);
            if (rulesRoot) rulesRoot.SetActive(false);
            if (startButton) startButton.interactable = true;
        }

        void ShowRules()
        {
            if (rulesRoot) rulesRoot.SetActive(true);
            if (audio) audio.Play("click");
        }

        void HideRules()
        {
            if (rulesRoot) rulesRoot.SetActive(false);
            if (audio) audio.Play("click");
        }

        // 听牌提示：只读取当前手牌，不改变对局状态
        void ShowTing()
        {
            if (_match == null || _match.Hands[0] == null || !_roundActive) return;
            var outs = TingCalculator.GetTing(_match.Hands[0].Counts, _rule.SevenPairsAllowed);
            if (outs.Count == 0)
            {
                if (toast) toast.Show("当前未听牌", 1.4f);
                return;
            }
            var names = new List<string>(outs.Count);
            for (int i = 0; i < outs.Count; i++)
                names.Add(new MahjongTile((byte)outs[i]).Display);
            if (toast) toast.Show("听：" + string.Join(" ", names.ToArray()), 2.2f);
        }

        // 分享入口先保留，等接入抖音侧边栏/录屏能力再替换
        void ShareResult()
        {
            if (toast) toast.Show("演示版分享入口，后续接入抖音侧边栏", 1.8f);
        }

        // =====================================================================
        // 视图刷新
        // =====================================================================
        void RefreshOpponents(bool deal)
        {
            if (_match == null) return;
            for (int s = 1; s < 4; s++)
            {
                if (!opponentHands[s]) continue;
                opponentHands[s].SetCount(_match.Hands[s].Total);
                if (deal) opponentHands[s].PlayDeal(0.08f);
            }
        }

        void RefreshSeats()
        {
            if (_match == null) return;
            for (int s = 0; s < 4; s++)
            {
                if (!seats[s]) continue;
                var hand = _match.Hands[s];
                string ding = hand.HasDingque ? "缺" + SuitName(hand.MissSuit) : "未定缺";
                string meldTag = hand.Melds.Count > 0 ? " · 露" + hand.Melds.Count : "";
                seats[s].SetStatus(hand.Total + " 张 · " + ding + meldTag);
                seats[s].SetScore(_match.Scores[s], false);
                seats[s].SetDealer(s == _match.DealerSeat);
                seats[s].SetTurn(_match.State == MatchState.Discard && _match.CurrentSeat == s);
            }
        }

        void RefreshMelds()
        {
            if (_match == null) return;
            for (int s = 0; s < 4; s++)
            {
                var melds = _match.Hands[s].Melds;
                int totalTiles = 0;
                for (int m = 0; m < melds.Count; m++) totalTiles += melds[m].Ids.Length;
                int sig = melds.Count * 1000 + totalTiles;

                // 对手副露只显示在座位状态中（“露N”），桌面只保留自己的副露，避免多组牌列挤压牌河。
                if (s != 0)
                {
                    if (_meldViews[s].Count > 0)
                    {
                        for (int i = 0; i < _meldViews[s].Count; i++)
                            if (_meldViews[s][i]) Destroy(_meldViews[s][i].gameObject);
                        _meldViews[s].Clear();
                    }
                    _meldSig[s] = sig;
                    continue;
                }

                if (melds.Count == 0)
                {
                    if (_meldViews[s].Count > 0)
                    {
                        for (int i = 0; i < _meldViews[s].Count; i++)
                            if (_meldViews[s][i]) Destroy(_meldViews[s][i].gameObject);
                        _meldViews[s].Clear();
                    }
                    _meldSig[s] = 0;
                    continue;
                }
                if (sig == _meldSig[s] && _meldViews[s].Count > 0) continue;
                _meldSig[s] = sig;

                for (int i = 0; i < _meldViews[s].Count; i++)
                    if (_meldViews[s][i]) Destroy(_meldViews[s][i].gameObject);
                _meldViews[s].Clear();

                if (!meldRoots[s] || !riverTilePrefab) continue;

                for (int m = 0; m < melds.Count; m++)
                {
                    // 副露按 2×2 分组排布，避免多家多组副露时牌列冲出台面。
                    int groupRow = m / 2;
                    int groupCol = m % 2;
                    for (int k = 0; k < melds[m].Ids.Length; k++)
                    {
                        var view = Instantiate(riverTilePrefab, meldRoots[s]);
                        view.Bind(melds[m].Ids[k], tileLibrary, true);
                        view.SetInteractable(false);
                        var rt = view.Rect;
                        rt.sizeDelta = new Vector2(42f, 58f);
                        rt.localScale = Vector3.one * 0.52f;
                        rt.localRotation = Quaternion.identity;
                        rt.anchoredPosition = new Vector2(-96f + groupCol * 150f + k * 44f, 34f - groupRow * 62f);
                        _meldViews[s].Add(view);
                    }
                }
            }
        }

        void UpdateHud()
        {
            if (_match == null) return;
            if (wallText) wallText.text = "余牌 " + _match.WallRemaining;
            if (roundText) roundText.text = "第 " + _roundNo + " 局";
            if (modeText) modeText.text = _modeTitle + " · 单机 1v3";
            if (autoText) autoText.text = _autoPlayer ? "托管：开" : "托管：关";

            float limit = _match.State == MatchState.Claim ? _rule.ClaimSeconds : _rule.DiscardSeconds;
            float left = Mathf.Max(0f, limit - _match.Timer);
            if (timerFill)
            {
                timerFill.fillAmount = Mathf.Clamp01(left / Mathf.Max(0.01f, limit));
                timerFill.color = Color.Lerp(new Color(0.88f, 0.30f, 0.26f), new Color(0.88f, 0.72f, 0.34f),
                    Mathf.Clamp01(left / Mathf.Max(0.01f, limit)));
            }

            if (!turnText) return;
            if (_match.State == MatchState.Discard)
            {
                if (_match.CurrentSeat == 0)
                {
                    if (_autoPlayer) turnText.text = "托管出牌…";
                    else turnText.text = "轮到你出牌   " + Mathf.CeilToInt(left) + "s";
                    turnText.color = left <= 5f ? new Color(0.96f, 0.46f, 0.36f) : new Color(0.88f, 0.74f, 0.38f);
                }
                else
                {
                    turnText.text = SeatNames[_match.CurrentSeat] + " 思考中…";
                    turnText.color = new Color(0.62f, 0.70f, 0.66f);
                }
            }
            else if (_match.State == MatchState.Claim)
            {
                turnText.text = "等待鸣牌判定…";
                turnText.color = new Color(0.88f, 0.74f, 0.38f);
            }
            else if (_match.State == MatchState.Dingque)
            {
                turnText.text = "自动定缺中…";
                turnText.color = new Color(0.62f, 0.70f, 0.66f);
            }
            else if (_match.State == MatchState.Settle)
            {
                turnText.text = "本局结束";
                turnText.color = new Color(0.88f, 0.74f, 0.38f);
            }
        }

        // =====================================================================
        // 输入
        // =====================================================================
        void OnHandTileClicked(TileView tile)
        {
            if (_match == null || _match.State != MatchState.Discard || _match.CurrentSeat != 0 || _autoPlayer) return;
            if (handView) handView.Select(tile);
            if (audio) audio.Play("tap", 0.8f);
        }

        void TryDiscardSelected()
        {
            if (_match == null || _match.State != MatchState.Discard || _match.CurrentSeat != 0) return;
            if (_autoPlayer) { if (toast) toast.Show("托管中，AI 正在出牌", 1f); return; }
            int id = handView ? handView.SelectedTileId : -1;
            if (id < 0) { if (toast) toast.Show("先点一张牌", 0.8f); return; }
            if (_match.Discard(0, id))
            {
                if (handView) handView.ClearSelection();
                if (discardButton) discardButton.interactable = false;
            }
        }

        void ToggleAuto()
        {
            _autoPlayer = !_autoPlayer;
            if (autoText) autoText.text = _autoPlayer ? "托管：开" : "托管：关";
            if (toast) toast.Show(_autoPlayer ? "托管已开启" : "托管已关闭", 1.1f);
            if (_autoPlayer && _match != null && _match.State == MatchState.Discard && _match.CurrentSeat == 0)
            {
                if (_aiCo != null) StopCoroutine(_aiCo);
                _aiCo = StartCoroutine(AIDiscardFlow(0, 0.3f));
            }
        }
    }
}
