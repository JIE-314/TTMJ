// SplashController.cs —— 启动页：品牌动画 + 自动进入大厅
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class SplashController : MonoBehaviour
    {
        public CanvasGroup group;
        public RectTransform logo;
        public RectTransform line;
        public Button enterButton;
        public Text hint;
        bool _go;

        void Start()
        {
            if (enterButton) enterButton.onClick.AddListener(Go);
            if (group)
            {
                group.alpha = 0f;
                group.DOFade(1f, 0.55f).SetEase(Ease.OutQuad);
            }
            if (logo)
            {
                var s = logo.localScale;
                logo.localScale = s * 0.86f;
                logo.DOScale(s, 0.7f).SetEase(Ease.OutBack);
            }
            if (line) line.DOScaleX(1f, 1.4f).From(0f).SetEase(Ease.InOutQuad);
            StartCoroutine(AutoGo());
        }

        IEnumerator AutoGo()
        {
            yield return new WaitForSeconds(2.2f);
            if (!_go && hint) hint.DOFade(0.55f, 0.35f);
            yield return new WaitForSeconds(1.2f);
            if (!_go) Go();
        }

        void Update()
        {
            if (!_go && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))) Go();
        }

        void Go()
        {
            if (_go) return;
            _go = true;
            if (enterButton) enterButton.interactable = false;
            if (group) group.DOFade(0f, 0.3f).OnComplete(() => SceneManager.LoadScene("Lobby"));
            else SceneManager.LoadScene("Lobby");
        }
    }
}
