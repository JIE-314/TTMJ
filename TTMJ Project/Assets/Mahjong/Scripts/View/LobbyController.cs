// LobbyController.cs —— 独立大厅场景：玩法选择、规则、设置、战绩
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class LobbyController : MonoBehaviour
    {
        [Header("玩法卡")]
        public ModeCardView[] cards = new ModeCardView[4];

        [Header("底部按钮")]
        public Button startButton;
        public Button rulesButton;
        public Button settingsButton;

        [Header("弹层")]
        public GameObject rulesRoot;
        public Button closeRulesButton;
        public GameObject settingsRoot;
        public Button closeSettingsButton;

        [Header("设置")]
        public Button musicButton;
        public Button sfxButton;
        public Button fxButton;
        public Button resetStatsButton;
        public Text musicText;
        public Text sfxText;
        public Text fxText;

        [Header("战绩")]
        public Text statsText;

        public TTMJAudio audio;

        string _selected = "blood";

        void Start()
        {
            if (startButton) startButton.onClick.AddListener(BeginGame);
            if (rulesButton) rulesButton.onClick.AddListener(ShowRules);
            if (settingsButton) settingsButton.onClick.AddListener(ShowSettings);
            if (closeRulesButton) closeRulesButton.onClick.AddListener(HideRules);
            if (closeSettingsButton) closeSettingsButton.onClick.AddListener(HideSettings);
            if (musicButton) musicButton.onClick.AddListener(ToggleSound);
            if (sfxButton) sfxButton.onClick.AddListener(ToggleSound);
            if (fxButton) fxButton.onClick.AddListener(ToggleFx);
            if (resetStatsButton) resetStatsButton.onClick.AddListener(ResetStats);

            if (rulesRoot) rulesRoot.SetActive(false);
            if (settingsRoot) settingsRoot.SetActive(false);

            for (int i = 0; i < cards.Length; i++)
            {
                if (!cards[i]) continue;
                cards[i].Clicked += SelectMode;
            }

            _selected = TTMJModeCatalog.SelectedId;
            RefreshCards(false);
            RefreshSettings();
            RefreshStats();
        }

        void SelectMode(string id)
        {
            _selected = id;
            TTMJModeCatalog.SelectedId = id;
            RefreshCards(true);
            if (audio) audio.Play("click");
        }

        void RefreshCards(bool animate)
        {
            for (int i = 0; i < cards.Length; i++)
                if (cards[i]) cards[i].SetSelected(cards[i].modeId == _selected, animate);
        }

        void BeginGame()
        {
            TTMJModeCatalog.SelectedId = _selected;
            GameSession.AutoStart = true;
            GameSession.UseSceneFlow = true;
            if (audio) audio.Play("whoosh");
            if (startButton) startButton.interactable = false;
            SceneManager.LoadScene("Main");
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

        void ShowSettings()
        {
            RefreshSettings();
            if (settingsRoot) settingsRoot.SetActive(true);
            if (audio) audio.Play("click");
        }

        void HideSettings()
        {
            if (settingsRoot) settingsRoot.SetActive(false);
            if (audio) audio.Play("click");
        }

        void ToggleSound()
        {
            bool muted = PlayerPrefs.GetInt("TTMJ.Sound", 1) == 0;
            PlayerPrefs.SetInt("TTMJ.Sound", muted ? 1 : 0);
            PlayerPrefs.Save();
            if (audio) audio.muted = !muted;
            RefreshSettings();
            if (audio) audio.Play("click");
        }

        void ToggleFx()
        {
            bool on = PlayerPrefs.GetInt("TTMJ.Fx", 1) == 1;
            PlayerPrefs.SetInt("TTMJ.Fx", on ? 0 : 1);
            PlayerPrefs.Save();
            UIParticleFx.GlobalEnabled = !on;
            RefreshSettings();
            if (audio) audio.Play("click");
        }

        void RefreshSettings()
        {
            bool soundOn = PlayerPrefs.GetInt("TTMJ.Sound", 1) == 1;
            bool fxOn = PlayerPrefs.GetInt("TTMJ.Fx", 1) == 1;
            if (musicText) musicText.text = soundOn ? "音乐 / 音效：开" : "音乐 / 音效：关";
            if (sfxText) sfxText.text = soundOn ? "操作音效：开" : "操作音效：关";
            if (fxText) fxText.text = fxOn ? "华丽粒子：开" : "华丽粒子：关";
            if (audio) audio.muted = !soundOn;
            UIParticleFx.GlobalEnabled = fxOn;
        }

        void RefreshStats()
        {
            if (!statsText) return;
            statsText.text = string.Format("已对局 {0} 局   ·   最高 {1}\n上一局 {2}",
                TTMJStats.Games, TTMJStats.Best, TTMJStats.Last);
        }

        void ResetStats()
        {
            TTMJStats.Reset();
            RefreshStats();
            if (audio) audio.Play("click");
        }
    }
}
