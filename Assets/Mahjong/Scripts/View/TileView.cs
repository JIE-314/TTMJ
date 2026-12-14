// TileView.cs —— 单张牌的表现层（UI Image 版；3D 桌面把 Image 换成 MeshRenderer 即可）
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    [CreateAssetMenu(fileName = "TileSpriteLibrary", menuName = "TTMJ/TileSpriteLibrary 牌面图库")]
    public class TileSpriteLibrary : ScriptableObject
    {
        [Tooltip("34 张牌面，索引 = code：0-8 万，9-17 筒，18-26 条，27-33 东南西北中发白")]
        public Sprite[] faces = new Sprite[34];
        public Sprite back;
        public Sprite shadow;

        public Sprite FaceOf(int code)
        {
            if (code < 0 || code >= 34) return null;
            return faces[code];
        }
    }

    public class TileView : MonoBehaviour
    {
        [SerializeField] Image image;
        [SerializeField] RectTransform rect;

        public int TileId { get; private set; } = -1;
        public int Code => TileId / 4;
        public bool FaceUp { get; private set; } = true;

        Vector2 _basePos;
        bool _selected;

        void Awake()
        {
            if (!image) image = GetComponent<Image>();
            if (!rect) rect = GetComponent<RectTransform>();
        }

        public void Bind(int tileId, TileSpriteLibrary lib, bool faceUp = true)
        {
            TileId = tileId;
            FaceUp = faceUp;
            if (image && lib)
                image.sprite = faceUp ? lib.FaceOf(tileId / 4) : lib.back;
        }

        public void SetFaceUp(bool up, TileSpriteLibrary lib)
        {
            FaceUp = up;
            if (image && lib) image.sprite = up ? lib.FaceOf(TileId / 4) : lib.back;
        }

        public void SetBasePosition(Vector2 pos)
        {
            _basePos = pos;
            if (rect) rect.anchoredPosition = pos + (_selected ? new Vector2(0, 22f) : Vector2.zero);
        }

        /// <summary>点选抬起 22px，再次点击放下</summary>
        public bool ToggleSelected()
        {
            _selected = !_selected;
            if (rect) rect.anchoredPosition = _basePos + (_selected ? new Vector2(0, 22f) : Vector2.zero);
            return _selected;
        }

        public void ClearSelection()
        {
            _selected = false;
            if (rect) rect.anchoredPosition = _basePos;
        }

        public bool IsSelected => _selected;
    }
}
