// ModeCardView.cs —— 大厅玩法卡片（预制体实例）
using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class ModeCardView : MonoBehaviour
    {
        public string modeId;
        public Button button;
        public Image frame;
        public Image glow;
        public Image markPlate;
        public Text markText;
        public Text title;
        public Text subtitle;
        public Text tag;
        public Text corner;

        public event Action<string> Clicked;

        void Awake()
        {
            if (button) button.onClick.AddListener(() => { if (Clicked != null) Clicked(modeId); });
        }

        public void Bind(string id, string titleText, string subtitleText, string tagText, string mark, string cornerText)
        {
            modeId = id;
            if (title) title.text = titleText;
            if (subtitle) subtitle.text = subtitleText;
            if (tag) tag.text = tagText;
            if (markText) markText.text = mark;
            if (corner) corner.text = cornerText;
        }

        public void SetSelected(bool selected, bool animate = true)
        {
            if (glow) glow.gameObject.SetActive(selected);
            if (frame)
            {
                frame.color = selected
                    ? new Color(1f, 0.84f, 0.42f, 0.98f)
                    : new Color(0.62f, 0.72f, 0.60f, 0.72f);
            }
            if (markPlate)
                markPlate.color = selected
                    ? new Color(0.98f, 0.80f, 0.36f, 0.98f)
                    : new Color(0.32f, 0.46f, 0.36f, 0.95f);
            if (selected && animate)
            {
                transform.DOKill();
                transform.localScale = Vector3.one;
                transform.DOPunchScale(new Vector3(0.04f, 0.04f, 0f), 0.22f, 6, 0.6f);
            }
        }
    }
}
