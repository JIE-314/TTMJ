// TTMJMvpBuilder.cs —— 生成横屏 MVP 启动页 / 大厅，并提供 Windows 构建入口
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TTMJ.View;

namespace TTMJ.Editor
{
    public static class TTMJMvpBuilder
    {
        const string ScenesDir = "Assets/Scenes";
        const string SplashPath = ScenesDir + "/Splash.unity";
        const string LobbyPath = ScenesDir + "/Lobby.unity";
        const string MainPath = ScenesDir + "/Main.unity";

        [MenuItem("TTMJ/MVP/重建横屏启动页与大厅", priority = 30)]
        public static void BuildScenesMenu()
        {
            BuildScenes();
        }

        public static void BuildScenesBatch()
        {
            BuildScenes();
        }

        static void BuildScenes()
        {
            PlayerSettings.productName = GameBrand.Name;
            PlayerSettings.companyName = GameBrand.Studio;
            PlayerSettings.bundleVersion = GameBrand.Version;
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = false;
            PlayerSettings.runInBackground = true;

            BuildSplashScene();
            BuildLobbyScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(SplashPath, true),
                new EditorBuildSettingsScene(LobbyPath, true),
                new EditorBuildSettingsScene(MainPath, true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TTMJ] MVP 横屏启动页与大厅已生成");
        }

        static void BuildSplashScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildCamera(new Color(0.008f, 0.028f, 0.020f, 1f));
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGo = new GameObject("Canvas_Splash", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var skin = AssetDatabase.LoadAssetAtPath<GameSkin>("Assets/Mahjong/Resources/GameSkin.asset");
            var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Mahjong/Fonts/SimHei.ttf");
            if (font) MetaUI.Font = font;

            var root = MetaUI.Rect("SplashRoot", canvas.transform, new Vector2(1600, 900), Vector2.zero);
            MetaUI.Full(root);
            var group = root.gameObject.AddComponent<CanvasGroup>();

            var bg = MetaUI.Image("Backdrop", root, new Vector2(1600, 900), Vector2.zero,
                skin && skin.background ? Color.white : new Color(0.012f, 0.04f, 0.028f, 1f),
                skin ? skin.background : null);
            bg.type = UnityEngine.UI.Image.Type.Simple;
            bg.preserveAspect = false;
            var shade = MetaUI.Image("Shade", root, new Vector2(1600, 900), Vector2.zero,
                new Color(0.01f, 0.045f, 0.032f, 0.68f), null);
            shade.type = UnityEngine.UI.Image.Type.Simple;

            MetaUI.Line(root, new Vector2(900, 1), new Vector2(0, -105), new Color(0.88f, 0.74f, 0.46f, 0.42f));
            var logo = MetaUI.Rect("Logo", root, new Vector2(1100, 270), new Vector2(0, 65));
            var title = MetaUI.Label("Title", logo, new Vector2(1100, 130), new Vector2(0, 40),
                GameBrand.Name, 92, new Color(0.92f, 0.79f, 0.52f, 1f), TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;
            MetaUI.Label("Tagline", logo, new Vector2(800, 34), new Vector2(0, -55),
                GameBrand.Tagline, 25, new Color(0.70f, 0.80f, 0.70f, 1f), TextAnchor.MiddleCenter);
            var line = MetaUI.Image("SplashLine", root, new Vector2(760, 2), new Vector2(0, -105),
                new Color(0.88f, 0.74f, 0.46f, 0.55f), MetaUI.LineSprite);
            line.type = UnityEngine.UI.Image.Type.Simple;

            var enter = MetaUI.Button("Enter", root, new Vector2(280, 64), new Vector2(0, -230),
                "入馆", null, 24, true);
            var hint = MetaUI.Label("Hint", root, new Vector2(700, 30), new Vector2(0, -298),
                "点击进入 · 单机 AI 对局 · 无现金奖励", 15, new Color(0.62f, 0.72f, 0.64f, 0.9f));
            MetaUI.Label("Version", root, new Vector2(400, 22), new Vector2(0, -420),
                "v" + GameBrand.Version + " · " + GameBrand.Studio, 12, new Color(0.55f, 0.64f, 0.57f, 0.7f));

            var app = new GameObject("App");
            app.transform.SetParent(canvasGo.transform, false);
            var source = app.AddComponent<AudioSource>();
            source.playOnAwake = false;
            var audio = app.AddComponent<TTMJAudio>();
            audio.source = source;
            var splash = app.AddComponent<SplashController>();
            splash.group = group;
            splash.logo = logo;
            splash.line = line.rectTransform;
            splash.enterButton = enter;
            splash.hint = hint;

            EditorSceneManager.SaveScene(scene, SplashPath);
            Debug.Log("[TTMJ] Splash 已生成: " + SplashPath);
        }

        static void BuildLobbyScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildCamera(new Color(0.008f, 0.028f, 0.020f, 1f));
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGo = new GameObject("Canvas_Mvp", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var app = new GameObject("App");
            app.transform.SetParent(canvasGo.transform, false);
            var source = app.AddComponent<AudioSource>();
            source.playOnAwake = false;
            var audio = app.AddComponent<TTMJAudio>();
            audio.source = source;
            var controller = app.AddComponent<MvpLobbyController>();
            controller.audio = audio;
            controller.skin = AssetDatabase.LoadAssetAtPath<GameSkin>("Assets/Mahjong/Resources/GameSkin.asset");
            controller.uiFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Mahjong/Fonts/SimHei.ttf");
            controller.reference = new Vector2(1600, 900);

            EditorSceneManager.SaveScene(scene, LobbyPath);
            Debug.Log("[TTMJ] Lobby 已生成: " + LobbyPath);
        }

        static void BuildCamera(Color clear)
        {
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = clear;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
        }

        [MenuItem("TTMJ/MVP/构建 Windows x64", priority = 31)]
        public static void BuildWindows()
        {
            BuildScenes();
            string outDir = "Builds/YiqihuPai";
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { SplashPath, LobbyPath, MainPath },
                locationPathName = outDir + "/YiqihuPai.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[TTMJ] MVP Build " + report.summary.result + " size=" + report.summary.totalSize);
        }

        public static void BuildAllBatch()
        {
            BuildWindows();
        }
    }
}
