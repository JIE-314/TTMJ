using System;
using System.IO;
using System.Reflection;
using TTSDK.Tool;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEngine;

namespace TTMJ.Editor
{
    /// <summary>
    /// 抖音小游戏（MiniGame / DouYin 子平台）构建入口。
    /// 首次使用需在工程 Packages 下存在 com.bytedance.starksdk。
    /// </summary>
    public static class TTMJBuildDouyin
    {
        const string ProfilePath = "Assets/Settings/Build Profiles/Douyin_TTMJ.asset";
        const string OutputPath = "Builds/Douyin";

        [MenuItem("TTMJ/Douyin/Build MiniGame Package")]
        public static void BuildFromMenu() { Build(true); }

        public static void BuildBatch() { Build(false); }

        static void Build(bool quitAfter)
        {
            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), OutputPath));

            // 让 TTSDK 的抖音子平台实现成为当前激活实现（package 内也有 InitializeOnLoad 注册）。
            MiniGameSubplatformManager.RegisterSubplatform(new DouYinSubplatformInterface());

            // 1) 创建抖音 BuildProfile
            BuildProfile profile = CreateDouyinProfile();
            if (profile == null)
            {
                Debug.LogError("[TTMJ][Douyin] 创建 BuildProfile 失败");
                return;
            }

            // 2) 注入抖音专属设置
            var settings = new DouYinMiniGameSettings(null)
            {
                appId = "",                       // 留空；导入抖音开发者工具时选择自己的小游戏 AppID
                wasmMemorySize = 256,
                needCompress = true,
                isOldBuildFormat = true,
                orientation = 1,                  // 1 = Landscape（当前牌桌为横屏）
                dataLoadType = DataLoadType.Package,
                urlCacheList = new[] { "" },
                dontCacheFileNames = new string[0],
                CDN = "",
                preloadFiles = "",
                preloadDataListUrl = "",
                profiling = false,
                iOSPerformancePlus = false,
                clearStreamingAssets = false,
                enableEmscriptenGlx = false,
                dataFileSubPrefix = ""
            };

            var baseType = typeof(BuildProfile);
            var settingsField = baseType.GetField("m_MiniGameSettings",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (settingsField == null)
            {
                Debug.LogError("[TTMJ][Douyin] 找不到 m_MiniGameSettings");
                return;
            }
            settingsField.SetValue(profile, settings);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            // 3) 写构建路径 / 模块名
            SetPrivate(profile, baseType, "m_BuildPath", OutputPath);
            SetPrivate(profile, baseType, "m_ModuleName", "MiniGame");
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            // 4) 切到 MiniGame + IL2CPP；抖音 SDK 强制要求 IL2CPP
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.MiniGame, ScriptingImplementation.IL2CPP);
            PlayerSettings.MiniGame.memorySize = 256;

            Debug.Log("[TTMJ][Douyin] profile=" + AssetDatabase.GetAssetPath(profile) +
                      " buildTarget=" + profile.buildTarget + " subtarget=" + profile.subtarget +
                      " output=" + OutputPath);

            // 5) 构建：直接走 TTSDK 的抖音子平台实现，避免核心默认实现抢走 profile。
            BuildMiniGameError error = new DouYinSubplatformInterface().Build(profile, BuildOptions.None);
            Debug.Log("[TTMJ][Douyin] BuildMiniGameError=" + error);
            if (error != BuildMiniGameError.Succeeded)
            {
                Debug.LogError("[TTMJ][Douyin] 构建失败: " + error);
                if (quitAfter) EditorApplication.Exit(2);
                return;
            }

            Debug.Log("[TTMJ][Douyin] 构建完成: " + Path.GetFullPath(OutputPath));
            if (quitAfter) EditorApplication.Exit(0);
        }

        static BuildProfile CreateDouyinProfile()
        {
            var baseType = typeof(BuildProfile);
            var create = baseType.GetMethod("CreateInstance",
                BindingFlags.Static | BindingFlags.Public,
                null,
                new[] { typeof(BuildTarget), typeof(MiniGameBuildSubtarget) },
                null);
            if (create == null)
            {
                Debug.LogError("[TTMJ][Douyin] 找不到 BuildProfile.CreateInstance");
                return null;
            }

            var profile = create.Invoke(null, new object[]
            {
                BuildTarget.MiniGame,
                MiniGameBuildSubtarget.DouYin
            }) as BuildProfile;
            if (profile == null) return null;

            var dir = Path.GetDirectoryName(ProfilePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            AssetDatabase.DeleteAsset(ProfilePath);
            AssetDatabase.CreateAsset(profile, ProfilePath);
            AssetDatabase.SaveAssets();
            return profile;
        }

        static void SetPrivate(object target, Type type, string name, object value)
        {
            var f = type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            if (f != null) f.SetValue(target, value);
            else Debug.LogWarning("[TTMJ][Douyin] 字段不存在: " + name);
        }
    }
}
