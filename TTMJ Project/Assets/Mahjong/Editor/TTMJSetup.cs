// TTMJSetup.cs —— 一键生成可玩工程资产：贴图导入为 Sprite、牌面图库、皮肤、规则、场景
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TTMJ.View;
using TTMJ.Config;
using TTMJ.Core;

namespace TTMJ.EditorTools
{
    public static class TTMJSetup
    {
        const string ArtTiles = "Assets/Mahjong/Art/Tiles";
        const string ArtUI = "Assets/Mahjong/Art/UI";
        const string ResourcesDir = "Assets/Mahjong/Resources";

        [MenuItem("TTMJ/Setup/Run All (Textures + Assets + Scene)")]
        public static void RunAll()
        {
            ConfigureTextures();
            BuildLibraries();
            BuildScene();
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TTMJ] Setup 完成：贴图 Sprite 化、图库/皮肤/规则资产、Main 场景均已生成");
        }

        [MenuItem("TTMJ/Setup/1. Textures -> Sprite")]
        public static void ConfigureTextures()
        {
            string[] dirs = { ArtTiles, ArtUI };
            int count = 0;
            foreach (var dir in dirs)
            {
                if (!Directory.Exists(dir)) continue;
                foreach (var file in Directory.GetFiles(dir, "*.png"))
                {
                    string path = file.Replace('\\', '/');
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) continue;
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 100;
                    importer.mipmapEnabled = false;
                    importer.alphaIsTransparency = true;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    importer.filterMode = FilterMode.Bilinear;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.maxTextureSize = 2048;
                    importer.SaveAndReimport();
                    count++;
                }
            }
            Debug.Log($"[TTMJ] 已把 {count} 张贴图设为 Sprite");
        }

        [MenuItem("TTMJ/Setup/2b. Force Rebuild Tile Library")]
        public static void ForceRebuildTileLibrary()
        {
            string libPath = ResourcesDir + "/TileSpriteLibrary.asset";
            AssetDatabase.DeleteAsset(libPath);
            var lib = ScriptableObject.CreateInstance<TileSpriteLibrary>();
            AssetDatabase.CreateAsset(lib, libPath);
            FillTileLibrary(lib);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TTMJ] TileSpriteLibrary 已强制重建");
        }

        static void FillTileLibrary(TileSpriteLibrary lib)
        {
            lib.faces = new Sprite[34];
            for (int code = 0; code < 34; code++)
            {
                Sprite sprite = LoadTileSprite(FileNameForCode(code));
                lib.faces[code] = sprite;
                if (sprite == null) Debug.LogWarning($"[TTMJ] 缺少牌面：{FileNameForCode(code)}");
            }
            lib.back = LoadTileSprite("牌背");
            lib.shadow = null;
            EditorUtility.SetDirty(lib);
        }

        [MenuItem("TTMJ/Setup/2. Build Libraries & Rule")]
        public static void BuildLibraries()
        {
            Directory.CreateDirectory(ResourcesDir);

            // ---------- 牌面图库 ----------
            string libPath = ResourcesDir + "/TileSpriteLibrary.asset";
            var lib = AssetDatabase.LoadAssetAtPath<TileSpriteLibrary>(libPath);
            if (lib == null)
            {
                // 首次生成时可能残留一个脚本引用失效的空壳资产，先清掉再建
                if (File.Exists(libPath)) AssetDatabase.DeleteAsset(libPath);
                lib = ScriptableObject.CreateInstance<TileSpriteLibrary>();
                AssetDatabase.CreateAsset(lib, libPath);
            }
            lib.faces = new Sprite[34];
            for (int code = 0; code < 34; code++)
            {
                Sprite sprite = LoadTileSprite(FileNameForCode(code));
                lib.faces[code] = sprite;
                if (sprite == null) Debug.LogWarning($"[TTMJ] 缺少牌面：{FileNameForCode(code)}");
            }
            lib.back = LoadTileSprite("牌背");
            lib.shadow = null;
            EditorUtility.SetDirty(lib);

            // ---------- 皮肤 ----------
            string skinPath = ResourcesDir + "/GameSkin.asset";
            var skin = AssetDatabase.LoadAssetAtPath<GameSkin>(skinPath);
            if (skin == null)
            {
                skin = ScriptableObject.CreateInstance<GameSkin>();
                AssetDatabase.CreateAsset(skin, skinPath);
            }
            skin.background = LoadUISprite("大厅背景");
            skin.tableCloth = LoadUISprite("桌布纹理");
            skin.resultPanel = LoadUISprite("结算底板");
            skin.huEffect = LoadUISprite("胡字特效_透明");
            skin.avatarFrame = LoadUISprite("头像框_透明");
            skin.centerEmblem = LoadUISprite("麻将牌_红中_透明");
            EditorUtility.SetDirty(skin);

            // ---------- 规则 ----------
            string rulePath = ResourcesDir + "/RuleSet_blood.asset";
            var rule = AssetDatabase.LoadAssetAtPath<RuleSetAsset>(rulePath);
            if (rule == null)
            {
                rule = ScriptableObject.CreateInstance<RuleSetAsset>();
                AssetDatabase.CreateAsset(rule, rulePath);
            }
            rule.id = "blood";
            rule.displayName = "血战到底";
            rule.allowChi = false;
            rule.needDingque = true;
            rule.exchangeThree = false;
            rule.laiziCount = 0;
            rule.multiHu = false;
            rule.sevenPairsAllowed = true;
            rule.baseScore = 3000;
            rule.maxMultiplier = 300;
            rule.serviceFeePercent = 5;
            rule.discardSeconds = 25f;
            rule.claimSeconds = 20f;
            EditorUtility.SetDirty(rule);

            AssetDatabase.SaveAssets();
            Debug.Log("[TTMJ] 图库 / 皮肤 / 规则资产已生成到 Assets/Mahjong/Resources");
        }

        static string FileNameForCode(int code)
        {
            if (code < 9) return "万_" + (code + 1);
            if (code < 18) return "筒_" + (code - 9 + 1);
            if (code < 27) return "条_" + (code - 18 + 1);
            string[] honors = { "字_東", "字_南", "字_西", "字_北", "字_中", "字_發", "字_白" };
            return honors[code - 27];
        }

        static Sprite LoadTileSprite(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtTiles}/{name}.png");
        }

        static Sprite LoadUISprite(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtUI}/{name}.png");
        }

        [MenuItem("TTMJ/Setup/3. Build Main Scene")]
        public static void BuildScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.035f, 0.09f, 0.07f, 1f);
            cam.orthographic = true;

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = 0.5f;

            var gameGo = new GameObject("Game", typeof(RectTransform), typeof(MahjongGame));
            gameGo.transform.SetParent(canvasGo.transform, false);
            var rt = gameGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            const string scenePath = "Assets/Scenes/Main.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            Debug.Log("[TTMJ] 场景已生成：" + scenePath);
        }

        [MenuItem("TTMJ/Setup/4. Player Settings (Landscape 1600x900)")]
        public static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "TTMJ";
            PlayerSettings.productName = "一起胡牌";
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            Debug.Log("[TTMJ] PlayerSettings：1600x900 横屏窗口");
        }

        [MenuItem("TTMJ/Test/Run 200 AI Simulations")]
        public static void RunSimulations()
        {
            var summary = MahjongSimulator.RunMany(200, 20261119);
            Debug.Log("[TTMJ][TEST] " + summary.Text());
            if (summary.Errors > 0) Debug.LogError("[TTMJ][TEST] 模拟存在异常\n" + summary.Text());
        }

        [MenuItem("TTMJ/Test/Run 20 AI Simulations")]
        public static void RunSimulationsQuick()
        {
            var summary = MahjongSimulator.RunMany(20, 777);
            Debug.Log("[TTMJ][TEST] " + summary.Text());
            if (summary.Errors > 0) Debug.LogError("[TTMJ][TEST] 模拟存在异常\n" + summary.Text());
        }
    }
}
#endif
