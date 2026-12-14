// MatchController.cs —— 状态机与 UI 的胶水层（示例实现，直接可跑单机）
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TTMJ.Core;
using TTMJ.Config;
using TTMJ.Net;
using TTMJ.Services;

namespace TTMJ.View
{
    public class MatchController : MonoBehaviour
    {
        [Header("配置")]
        public RuleSetAsset ruleAsset;
        public TileSpriteLibrary tiles;
        public HandView handView;

        [Header("牌河锚点：0 自己 / 1 右 / 2 对 / 3 左")]
        public Transform[] riverAnchors = new Transform[4];

        MahjongMatch _match;
        ITransport _transport;
        int _mySeat = 0;
        bool _running;

        void Start()
        {
            _match = new MahjongMatch();
            _match.TileDrawn += OnDrawn;
            _match.TileDiscarded += OnDiscard;
            _match.StateChanged += OnStateChanged;
            _match.HuDeclared += OnHu;
            _match.Settled += OnSettled;

            _transport = new LocalTransport(_match);
            _transport.Connect("local", "dev", 0);

            _match.Start(ruleAsset.ToConfig(), Random.Range(1, int.MaxValue), 0);
            _running = true;
        }

        void OnDestroy()
        {
            _match.TileDrawn -= OnDrawn;
            _match.TileDiscarded -= OnDiscard;
            _match.StateChanged -= OnStateChanged;
            _match.HuDeclared -= OnHu;
            _match.Settled -= OnSettled;
            _transport.Close();
        }

        void Update()
        {
            if (!_running) return;
            _match.Tick(Time.deltaTime);

            if (_match.State == MatchState.Discard && _match.CurrentSeat == _mySeat
                && handView.SelectedTileId >= 0 && Input.GetKeyDown(KeyCode.Space))
            {
                DoDiscard(handView.SelectedTileId);
            }
        }

        public void DoDiscard(int tileId)
        {
            _transport.Send(new NetCommand { Op = OpCode.Discard, Seat = _mySeat, TileId = tileId });
            handView.ClearSelection();
        }

        void OnStateChanged(MatchState from, MatchState to)
        {
            if (to == MatchState.Dingque) _match.AutoDingque();   // 示例：自动定缺
            if (to == MatchState.Settle) _running = false;
        }

        void OnDrawn(int seat, int tileId)
        {
            if (seat != _mySeat) return;
            handView.Render(_match.Hands[seat].TileIds, tileId);
            if (AudioService.I) AudioService.I.Play("draw");
        }

        void OnDiscard(int seat, int tileId)
        {
            if (seat == _mySeat) handView.Render(_match.Hands[seat].TileIds);
            if (riverAnchors == null || seat >= riverAnchors.Length || !riverAnchors[seat]) return;

            int index = _match.Rivers[seat].Count - 1;
            var go = new GameObject("river_" + tileId);
            go.transform.SetParent(riverAnchors[seat], false);
            var img = go.AddComponent<Image>();
            img.sprite = tiles.FaceOf(tileId / 4);
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.sizeDelta = new Vector2(52, 72);
            rt.anchoredPosition = new Vector2((index % 8) * 56 - 196, (index / 8) * -76);
            if (AudioService.I) AudioService.I.Play("discard");
        }

        void OnHu(int seat, List<FanItem> fans)
        {
            int total = FanCalculator.TotalFan(fans);
            _match.SettleHu(seat, total);
        }

        void OnSettled()
        {
            Debug.Log($"[TTMJ] 结算 {_match.Scores[0]}/{_match.Scores[1]}/{_match.Scores[2]}/{_match.Scores[3]}");
        }
    }
}

