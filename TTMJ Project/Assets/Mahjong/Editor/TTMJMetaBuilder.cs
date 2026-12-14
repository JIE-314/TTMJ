// TTMJMetaBuilder.cs —— 创建一个 900×1600 的竖屏大厅场景，挂载 MetaLobbyController
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TTMJ.View;

namespace TTMJ.Editor
{
    public static class TTMJMetaBuilder
    {
        const string LobbyScenePath = "Assets/Scenes/Lobby.unity";

        [MenuItem("TTMJ/重建立即竖屏大厅")]
        public static void BuildLobbyMenu()
        {
            BuildLobby();
        }

        public static void BuildLobbyBatch()
        {
            BuildLobby();
        }

        static void BuildLobby()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.01f, 0.03f, 0.022f, 1f);
            cam.transform.position = new Vector3(0f, 0f, -10f);
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();

            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGo = new GameObject("Canvas_Meta",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(900, 1600);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            var app = new GameObject("App");
            app.transform.SetParent(canvasGo.transform, false);
            var source = app.AddComponent<AudioSource>();
            source.playOnAwake = false;
            var audio = app.AddComponent<TTMJAudio>();
            audio.source = source;
            var controller = app.AddComponent<MetaLobbyController>();
            controller.audio = audio;
            controller.skin = AssetDatabase.LoadAssetAtPath<GameSkin>("Assets/Mahjong/Resources/GameSkin.asset");
            controller.uiFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Mahjong/Fonts/SimHei.ttf");
            controller.reference = new Vector2(900, 1600);

            PlayerSettings.defaultScreenWidth = 900;
            PlayerSettings.defaultScreenHeight = 1600;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = false;
            PlayerSettings.runInBackground = true;

            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Splash.unity", true),
                new EditorBuildSettingsScene(LobbyScenePath, true),
                new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TTMJ] 竖屏 Meta 大厅已生成: " + LobbyScenePath);
        }
    }
}
