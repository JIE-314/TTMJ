// PlatformSdk.cs —— 渠道适配：抖音小游戏 / 其余渠道 / 编辑器
// 抖音侧只做「激励视频 + 分享 + 埋点 + 存档 + 震动」，全部走回调，业务层不感知平台

using System;
using System.Collections.Generic;
using UnityEngine;

namespace TTMJ.Services
{
    public class PlatformSdk : MonoBehaviour
    {
        public static PlatformSdk I { get; private set; }

        public bool IsDouyin { get; private set; }
        public string Channel { get; private set; } = "editor";
        public string UserId { get; private set; } = "local";

        void Awake()
        {
            I = this;
            Init();
        }

        public void Init()
        {
#if UNITY_WEBGL && DOUYIN_MINI
            IsDouyin = true;
            Channel = "douyin";
            TT.InitSDK(OnSdkReady);
#else
            IsDouyin = false;
            Channel = Application.isEditor ? "editor" : "android";
#endif
        }

#if UNITY_WEBGL && DOUYIN_MINI
        void OnSdkReady(int code, string msg)
        {
            Debug.Log("[TTMJ] TT SDK init: " + code + " " + msg);
        }
#endif

        /// <summary>激励视频：posId 由投放后台配置，cb(true) 表示完整播放</summary>
        public void ShowRewardVideo(string posId, Action<bool> cb)
        {
#if UNITY_WEBGL && DOUYIN_MINI
            var ad = TT.CreateRewardedVideoAd(new TT.CreateRewardedVideoAdOption
            {
                adUnitId = posId,
                multiton = true
            });
            ad.OnClose((res) =>
            {
                bool ok = res != null && res.isEnded;
                cb?.Invoke(ok);
            });
            ad.Show();
#else
            Debug.Log("[TTMJ] 模拟激励视频 " + posId);
            cb?.Invoke(true);
#endif
        }

        public void Share(string title, string desc, Action<bool> cb = null)
        {
#if UNITY_WEBGL && DOUYIN_MINI
            TT.ShareAppMessage(new TT.ShareAppMessageOption
            {
                title = title,
                desc = desc,
                channel = "video",
                success = () => cb?.Invoke(true),
                fail = () => cb?.Invoke(false)
            });
#else
            Debug.Log("[TTMJ] 模拟分享： " + title);
            cb?.Invoke(true);
#endif
        }

        public void Vibrate(long ms = 15)
        {
#if UNITY_WEBGL && DOUYIN_MINI
            TT.VibrateShort(new TT.VibrateShortOption());
#else
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
#endif
        }

        public void Report(string eventName, Dictionary<string, string> kv = null)
        {
            var sb = eventName;
            if (kv != null)
                foreach (var p in kv) sb += " " + p.Key + "=" + p.Value;
            Debug.Log("[TTMJ][Track] " + sb);
        }

        public void Save(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }

        public int Load(string key, int def = 0) => PlayerPrefs.GetInt(key, def);

        public string LoadString(string key, string def = "") => PlayerPrefs.GetString(key, def);
    }
}
