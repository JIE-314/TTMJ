// BootService.cs —— 启动初始化：DOTween 容量/安全模式、帧率、休眠、对象池预热
using DG.Tweening;
using UnityEngine;

namespace TTMJ.Services
{
    public class BootService : MonoBehaviour
    {
        [Header("DOTween")]
        [Tooltip("true = 每个 Tween 结束后回收复用（省 GC，但延迟一帧回收）")]
        public bool recycleTweens = false;
        [Tooltip("安全模式会在每次回调后检查目标是否被销毁，调试期开，上线关")]
        public bool dotweenSafeMode = false;
        [Tooltip("同时存活的 Tween / Sequence 上限")]
        public int tweenCapacity = 600;
        public int sequenceCapacity = 60;

        [Header("运行")]
        public int targetFrameRate = 60;
        public bool neverSleep = true;

        void Awake()
        {
            DOTween.Init(recycleTweens, dotweenSafeMode, LogBehaviour.ErrorsOnly);
            DOTween.SetTweensCapacity(tweenCapacity, sequenceCapacity);

            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = 0;
            if (neverSleep) Screen.sleepTimeout = SleepTimeout.NeverSleep;

            DontDestroyOnLoad(gameObject);
        }

        void OnDestroy()
        {
            DOTween.KillAll();
        }

        /// <summary>切场景/换局时清干净，避免残留 Tween 操作已销毁对象</summary>
        public void KillAllTweens() => DOTween.KillAll();
    }
}
