// TileSpriteLibrary.cs —— 34 张牌面 + 牌背图库（放在独立文件，保证 ScriptableObject 资产能正确序列化）
using UnityEngine;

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
}
