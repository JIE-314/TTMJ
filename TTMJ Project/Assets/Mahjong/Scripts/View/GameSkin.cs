// GameSkin.cs —— 界面皮肤：大厅背景、桌布、结算底板等（由编辑器脚本生成 Resources 资产）
using UnityEngine;

namespace TTMJ.View
{
    [CreateAssetMenu(fileName = "GameSkin", menuName = "TTMJ/GameSkin 界面皮肤")]
    public class GameSkin : ScriptableObject
    {
        public Sprite background;
        public Sprite tableCloth;
        public Sprite resultPanel;
        public Sprite huEffect;
        public Sprite avatarFrame;
        public Sprite centerEmblem;
    }
}
