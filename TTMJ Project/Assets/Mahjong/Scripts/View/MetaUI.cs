// MetaUI.cs —— 竖屏原型页面用的轻量 UGUI 构件工厂
using System;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public static class MetaUI
    {
        public static readonly Color Gold = new Color(0.98f, 0.83f, 0.45f, 1f);
        public static readonly Color GoldSoft = new Color(0.94f, 0.75f, 0.36f, 1f);
        public static readonly Color Jade = new Color(0.07f, 0.22f, 0.17f, 1f);
        public static readonly Color JadeLight = new Color(0.13f, 0.34f, 0.26f, 1f);
        public static readonly Color PanelColor = new Color(0.035f, 0.10f, 0.08f, 0.90f);
        public static readonly Color PanelSoft = new Color(0.06f, 0.15f, 0.12f, 0.82f);
        public static readonly Color Cream = new Color(0.94f, 0.91f, 0.79f, 1f);
        public static readonly Color Hint = new Color(0.62f, 0.72f, 0.64f, 1f);
        public static readonly Color Red = new Color(0.82f, 0.24f, 0.18f, 1f);
        public static readonly Color Green = new Color(0.30f, 0.72f, 0.44f, 1f);

        static Font _font;
        static Sprite _rounded;
        static Sprite _circle;
        static Sprite _line;

        public static Font Font
        {
            get
            {
                if (_font) return _font;
                _font = Resources.Load<Font>("SimHei");
                if (!_font) _font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (!_font) _font = Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 24);
                return _font;
            }
            set { _font = value; }
        }

        public static Sprite Rounded
        {
            get
            {
                if (_rounded) return _rounded;
                _rounded = MakeRoundedSprite(64, 16, 18);
                return _rounded;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (_circle) return _circle;
                _circle = MakeCircleSprite(64);
                return _circle;
            }
        }

        public static Sprite LineSprite
        {
            get
            {
                if (_line) return _line;
                _line = MakeSolidSprite(4, 4);
                return _line;
            }
        }

        static Sprite MakeSolidSprite(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var cols = new Color[w * h];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            tex.SetPixels(cols); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        static Sprite MakeRoundedSprite(int size, int radius, int border)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var cols = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = 0f, dy = 0f;
                    if (x < radius) dx = radius - x - 0.5f;
                    else if (x >= size - radius) dx = x - (size - radius) + 0.5f;
                    if (y < radius) dy = radius - y - 0.5f;
                    else if (y >= size - radius) dy = y - (size - radius) + 0.5f;
                    float a = 1f;
                    if (dx > 0f || dy > 0f) a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) / radius);
                    cols[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(cols); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f,
                0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }

        static Sprite MakeCircleSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var cols = new Color[size * size];
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(c - d + 1f);
                    cols[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            tex.SetPixels(cols); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            return rt;
        }

        public static void Full(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static void Place(RectTransform rt, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        public static Image Image(string name, Transform parent, Vector2 size, Vector2 pos, Color color, Sprite sprite = null)
        {
            var rt = Rect(name, parent, size, pos);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sprite ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            if (sprite == Rounded) img.pixelsPerUnitMultiplier = 1f;
            img.raycastTarget = false;
            return img;
        }

        public static Image Panel(string name, Transform parent, Vector2 size, Vector2 pos,
            Color? color = null, bool raycast = false)
        {
            var img = Image(name, parent, size, pos, color ?? PanelColor, Rounded);
            img.raycastTarget = raycast;
            return img;
        }

        public static Image CircleImage(string name, Transform parent, Vector2 size, Vector2 pos, Color color)
        {
            var img = Image(name, parent, size, pos, color, Circle);
            img.type = UnityEngine.UI.Image.Type.Simple;
            return img;
        }

        public static Text Label(string name, Transform parent, Vector2 size, Vector2 pos, string text,
            int fontSize = 26, Color? color = null, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var rt = Rect(name, parent, size, pos);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = fontSize;
            t.color = color ?? Cream;
            t.alignment = anchor;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Text LabelIn(Transform parent, string name, Vector2 size, Vector2 pos, string text,
            int fontSize = 26, Color? color = null, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            return Label(name, parent, size, pos, text, fontSize, color, anchor);
        }

        public static Button Button(string name, Transform parent, Vector2 size, Vector2 pos, string label,
            Action onClick, int fontSize = 24, bool gold = false, Color? bg = null)
        {
            var rt = Rect(name, parent, size, pos);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Rounded;
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f;
            img.color = bg ?? (gold ? Gold : new Color(0.10f, 0.25f, 0.19f, 0.96f));
            img.raycastTarget = true;
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = gold ? new Color(1f, 0.96f, 0.82f) : new Color(0.78f, 0.92f, 0.80f);
            colors.pressedColor = new Color(0.72f, 0.62f, 0.36f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.35f, 0.40f, 0.36f, 0.7f);
            colors.fadeDuration = 0.08f;
            btn.colors = colors;
            var nav = btn.navigation; nav.mode = Navigation.Mode.None; btn.navigation = nav;
            rt.gameObject.AddComponent<UIButtonFX>();
            if (!string.IsNullOrEmpty(label))
            {
                var txt = Label("Label", rt, new Vector2(size.x - 12, size.y), Vector2.zero, label,
                    fontSize, gold ? new Color(0.10f, 0.16f, 0.12f) : Cream);
                txt.fontStyle = FontStyle.Bold;
                txt.raycastTarget = false;
            }
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        public static Button IconButton(string name, Transform parent, Vector2 size, Vector2 pos, string icon, Action onClick, int fontSize = 26)
        {
            return Button(name, parent, size, pos, icon, onClick, fontSize, false, new Color(0.08f, 0.20f, 0.16f, 0.92f));
        }

        public static void Line(Transform parent, Vector2 size, Vector2 pos, Color? color = null)
        {
            var img = Image("Line", parent, size, pos, color ?? new Color(0.98f, 0.83f, 0.45f, 0.45f), LineSprite);
            img.type = UnityEngine.UI.Image.Type.Simple;
        }

        public static void Border(Transform parent, Vector2 size, Vector2 pos, float thickness = 2f,
            Color? color = null)
        {
            Color c = color ?? new Color(0.98f, 0.83f, 0.45f, 0.45f);
            Image("BorderTop", parent, new Vector2(size.x, thickness), pos + new Vector2(0, size.y * 0.5f), c, LineSprite);
            Image("BorderBottom", parent, new Vector2(size.x, thickness), pos - new Vector2(0, size.y * 0.5f), c, LineSprite);
            Image("BorderLeft", parent, new Vector2(thickness, size.y), pos + new Vector2(-size.x * 0.5f, 0), c, LineSprite);
            Image("BorderRight", parent, new Vector2(thickness, size.y), pos + new Vector2(size.x * 0.5f, 0), c, LineSprite);
        }

        public static Image Bar(Transform parent, Vector2 size, Vector2 pos, float fill, Color? fillColor = null,
            Color? bgColor = null)
        {
            var bg = Image("BarBg", parent, size, pos, bgColor ?? new Color(0.02f, 0.06f, 0.05f, 0.85f), Rounded);
            var bar = Image("BarFill", parent, size, pos, fillColor ?? Gold, Rounded);
            bar.type = UnityEngine.UI.Image.Type.Filled;
            bar.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            bar.fillOrigin = 0;
            bar.fillAmount = Mathf.Clamp01(fill);
            return bar;
        }

        public static ScrollRect Scroll(string name, Transform parent, Vector2 size, Vector2 pos, out RectTransform content)
        {
            var root = Rect(name, parent, size, pos);
            var viewport = Rect("Viewport", root, size, Vector2.zero);
            var mask = viewport.gameObject.AddComponent<Image>();
            mask.color = new Color(1f, 1f, 1f, 0.002f);
            mask.raycastTarget = true;
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            content = Rect("Content", viewport, new Vector2(size.x, size.y), new Vector2(0, 0));
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0, size.y);
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 2f;
            scroll.viewport = viewport;
            scroll.content = content;
            return scroll;
        }

        public static void Clear(Transform t)
        {
            if (!t) return;
            for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(t.GetChild(i).gameObject);
        }

        public static void AddToVertical(Transform content, RectTransform row, float height, float spacing = 10f)
        {
            var le = row.gameObject.GetComponent<LayoutElement>();
            if (!le) le = row.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.preferredWidth = 820;
            var v = content.GetComponent<VerticalLayoutGroup>();
            if (!v) v = content.gameObject.AddComponent<VerticalLayoutGroup>();
            v.childAlignment = TextAnchor.UpperCenter;
            v.spacing = spacing;
            v.padding = new RectOffset(10, 10, 10, 24);
            v.childControlWidth = true;
            v.childControlHeight = false;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            var fitter = content.GetComponent<ContentSizeFitter>();
            if (!fitter) fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        public static string Num(int n)
        {
            return n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }

        public static void Toast(string text, Color? color = null)
        {
            var existing = GameObject.Find("MetaToast");
            if (existing) UnityEngine.Object.Destroy(existing);
            var canvas = UnityEngine.Object.FindObjectOfType<Canvas>();
            if (!canvas) return;
            var root = Rect("MetaToast", canvas.transform, new Vector2(900, 1600), Vector2.zero);
            Full(root);
            var bg = Panel("ToastBg", root, new Vector2(600, 64), new Vector2(0, -420),
                new Color(0.02f, 0.06f, 0.05f, 0.94f), false);
            Label("MetaToastText", root, new Vector2(560, 64), new Vector2(0, -420),
                text, 22, color ?? Cream);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            var d = root.gameObject.AddComponent<DestroyAfter>();
            d.delay = 2.2f;
            var mono = root.gameObject.AddComponent<MetaToastFade>();
            mono.group = group;
        }
    }

    public class DestroyAfter : MonoBehaviour
    {
        public float delay = 2f;
        float _t;
        void Update()
        {
            _t += Time.unscaledDeltaTime;
            if (_t >= delay) Destroy(gameObject);
        }
    }

    public class MetaToastFade : MonoBehaviour
    {
        public CanvasGroup group;
        float _t;
        void Update()
        {
            _t += Time.unscaledDeltaTime;
            if (!group) return;
            group.alpha = _t < 0.18f ? _t / 0.18f : (_t > 1.7f ? Mathf.Clamp01(1f - (_t - 1.7f) / 0.5f) : 1f);
        }
    }
}
