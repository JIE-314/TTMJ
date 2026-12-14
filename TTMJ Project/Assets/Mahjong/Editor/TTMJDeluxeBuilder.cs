// TTMJDeluxeBuilder.cs —— 当前工程的一键资产化构建器
// 生成：UI 九宫格图、Tile/Seat/Claim/Result/VFX 预制体、五层 Canvas 的 Main 场景。
// 注意：这是 Editor 构建工具，运行产物是真正的 .prefab / .unity 资产，不是运行时拼 UI。
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TTMJ.Config;
using TTMJ.Services;
using TTMJ.View;

namespace TTMJ.Editor
{
    public static class TTMJDeluxeBuilder
    {
        const string Root = "Assets/Mahjong";
        const string ArtTiles = Root + "/Art/Tiles";
        const string ArtUI = Root + "/Art/UI";
        const string Generated = Root + "/Art/Generated";
        const string Prefabs = Root + "/Prefabs";
        const string Resources = Root + "/Resources";
        const string Scenes = "Assets/Scenes";
        const string ScenePath = Scenes + "/Main.unity";
        const string LobbyScenePath = Scenes + "/Lobby.unity";
        const string SplashScenePath = Scenes + "/Splash.unity";

        static Font _font;

        [MenuItem("TTMJ/Deluxe/Build All (Assets + Prefabs + Scene)", priority = 20)]
        public static void BuildAll()
        {
            EnsureFolders();
            ConfigureArtImports();
            GenerateSprites();
            var lib = BuildLibraryAndRule();
            var assets = BuildPrefabs(lib);
            BuildSplashScene();
            BuildLobbyScene(lib, assets);
            BuildGameScene(lib, assets);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TTMJ] Deluxe build complete: prefabs + Splash / Lobby / Main scenes");
        }

        public static void BuildAllBatch()
        {
            BuildAll();
        }

        [MenuItem("TTMJ/Deluxe/Build Windows x64", priority = 21)]
        public static void BuildWindows()
        {
            string outDir = "Builds";
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            var scenes = new[] { SplashScenePath, LobbyScenePath, ScenePath };
            var opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outDir + "/TTMJ.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[TTMJ] Build " + report.summary.result + " size=" + report.summary.totalSize);
        }

        // =====================================================================
        // 目录 / 导入
        // =====================================================================
        static void EnsureFolders()
        {
            EnsureFolder(Generated);
            EnsureFolder(Prefabs);
            EnsureFolder(Resources);
            EnsureFolder(Scenes);
        }

        static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath)) return;
            string parent = Path.GetDirectoryName(assetPath).Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(assetPath));
        }

        static string Abs(string assetPath)
        {
            return Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length));
        }

        static void ConfigureArtImports()
        {
            ConfigureTextureFolder(ArtTiles, true);
            ConfigureTextureFolder(ArtUI, false);
            AssetDatabase.Refresh();
        }

        static void ConfigureTextureFolder(string folder, bool tile)
        {
            string abs = Abs(folder);
            if (!Directory.Exists(abs)) return;
            string[] files = Directory.GetFiles(abs, "*.png", SearchOption.TopDirectoryOnly);
            for (int i = 0; i < files.Length; i++)
            {
                string assetPath = folder + "/" + Path.GetFileName(files[i]);
                var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (!ti) continue;
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spritePixelsPerUnit = 100f;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.filterMode = FilterMode.Bilinear;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.maxTextureSize = tile ? 512 : 2048;
                ti.textureCompression = tile ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
                ti.spriteBorder = Vector4.zero;
                ti.SaveAndReimport();
            }
        }

        // =====================================================================
        // 生成九宫格 UI 图
        // =====================================================================
        static void GenerateSprites()
        {
            EnsureFolder(Generated);
            WriteRounded("PanelDark", 256, 256, 28f, 3f,
                new Color(0.07f, 0.17f, 0.13f), new Color(0.025f, 0.065f, 0.05f),
                new Color(0.58f, 0.46f, 0.24f), false, new Vector4(44, 44, 44, 44));
            WriteRounded("PanelJade", 256, 256, 28f, 3f,
                new Color(0.11f, 0.28f, 0.21f), new Color(0.025f, 0.09f, 0.065f),
                new Color(0.78f, 0.62f, 0.30f), false, new Vector4(44, 44, 44, 44));
            WriteRounded("ButtonGold", 256, 96, 22f, 3f,
                new Color(0.95f, 0.82f, 0.50f), new Color(0.68f, 0.47f, 0.19f),
                new Color(1f, 0.94f, 0.70f), false, new Vector4(30, 30, 30, 30));
            WriteRounded("ButtonDark", 256, 96, 22f, 2f,
                new Color(0.10f, 0.22f, 0.17f), new Color(0.025f, 0.07f, 0.05f),
                new Color(0.62f, 0.50f, 0.26f), false, new Vector4(30, 30, 30, 30));
            WriteRounded("TileShadow", 128, 176, 9f, 0f,
                new Color(0f, 0f, 0f, 0.42f), new Color(0f, 0f, 0f, 0.42f),
                new Color(0f, 0f, 0f, 0f), true, new Vector4(14, 14, 14, 14));
            WriteRounded("TileFrame", 128, 176, 9f, 8f,
                new Color(0.88f, 0.72f, 0.32f, 0.9f), new Color(0.88f, 0.72f, 0.32f, 0.9f),
                new Color(0.88f, 0.72f, 0.32f, 0.9f), true, new Vector4(16, 16, 16, 16));

            WriteTexture("GlowRing", 256, 256, (x, y) =>
            {
                float nx = (x - 128f) / 128f;
                float ny = (y - 128f) / 128f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float ring = Mathf.Exp(-Mathf.Pow((r - 0.74f) / 0.08f, 2f));
                float halo = Mathf.Clamp01(1f - r) * 0.25f;
                float a = Mathf.Clamp01(ring * 0.9f + halo);
                return new Color(1f, 0.82f, 0.38f, a);
            }, new Vector4(40, 40, 40, 40));

            WriteTexture("ParticleDot", 64, 64, (x, y) =>
            {
                float nx = (x - 32f) / 32f;
                float ny = (y - 32f) / 32f;
                float r = Mathf.Clamp01(Mathf.Sqrt(nx * nx + ny * ny));
                float a = Mathf.Pow(1f - r, 2.2f);
                return new Color(1f, 0.94f, 0.72f, a);
            }, Vector4.zero);

            WriteTexture("ParticleStar", 64, 64, (x, y) =>
            {
                float nx = Mathf.Abs((x - 32f) / 32f);
                float ny = Mathf.Abs((y - 32f) / 32f);
                float d = Mathf.Clamp01(1f - (nx * 1.25f + ny * 1.25f));
                float cross = Mathf.Clamp01(1f - Mathf.Min(nx, ny) * 4f) * 0.35f;
                float a = Mathf.Clamp01(d * d + cross);
                return new Color(1f, 0.88f, 0.55f, a);
            }, Vector4.zero);

            WriteTexture("Vignette", 512, 512, (x, y) =>
            {
                float nx = (x - 256f) / 256f;
                float ny = (y - 256f) / 256f;
                float r = Mathf.Clamp01(Mathf.Sqrt(nx * nx + ny * ny));
                float a = Mathf.Clamp01(Mathf.Pow(Mathf.Max(0f, r - 0.22f) / 0.78f, 2f) * 0.72f);
                return new Color(0f, 0f, 0f, a);
            }, Vector4.zero);

            WriteTexture("AvatarCircle", 128, 128, (x, y) =>
            {
                float nx = (x - 64f) / 64f;
                float ny = (y - 64f) / 64f;
                float r = Mathf.Clamp01(Mathf.Sqrt(nx * nx + ny * ny));
                float a = Mathf.Clamp01(0.5f - (r - 0.46f) * 8f);
                Color c = Color.Lerp(new Color(0.95f, 0.83f, 0.55f), new Color(0.20f, 0.42f, 0.32f), r);
                c.a = a;
                return c;
            }, Vector4.zero);

            WriteTexture("GoldLine", 64, 8, (x, y) =>
            {
                float a = Mathf.Clamp01(1f - Mathf.Abs(y - 4f) / 4f);
                return new Color(0.92f, 0.78f, 0.44f, 0.9f * a);
            }, Vector4.zero);

            AssetDatabase.Refresh();
            ConfigureGenerated("PanelDark", new Vector4(44, 44, 44, 44));
            ConfigureGenerated("PanelJade", new Vector4(44, 44, 44, 44));
            ConfigureGenerated("ButtonGold", new Vector4(30, 30, 30, 30));
            ConfigureGenerated("ButtonDark", new Vector4(30, 30, 30, 30));
            ConfigureGenerated("TileShadow", new Vector4(14, 14, 14, 14));
            ConfigureGenerated("TileFrame", new Vector4(16, 16, 16, 16));
            ConfigureGenerated("GlowRing", new Vector4(40, 40, 40, 40));
            ConfigureGenerated("ParticleDot", Vector4.zero);
            ConfigureGenerated("ParticleStar", Vector4.zero);
            ConfigureGenerated("Vignette", Vector4.zero);
            ConfigureGenerated("AvatarCircle", Vector4.zero);
            ConfigureGenerated("GoldLine", Vector4.zero);
        }

        static void WriteRounded(string name, int w, int h, float radius, float border,
            Color top, Color bottom, Color outline, bool onlyBorder, Vector4 slice)
        {
            WriteTexture(name, w, h, (x, y) =>
            {
                float halfW = w * 0.5f, halfH = h * 0.5f;
                float dx = Mathf.Max(Mathf.Abs(x - halfW) - (halfW - radius), 0f);
                float dy = Mathf.Max(Mathf.Abs(y - halfH) - (halfH - radius), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy) - radius;
                float outer = Mathf.Clamp01(0.5f - d);
                if (outer <= 0.001f) return new Color(0f, 0f, 0f, 0f);

                if (onlyBorder && border > 0f)
                {
                    float band = Mathf.Clamp01(0.5f - Mathf.Abs(d + border * 0.5f) + border * 0.5f);
                    if (d < -border) return new Color(0f, 0f, 0f, 0f);
                    Color c = outline; c.a *= band * outer;
                    return c;
                }

                if (border > 0f && d > -border)
                {
                    Color c = outline; c.a *= outer;
                    return c;
                }

                Color fill = Color.Lerp(bottom, top, 1f - y / (float)h);
                float highlight = Mathf.Clamp01(1f - y / (h * 0.22f)) * 0.045f;
                fill += new Color(highlight, highlight, highlight, 0f);
                fill.a *= outer;
                return fill;
            }, slice);
        }

        static void WriteTexture(string name, int w, int h, Func<int, int, Color> pixel, Vector4 slice)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var cols = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    cols[y * w + x] = pixel(x, y);
            tex.SetPixels32(cols);
            tex.Apply(false, false);
            File.WriteAllBytes(Abs(Generated + "/" + name + ".png"), tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        static void ConfigureGenerated(string name, Vector4 border)
        {
            string path = Generated + "/" + name + ".png";
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!ti) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100f;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 512;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.spriteBorder = border;
            ti.SaveAndReimport();
        }

        static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static Image PrefabImage(string path)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            return go ? go.GetComponentInChildren<Image>(true) : null;
        }

        // =====================================================================
        // 数据资产
        // =====================================================================
        static TileSpriteLibrary BuildLibraryAndRule()
        {
            EnsureFolder(Resources);
            string libPath = Resources + "/TileSpriteLibrary.asset";
            AssetDatabase.DeleteAsset(libPath);

            var lib = ScriptableObject.CreateInstance<TileSpriteLibrary>();
            lib.faces = new Sprite[34];
            for (int i = 1; i <= 9; i++) lib.faces[i - 1] = LoadSprite(ArtTiles + "/万_" + i + ".png");
            for (int i = 1; i <= 9; i++) lib.faces[9 + i - 1] = LoadSprite(ArtTiles + "/筒_" + i + ".png");
            for (int i = 1; i <= 9; i++) lib.faces[18 + i - 1] = LoadSprite(ArtTiles + "/条_" + i + ".png");
            lib.faces[27] = LoadSprite(ArtTiles + "/字_東.png");
            lib.faces[28] = LoadSprite(ArtTiles + "/字_南.png");
            lib.faces[29] = LoadSprite(ArtTiles + "/字_西.png");
            lib.faces[30] = LoadSprite(ArtTiles + "/字_北.png");
            lib.faces[31] = LoadSprite(ArtTiles + "/字_中.png");
            lib.faces[32] = LoadSprite(ArtTiles + "/字_發.png");
            lib.faces[33] = LoadSprite(ArtTiles + "/字_白.png");
            lib.back = LoadSprite(ArtTiles + "/牌背.png");
            lib.shadow = LoadSprite(Generated + "/TileShadow.png");
            AssetDatabase.CreateAsset(lib, libPath);

            string rulePath = Resources + "/RuleSet_blood.asset";
            RuleSetAsset rule = AssetDatabase.LoadAssetAtPath<RuleSetAsset>(rulePath);
            if (!rule)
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
            rule.discardSeconds = 15f;
            rule.claimSeconds = 12f;
            EditorUtility.SetDirty(rule);
            AssetDatabase.SaveAssets();

            EnsureRuleVariant("fast", "极速血战", 5000, 8f, 6f, 300);
            EnsureRuleVariant("practice", "新手练习", 1000, 45f, 30f, 100);
            EnsureRuleVariant("high", "高倍血战", 10000, 15f, 12f, 500);

            return lib;
        }

        static void EnsureRuleVariant(string id, string display, int baseScore, float discard, float claim, int maxMul)
        {
            string path = Resources + "/RuleSet_" + id + ".asset";
            var rule = AssetDatabase.LoadAssetAtPath<RuleSetAsset>(path);
            if (!rule)
            {
                rule = ScriptableObject.CreateInstance<RuleSetAsset>();
                AssetDatabase.CreateAsset(rule, path);
            }
            rule.id = id;
            rule.displayName = display;
            rule.allowChi = false;
            rule.needDingque = true;
            rule.exchangeThree = false;
            rule.laiziCount = 0;
            rule.multiHu = false;
            rule.sevenPairsAllowed = true;
            rule.baseScore = baseScore;
            rule.maxMultiplier = maxMul;
            rule.serviceFeePercent = 5;
            rule.discardSeconds = discard;
            rule.claimSeconds = claim;
            EditorUtility.SetDirty(rule);
        }

        // =====================================================================
        // 预制体
        // =====================================================================
        class PrefabSet
        {
            public GameObject tile;
            public GameObject riverTile;
            public GameObject opponentBack;
            public GameObject opponentHand;
            public GameObject seat;
            public GameObject claimBar;
            public GameObject resultPanel;
            public GameObject toast;
            public GameObject vfxHu;
            public GameObject particle;
            public GameObject buttonGold;
            public GameObject buttonDark;
            public GameObject modeCard;
        }

        static PrefabSet BuildPrefabs(TileSpriteLibrary lib)
        {
            var set = new PrefabSet();
            set.tile = BuildTilePrefab(lib);
            set.riverTile = BuildRiverTilePrefab(lib);
            set.opponentBack = BuildImagePrefab("OpponentBack", new Vector2(42, 58),
                LoadSprite(ArtTiles + "/牌背.png"));
            set.particle = BuildImagePrefab("ParticleQuad", new Vector2(16, 16),
                LoadSprite(Generated + "/ParticleStar.png"));
            set.buttonGold = BuildButtonPrefab("ButtonGold", LoadSprite(Generated + "/ButtonGold.png"),
                new Color(0.10f, 0.17f, 0.13f), 200, 64, 24);
            set.buttonDark = BuildButtonPrefab("ButtonDark", LoadSprite(Generated + "/ButtonDark.png"),
                new Color(0.93f, 0.87f, 0.70f), 200, 64, 24);
            set.seat = BuildSeatPrefab(lib);
            set.opponentHand = BuildOpponentHandPrefab(set.opponentBack, lib);
            set.claimBar = BuildClaimBarPrefab();
            set.toast = BuildToastPrefab();
            set.resultPanel = BuildResultPanelPrefab(set.particle);
            set.vfxHu = BuildVfxPrefab(set.particle);
            set.modeCard = BuildModeCardPrefab();
            return set;
        }

        static GameObject BuildTilePrefab(TileSpriteLibrary lib)
        {
            var root = NewUI("Tile", null, new Vector2(78, 108), Vector2.zero);
            var group = root.AddComponent<CanvasGroup>();
            var shadow = AddImage(root.transform, "Shadow", new Vector2(84, 114), new Vector2(0, -5),
                LoadSprite(Generated + "/TileShadow.png"), new Color(1f, 1f, 1f, 0.9f), Image.Type.Sliced);
            shadow.raycastTarget = false;
            var glow = AddImage(root.transform, "Glow", new Vector2(92, 124), new Vector2(0, 2),
                LoadSprite(Generated + "/GlowRing.png"), new Color(1f, 0.82f, 0.38f, 0f), Image.Type.Sliced);
            glow.raycastTarget = false;
            var face = AddImage(root.transform, "Face", new Vector2(78, 108), Vector2.zero,
                lib.faces[0], Color.white, Image.Type.Simple);
            face.raycastTarget = true;
            var border = AddImage(root.transform, "SelectedBorder", new Vector2(84, 114), Vector2.zero,
                LoadSprite(Generated + "/TileFrame.png"), new Color(1f, 0.82f, 0.38f, 0f), Image.Type.Sliced);
            border.raycastTarget = false;

            var tv = root.AddComponent<TileView>();
            tv.face = face; tv.shadow = shadow; tv.glow = glow; tv.border = border;
            tv.group = group; tv.rect = root.GetComponent<RectTransform>();
            return SavePrefab(root, Prefabs + "/Tile.prefab");
        }

        static GameObject BuildRiverTilePrefab(TileSpriteLibrary lib)
        {
            var root = NewUI("RiverTile", null, new Vector2(52, 72), Vector2.zero);
            var face = AddImage(root.transform, "Face", new Vector2(52, 72), Vector2.zero,
                lib.back, Color.white, Image.Type.Simple);
            face.raycastTarget = false;
            var tv = root.AddComponent<TileView>();
            tv.face = face; tv.rect = root.GetComponent<RectTransform>();
            return SavePrefab(root, Prefabs + "/RiverTile.prefab");
        }

        static GameObject BuildImagePrefab(string name, Vector2 size, Sprite sprite)
        {
            var root = NewUI(name, null, size, Vector2.zero);
            var img = AddImage(root.transform, "Image", size, Vector2.zero, sprite, Color.white, Image.Type.Simple);
            img.raycastTarget = false;
            return SavePrefab(root, Prefabs + "/" + name + ".prefab");
        }

        static GameObject BuildButtonPrefab(string name, Sprite sprite, Color textColor, int w, int h, int fontSize)
        {
            var root = NewUI(name, null, new Vector2(w, h), Vector2.zero);
            var img = AddImage(root.transform, "Bg", new Vector2(w, h), Vector2.zero, sprite, Color.white, Image.Type.Sliced);
            img.raycastTarget = true;
            var btn = root.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = img;
            root.AddComponent<UIButtonFX>();

            var text = AddText(root.transform, "Label", new Vector2(w - 24, h - 10), Vector2.zero,
                "按钮", fontSize, textColor, TextAnchor.MiddleCenter);
            text.fontStyle = FontStyle.Bold;
            return SavePrefab(root, Prefabs + "/" + name + ".prefab");
        }

        static GameObject BuildSeatPrefab(TileSpriteLibrary lib)
        {
            var root = NewUI("Seat", null, new Vector2(280, 88), Vector2.zero);
            var group = root.AddComponent<CanvasGroup>();
            var bg = AddImage(root.transform, "Bg", new Vector2(280, 88), Vector2.zero,
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.9f), Image.Type.Sliced);
            bg.raycastTarget = false;
            var glow = AddImage(root.transform, "TurnGlow", new Vector2(300, 102), Vector2.zero,
                LoadSprite(Generated + "/GlowRing.png"), new Color(1f, 0.82f, 0.38f, 0f), Image.Type.Sliced);
            glow.raycastTarget = false;

            var avatar = AddImage(root.transform, "Avatar", new Vector2(58, 58), new Vector2(-100, 0),
                LoadSprite(Generated + "/AvatarCircle.png"), new Color(0.82f, 0.68f, 0.32f), Image.Type.Simple);
            avatar.raycastTarget = false;
            var frame = AddImage(root.transform, "AvatarFrame", new Vector2(64, 64), new Vector2(-100, 0),
                LoadSprite(ArtUI + "/头像框_透明.png"), new Color(1f, 1f, 1f, 0.9f), Image.Type.Simple);
            frame.raycastTarget = false;
            frame.preserveAspect = true;
            var avatarText = AddText(root.transform, "AvatarText", new Vector2(44, 44), new Vector2(-100, 0),
                "我", 26, new Color(0.07f, 0.12f, 0.09f), TextAnchor.MiddleCenter);
            avatarText.fontStyle = FontStyle.Bold;
            var nameText = AddText(root.transform, "Name", new Vector2(120, 30), new Vector2(-30, 20),
                "我", 22, new Color(0.88f, 0.74f, 0.38f), TextAnchor.MiddleLeft);
            var scoreText = AddText(root.transform, "Score", new Vector2(120, 26), new Vector2(-30, -12),
                "0", 20, new Color(0.72f, 0.78f, 0.74f), TextAnchor.MiddleLeft);
            var statusText = AddText(root.transform, "Status", new Vector2(135, 24), new Vector2(50, -25),
                "13 张 · 未定缺", 13, new Color(0.65f, 0.72f, 0.68f), TextAnchor.MiddleRight);
            var dealer = AddText(root.transform, "Dealer", new Vector2(34, 24), new Vector2(-135, 24),
                "庄", 15, new Color(0.95f, 0.80f, 0.40f), TextAnchor.MiddleCenter);
            dealer.fontStyle = FontStyle.Bold;

            var seat = root.AddComponent<SeatView>();
            seat.panel = bg; seat.glow = glow; seat.avatar = avatar; seat.avatarFrame = frame;
            seat.avatarText = avatarText; seat.nameText = nameText; seat.scoreText = scoreText;
            seat.statusText = statusText; seat.dealerText = dealer; seat.group = group;
            return SavePrefab(root, Prefabs + "/Seat.prefab");
        }

        static GameObject BuildOpponentHandPrefab(GameObject backPrefab, TileSpriteLibrary lib)
        {
            var root = NewUI("OpponentHand", null, new Vector2(600, 70), Vector2.zero);
            var view = root.AddComponent<OpponentHandView>();
            view.backTemplate = backPrefab;
            view.backPrefab = null;
            view.library = lib;
            view.step = 30f;
            view.backSize = new Vector2(44, 60);
            view.capacity = 15;
            return SavePrefab(root, Prefabs + "/OpponentHand.prefab");
        }

        static GameObject BuildClaimBarPrefab()
        {
            var root = NewUI("ClaimBar", null, new Vector2(640, 96), Vector2.zero);
            var group = root.AddComponent<CanvasGroup>();
            var body = AddImage(root.transform, "Body", new Vector2(580, 88), Vector2.zero,
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.94f), Image.Type.Sliced);
            body.raycastTarget = false;

            var peng = BuildSceneButton(root.transform, "Peng", "碰", 96, 48, 22, true);
            var gang = BuildSceneButton(root.transform, "Gang", "杠", 96, 48, 22, true);
            var hu = BuildSceneButton(root.transform, "Hu", "胡", 96, 48, 26, true);
            var pass = BuildSceneButton(root.transform, "Pass", "过", 96, 48, 20, false);

            var view = root.AddComponent<ClaimBarView>();
            view.group = group; view.body = root.GetComponent<RectTransform>();
            view.pengButton = peng.GetComponent<Button>();
            view.gangButton = gang.GetComponent<Button>();
            view.huButton = hu.GetComponent<Button>();
            view.passButton = pass.GetComponent<Button>();
            return SavePrefab(root, Prefabs + "/ClaimBar.prefab");
        }

        static GameObject BuildToastPrefab()
        {
            var root = NewUI("Toast", null, new Vector2(560, 74), Vector2.zero);
            var group = root.AddComponent<CanvasGroup>();
            var body = AddImage(root.transform, "Body", new Vector2(540, 64), Vector2.zero,
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.92f), Image.Type.Sliced);
            body.raycastTarget = false;
            var label = AddText(root.transform, "Label", new Vector2(510, 56), Vector2.zero,
                "", 22, new Color(0.96f, 0.88f, 0.66f), TextAnchor.MiddleCenter);
            var view = root.AddComponent<ToastView>();
            view.group = group; view.label = label; view.body = root.GetComponent<RectTransform>();
            return SavePrefab(root, Prefabs + "/Toast.prefab");
        }

        static GameObject BuildResultPanelPrefab(GameObject particlePrefab)
        {
            var root = NewUI("ResultPanel", null, new Vector2(1600, 900), Vector2.zero);
            FullScreen(root.GetComponent<RectTransform>());
            var group = root.AddComponent<CanvasGroup>();
            var shade = AddImage(root.transform, "Shade", new Vector2(1600, 900), Vector2.zero,
                null, new Color(0.01f, 0.02f, 0.015f, 0.78f), Image.Type.Simple);
            shade.raycastTarget = true;
            var decor = AddImage(root.transform, "Decor", new Vector2(900, 900), Vector2.zero,
                LoadSprite(ArtUI + "/结算底板.png"), new Color(1f, 1f, 1f, 0.16f), Image.Type.Simple);
            decor.raycastTarget = false;
            decor.preserveAspect = true;

            var panel = AddImage(root.transform, "Panel", new Vector2(620, 740), Vector2.zero,
                LoadSprite(Generated + "/PanelJade.png"), new Color(1f, 1f, 1f, 0.97f), Image.Type.Sliced);
            panel.raycastTarget = false;

            var ring = AddImage(panel.transform, "Ring", new Vector2(500, 500), new Vector2(0, 220),
                LoadSprite(Generated + "/GlowRing.png"), new Color(0.98f, 0.80f, 0.36f, 0f), Image.Type.Sliced);
            ring.raycastTarget = false;
            var seal = AddImage(panel.transform, "Seal", new Vector2(250, 250), new Vector2(0, 238),
                LoadSprite(ArtUI + "/胡字特效_透明.png"), Color.white, Image.Type.Simple);
            seal.raycastTarget = false;
            seal.preserveAspect = true;

            var title = AddText(panel.transform, "Title", new Vector2(500, 70), new Vector2(0, 318),
                "胡  牌", 52, new Color(0.98f, 0.84f, 0.44f), TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;
            AddOutline(title, new Color(0.12f, 0.06f, 0.02f, 0.85f), new Vector2(2, -2));
            var subtitle = AddText(panel.transform, "Subtitle", new Vector2(500, 34), new Vector2(0, 92),
                "", 20, new Color(0.72f, 0.82f, 0.74f), TextAnchor.MiddleCenter);
            var fanText = AddText(panel.transform, "Fans", new Vector2(500, 220), new Vector2(0, 18),
                "", 21, new Color(0.94f, 0.88f, 0.72f), TextAnchor.MiddleCenter);
            var scoreText = AddText(panel.transform, "Scores", new Vector2(500, 150), new Vector2(0, -165),
                "", 23, new Color(0.88f, 0.82f, 0.68f), TextAnchor.MiddleCenter);
            var again = BuildSceneButton(panel.transform, "Again", "再来一局", 190, 58, 24, true);
            SetPos(again.GetComponent<RectTransform>(), new Vector2(-120, -300));
            var lobby = BuildSceneButton(panel.transform, "Lobby", "返回大厅", 190, 58, 24, false);
            SetPos(lobby.GetComponent<RectTransform>(), new Vector2(120, -300));

            // 结算按钮命中层：放在 ResultPanel 根节点最后，确保任何缩放/裁切都不会挡住鼠标。
            var againHit = NewUI("AgainHit", root.transform, new Vector2(220, 84), new Vector2(-125, -300));
            var againImg = againHit.AddComponent<Image>();
            againImg.color = new Color(1f, 1f, 1f, 0f);
            againImg.raycastTarget = true;
            var againBtn = againHit.AddComponent<Button>();
            againBtn.transition = Selectable.Transition.None;
            againBtn.targetGraphic = againImg;
            againHit.AddComponent<UIButtonFX>();

            var lobbyHit = NewUI("LobbyHit", root.transform, new Vector2(220, 84), new Vector2(125, -300));
            var lobbyImg = lobbyHit.AddComponent<Image>();
            lobbyImg.color = new Color(1f, 1f, 1f, 0f);
            lobbyImg.raycastTarget = true;
            var lobbyBtn = lobbyHit.AddComponent<Button>();
            lobbyBtn.transition = Selectable.Transition.None;
            lobbyBtn.targetGraphic = lobbyImg;
            lobbyHit.AddComponent<UIButtonFX>();
            againHit.transform.SetAsLastSibling();
            lobbyHit.transform.SetAsLastSibling();

            var particlesRoot = NewUI("Particles", panel.transform, new Vector2(700, 700), new Vector2(0, 100));
            var fx = particlesRoot.AddComponent<UIParticleFx>();
            fx.particleRoot = particlesRoot.GetComponent<RectTransform>();
            fx.particlePrefab = null;
            fx.particleTemplate = particlePrefab;
            fx.dotSprite = LoadSprite(Generated + "/ParticleDot.png");
            fx.starSprite = LoadSprite(Generated + "/ParticleStar.png");

            var view = root.AddComponent<ResultPanelView>();
            view.group = group; view.panel = panel.rectTransform; view.seal = seal; view.ring = ring;
            view.titleText = title; view.subtitleText = subtitle; view.fanText = fanText;
            view.scoreText = scoreText; view.againButton = againBtn;
            view.lobbyButton = lobbyBtn; view.particles = fx;
            return SavePrefab(root, Prefabs + "/ResultPanel.prefab");
        }

        static GameObject BuildModeCardPrefab()
        {
            var root = NewUI("ModeCard", null, new Vector2(276, 336), Vector2.zero);
            var hit = root.AddComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0f);
            hit.raycastTarget = true;
            var button = root.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = hit;

            var glow = AddImage(root.transform, "Glow", new Vector2(320, 380), Vector2.zero,
                LoadSprite(Generated + "/GlowRing.png"), new Color(1f, 0.82f, 0.36f, 0.30f), Image.Type.Sliced);
            glow.raycastTarget = false;
            glow.gameObject.SetActive(false);

            var frame = AddImage(root.transform, "Frame", new Vector2(276, 336), Vector2.zero,
                LoadSprite(Generated + "/TileFrame.png"), new Color(0.62f, 0.72f, 0.60f, 0.72f), Image.Type.Sliced);
            frame.raycastTarget = false;

            var panel = AddImage(root.transform, "Panel", new Vector2(260, 320), Vector2.zero,
                LoadSprite(Generated + "/PanelJade.png"), new Color(1f, 0.98f, 0.91f, 0.985f), Image.Type.Sliced);
            panel.raycastTarget = false;

            var markPlate = AddImage(root.transform, "MarkPlate", new Vector2(84, 84), new Vector2(0, 98),
                LoadSprite(Generated + "/AvatarCircle.png"), new Color(0.32f, 0.46f, 0.36f, 0.95f), Image.Type.Sliced);
            markPlate.raycastTarget = false;
            var markText = AddText(root.transform, "Mark", new Vector2(84, 84), new Vector2(0, 98),
                "萬", 44, new Color(0.98f, 0.84f, 0.44f), TextAnchor.MiddleCenter);
            markText.fontStyle = FontStyle.Bold;
            AddOutline(markText, new Color(0.08f, 0.04f, 0.02f, 0.9f), new Vector2(2, -2));

            var title = AddText(root.transform, "Title", new Vector2(238, 46), new Vector2(0, 34),
                "血战到底", 28, new Color(0.98f, 0.88f, 0.62f), TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;
            AddOutline(title, new Color(0.04f, 0.06f, 0.04f, 0.9f), new Vector2(1, -1));
            var subtitle = AddText(root.transform, "Subtitle", new Vector2(228, 60), new Vector2(0, -24),
                "经典四人 · 定缺 · 血战到底", 15, new Color(0.82f, 0.88f, 0.78f), TextAnchor.UpperCenter);
            subtitle.lineSpacing = 1.1f;
            var tag = AddText(root.transform, "Tag", new Vector2(220, 28), new Vector2(0, -104),
                "经典", 14, new Color(0.96f, 0.82f, 0.48f), TextAnchor.MiddleCenter);

            var corner = AddText(root.transform, "Corner", new Vector2(56, 24), new Vector2(-92, 138),
                "0", 15, new Color(0.80f, 0.74f, 0.56f), TextAnchor.MiddleLeft);

            var view = root.AddComponent<ModeCardView>();
            view.modeId = "blood";
            view.button = button;
            view.frame = frame;
            view.glow = glow;
            view.markPlate = markPlate;
            view.markText = markText;
            view.title = title;
            view.subtitle = subtitle;
            view.tag = tag;
            view.corner = corner;
            return SavePrefab(root, Prefabs + "/ModeCard.prefab");
        }        static GameObject BuildVfxPrefab(GameObject particlePrefab)
        {
            var root = NewUI("VFXHu", null, new Vector2(640, 640), Vector2.zero);
            var group = root.AddComponent<CanvasGroup>();
            var ring = AddImage(root.transform, "Ring", new Vector2(700, 700), Vector2.zero,
                LoadSprite(Generated + "/GlowRing.png"), new Color(0.98f, 0.80f, 0.36f, 0f), Image.Type.Sliced);
            ring.raycastTarget = false;
            var seal = AddImage(root.transform, "Seal", new Vector2(520, 520), Vector2.zero,
                LoadSprite(ArtUI + "/胡字特效_透明.png"), Color.white, Image.Type.Simple);
            seal.raycastTarget = false;
            seal.preserveAspect = true;
            var particlesRoot = NewUI("Particles", root.transform, new Vector2(700, 700), Vector2.zero);
            var fx = particlesRoot.AddComponent<UIParticleFx>();
            fx.particleRoot = particlesRoot.GetComponent<RectTransform>();
            fx.particlePrefab = null;
            fx.particleTemplate = particlePrefab;
            fx.dotSprite = LoadSprite(Generated + "/ParticleDot.png");
            fx.starSprite = LoadSprite(Generated + "/ParticleStar.png");

            var view = root.AddComponent<VFXHuView>();
            view.group = group; view.seal = seal; view.ring = ring; view.particles = fx;
            root.SetActive(false);
            return SavePrefab(root, Prefabs + "/VFXHu.prefab");
        }

        // =====================================================================
        // 场景
        // =====================================================================
        static void BuildGameScene(TileSpriteLibrary lib, PrefabSet set)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.015f, 0.035f, 0.028f, 1f);
            cam.transform.position = new Vector3(0f, 0f, -10f);
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var bgCanvas = CreateCanvas("Canvas_Background", 0, cam, false);
            var tableCanvas = CreateCanvas("Canvas_Table", 10, cam, false);
            var hudCanvas = CreateCanvas("Canvas_HUD", 20, cam, false);
            var popupCanvas = CreateCanvas("Canvas_Popup", 30, cam, true);
            var toastCanvas = CreateCanvas("Canvas_Toast", 40, cam, true);

            BuildBackground(bgCanvas.transform);
            var tableRefs = BuildTable(tableCanvas.transform, lib, set);
            var hudRefs = BuildHud(hudCanvas.transform, set, tableRefs);
            var result = InstantiatePrefab(set.resultPanel, popupCanvas.transform, "ResultPanel");
            result.SetActive(false);
            var fade = AddImage(popupCanvas.transform, "Fade", new Vector2(1600, 900), Vector2.zero,
                null, new Color(0f, 0f, 0f, 0f), Image.Type.Simple);
            FullScreen(fade.rectTransform);
            fade.raycastTarget = false;
            var fadeGroup = fade.gameObject.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;

            var toast = InstantiatePrefab(set.toast, toastCanvas.transform, "Toast");
            SetPos(toast.GetComponent<RectTransform>(), new Vector2(0, 260));
            toast.SetActive(false);

            var app = new GameObject("App");
            var boot = app.AddComponent<BootService>();
            var audioSource = app.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            var audio = app.AddComponent<TTMJAudio>();
            audio.source = audioSource;
            var ctrl = app.AddComponent<TTMJGameController>();
            ctrl.ruleAsset = AssetDatabase.LoadAssetAtPath<RuleSetAsset>(Resources + "/RuleSet_blood.asset");
            ctrl.tileLibrary = lib;
            ctrl.tableRoot = tableRefs.tableRoot;
            ctrl.wallAnchor = tableRefs.wallAnchor;
            ctrl.handView = tableRefs.handView;
            ctrl.riverTilePrefab = set.riverTile.GetComponent<TileView>();
            ctrl.riverRoots = tableRefs.riverRoots;
            ctrl.meldRoots = tableRefs.meldRoots;
            ctrl.opponentHands = tableRefs.opponentHands;
            ctrl.seats = hudRefs.seats;
            ctrl.huVfx = tableRefs.vfxHu;
            ctrl.particles = hudRefs.particles;
            ctrl.turnText = hudRefs.turnText;
            ctrl.wallText = hudRefs.wallText;
            ctrl.roundText = hudRefs.roundText;
            ctrl.modeText = hudRefs.modeText;
            ctrl.timerFill = hudRefs.timerFill;
            ctrl.discardButton = hudRefs.discardButton;
            ctrl.autoButton = hudRefs.autoButton;
            ctrl.autoText = hudRefs.autoText;
            ctrl.restartButton = hudRefs.restartButton;
            ctrl.claimBar = hudRefs.claimBar;
            ctrl.resultPanel = result.GetComponent<ResultPanelView>();
            ctrl.toast = toast.GetComponent<ToastView>();
            ctrl.fadeGroup = fadeGroup;
            ctrl.audio = audio;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(SplashScenePath, true),
                new EditorBuildSettingsScene(LobbyScenePath, true),
                new EditorBuildSettingsScene(ScenePath, true)
            };

            PlayerSettings.companyName = "TTMJ";
            PlayerSettings.productName = "一起胡牌";
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.allowFullscreenSwitch = false;
            PlayerSettings.resizableWindow = false;
            PlayerSettings.runInBackground = true;
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TTMJ] Scene saved: " + ScenePath);
        }

        static void BuildSplashScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.015f, 0.035f, 0.028f, 1f);
            cam.transform.position = new Vector3(0f, 0f, -10f);
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvas = CreateCanvas("Canvas_Splash", 0, cam, true);
            var root = NewUI("Splash", canvas.transform, new Vector2(1600, 900), Vector2.zero);
            FullScreen(root.GetComponent<RectTransform>());
            var group = root.AddComponent<CanvasGroup>();

            var bg = AddImage(root.transform, "Backdrop", new Vector2(1600, 900), Vector2.zero,
                LoadSprite(ArtUI + "/活动横幅.png"), Color.white, Image.Type.Simple);
            FullScreen(bg.rectTransform);
            bg.raycastTarget = false;
            var shade = AddImage(root.transform, "Shade", new Vector2(1600, 900), Vector2.zero,
                null, new Color(0.01f, 0.03f, 0.022f, 0.55f), Image.Type.Simple);
            FullScreen(shade.rectTransform);
            shade.raycastTarget = false;

            var ring = AddImage(root.transform, "Ring", new Vector2(460, 460), new Vector2(0, 150),
                LoadSprite(Generated + "/GlowRing.png"), new Color(1f, 0.82f, 0.38f, 0.55f), Image.Type.Sliced);
            ring.raycastTarget = false;
            var emblem = AddImage(root.transform, "Emblem", new Vector2(220, 220), new Vector2(0, 150),
                LoadSprite(ArtUI + "/段位徽章_透明.png"), new Color(1f, 0.94f, 0.76f, 0.96f), Image.Type.Simple);
            emblem.preserveAspect = true; emblem.raycastTarget = false;

            var title = AddText(root.transform, "Title", new Vector2(900, 120), new Vector2(0, -30),
                "一起胡牌", 88, new Color(0.98f, 0.86f, 0.52f), TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;
            AddOutline(title, new Color(0.10f, 0.05f, 0.02f, 0.92f), new Vector2(3, -3));
            var sub = AddText(root.transform, "Subtitle", new Vector2(700, 32), new Vector2(0, -110),
                "墨玉金 · 血战到底 · 单机完整版", 22, new Color(0.90f, 0.94f, 0.84f), TextAnchor.MiddleCenter);
            var line = AddImage(root.transform, "Line", new Vector2(660, 3), new Vector2(0, -155),
                LoadSprite(Generated + "/GoldLine.png"), Color.white, Image.Type.Simple);
            line.raycastTarget = false;

            var enter = BuildSceneButton(root.transform, "Enter", "进入大厅", 300, 70, 26, true);
            SetPos(enter.GetComponent<RectTransform>(), new Vector2(0, -260));
            var hint = AddText(root.transform, "Hint", new Vector2(700, 26), new Vector2(0, -335),
                "点击进入 · 或按 Enter", 15, new Color(0.62f, 0.72f, 0.64f), TextAnchor.MiddleCenter);

            var app = new GameObject("App");
            var audioSource = app.AddComponent<AudioSource>(); audioSource.playOnAwake = false;
            var audio = app.AddComponent<TTMJAudio>(); audio.source = audioSource;
            var splash = app.AddComponent<SplashController>();
            splash.group = group; splash.logo = emblem.rectTransform; splash.line = line.rectTransform;
            splash.enterButton = enter.GetComponent<Button>(); splash.hint = hint;

            EditorSceneManager.SaveScene(scene, SplashScenePath);
            Debug.Log("[TTMJ] Scene saved: " + SplashScenePath);
        }

        static void BuildLobbyScene(TileSpriteLibrary lib, PrefabSet set)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.015f, 0.035f, 0.028f, 1f);
            cam.transform.position = new Vector3(0f, 0f, -10f);
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var bgCanvas = CreateCanvas("Canvas_Background", 0, cam, true);
            BuildBackground(bgCanvas.transform);
            var popupCanvas = CreateCanvas("Canvas_Popup", 20, cam, true);
            var lobbyRefs = BuildLobby(popupCanvas.transform, set);

            var app = new GameObject("App");
            var audioSource = app.AddComponent<AudioSource>(); audioSource.playOnAwake = false;
            var audio = app.AddComponent<TTMJAudio>(); audio.source = audioSource;
            var lobby = app.AddComponent<LobbyController>();
            lobby.cards = lobbyRefs.cards;
            lobby.startButton = lobbyRefs.startButton;
            lobby.rulesButton = lobbyRefs.rulesButton;
            lobby.settingsButton = lobbyRefs.settingsButton;
            lobby.rulesRoot = lobbyRefs.rulesRoot;
            lobby.closeRulesButton = lobbyRefs.closeRulesButton;
            lobby.settingsRoot = lobbyRefs.settingsRoot;
            lobby.closeSettingsButton = lobbyRefs.closeSettingsButton;
            lobby.musicButton = lobbyRefs.musicButton;
            lobby.sfxButton = lobbyRefs.sfxButton;
            lobby.fxButton = lobbyRefs.fxButton;
            lobby.resetStatsButton = lobbyRefs.resetStatsButton;
            lobby.musicText = lobbyRefs.musicText;
            lobby.sfxText = lobbyRefs.sfxText;
            lobby.fxText = lobbyRefs.fxText;
            lobby.statsText = lobbyRefs.statsText;
            lobby.audio = audio;

            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            Debug.Log("[TTMJ] Scene saved: " + LobbyScenePath);
        }

        class TableRefs
        {
            public RectTransform tableRoot;
            public RectTransform wallAnchor;
            public HandView handView;
            public RectTransform[] riverRoots = new RectTransform[4];
            public RectTransform[] meldRoots = new RectTransform[4];
            public OpponentHandView[] opponentHands = new OpponentHandView[4];
            public VFXHuView vfxHu;
        }

        class HudRefs
        {
            public SeatView[] seats = new SeatView[4];
            public ClaimBarView claimBar;
            public UIParticleFx particles;
            public Text turnText;
            public Text wallText;
            public Text roundText;
            public Text modeText;
            public Text autoText;
            public Image timerFill;
            public Button discardButton;
            public Button autoButton;
            public Button restartButton;
        }

        class LobbyRefs
        {
            public CanvasGroup lobbyGroup;
            public GameObject rulesRoot;
            public Button startButton;
            public Button rulesButton;
            public Button settingsButton;
            public Button closeRulesButton;
            public ModeCardView[] cards;
            public Text statsText;
            public GameObject settingsRoot;
            public Button closeSettingsButton;
            public Button musicButton;
            public Button sfxButton;
            public Button fxButton;
            public Button resetStatsButton;
            public Text musicText;
            public Text sfxText;
            public Text fxText;
        }

        static void BuildBackground(Transform parent)
        {
            var bg = AddImage(parent, "Backdrop", new Vector2(1600, 900), Vector2.zero,
                LoadSprite(ArtUI + "/活动横幅.png"), Color.white, Image.Type.Simple);
            FullScreen(bg.rectTransform);
            bg.raycastTarget = false;
            var shade = AddImage(parent, "Shade", new Vector2(1600, 900), Vector2.zero,
                null, new Color(0.01f, 0.035f, 0.025f, 0.24f), Image.Type.Simple);
            FullScreen(shade.rectTransform);
            shade.raycastTarget = false;
            var vig = AddImage(parent, "Vignette", new Vector2(1600, 900), Vector2.zero,
                LoadSprite(Generated + "/Vignette.png"), new Color(1f, 1f, 1f, 1f), Image.Type.Simple);
            FullScreen(vig.rectTransform);
            vig.raycastTarget = false;
            var ambient = NewUI("Ambient", parent, new Vector2(1600, 900), Vector2.zero);
            FullScreen(ambient.GetComponent<RectTransform>());
            var fx = ambient.AddComponent<UIParticleFx>();
            fx.particleRoot = ambient.GetComponent<RectTransform>();
            fx.particlePrefab = null;
            fx.particleTemplate = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/ParticleQuad.prefab");
            fx.autoAmbient = true;
            fx.dotSprite = LoadSprite(Generated + "/ParticleDot.png");
            fx.starSprite = LoadSprite(Generated + "/ParticleStar.png");
        }

        static TableRefs BuildTable(Transform parent, TileSpriteLibrary lib, PrefabSet set)
        {
            var refs = new TableRefs();
            var table = NewUI("TableRoot", parent, new Vector2(1120, 620), new Vector2(0, 10));
            refs.tableRoot = table.GetComponent<RectTransform>();

            var shadow = AddImage(table.transform, "Shadow", new Vector2(1160, 660), new Vector2(0, -12),
                LoadSprite(Generated + "/PanelDark.png"), new Color(0f, 0f, 0f, 0.55f), Image.Type.Sliced);
            shadow.raycastTarget = false;
            var felt = AddImage(table.transform, "Felt", new Vector2(1120, 620), Vector2.zero,
                LoadSprite(ArtUI + "/桌布纹理.png"), new Color(1f, 1f, 1f, 0.96f), Image.Type.Simple);
            felt.raycastTarget = false;
            var tableShade = AddImage(table.transform, "TableShade", new Vector2(1120, 620), Vector2.zero,
                null, new Color(0.02f, 0.07f, 0.05f, 0.18f), Image.Type.Simple);
            tableShade.raycastTarget = false;
            AddFrame(table.transform, 1120, 620);
            var emblem = AddImage(table.transform, "Emblem", new Vector2(150, 150), new Vector2(0, 40),
                LoadSprite(ArtUI + "/段位徽章_透明.png"), new Color(1f, 0.94f, 0.80f, 0.12f), Image.Type.Simple);
            emblem.raycastTarget = false;
            emblem.preserveAspect = true;

            refs.wallAnchor = NewUI("WallAnchor", table.transform, new Vector2(10, 10), new Vector2(0, 260))
                .GetComponent<RectTransform>();

            string[] names = { "River_0", "River_1", "River_2", "River_3" };
            Vector2[] pos = { new Vector2(0, -185), new Vector2(315, 0), new Vector2(0, 150), new Vector2(-315, 0) };
            float[] rot = { 0f, -90f, 180f, 90f };
            for (int i = 0; i < 4; i++)
            {
                var river = NewUI(names[i], table.transform, new Vector2(450, 220), pos[i]);
                river.GetComponent<RectTransform>().localRotation = Quaternion.Euler(0, 0, rot[i]);
                refs.riverRoots[i] = river.GetComponent<RectTransform>();
            }

            Vector2[] mpos = { new Vector2(-360, -235), new Vector2(230, -230), new Vector2(230, 230), new Vector2(-230, 230) };
            for (int i = 0; i < 4; i++)
            {
                var meld = NewUI("Meld_" + i, table.transform, new Vector2(300, 70), mpos[i]);
                meld.GetComponent<RectTransform>().localRotation = Quaternion.Euler(0, 0, rot[i]);
                refs.meldRoots[i] = meld.GetComponent<RectTransform>();
            }

            Vector2[] opos = { Vector2.zero, new Vector2(470, -6), new Vector2(0, 205), new Vector2(-470, -6) };
            for (int s = 1; s < 4; s++)
            {
                var opp = InstantiatePrefab(set.opponentHand, table.transform, "Opponent_" + s);
                var rt = opp.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(600, 70);
                rt.anchoredPosition = opos[s];
                rt.localRotation = Quaternion.Euler(0, 0, rot[s]);
                rt.localScale = Vector3.one * 0.78f;
                refs.opponentHands[s] = opp.GetComponent<OpponentHandView>();
            }

            var handBg = AddImage(table.transform, "HandBar", new Vector2(1240, 140), new Vector2(0, -325),
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.78f), Image.Type.Sliced);
            handBg.raycastTarget = false;
            var handLine = AddImage(table.transform, "HandLine", new Vector2(1240, 3), new Vector2(0, -258),
                LoadSprite(Generated + "/GoldLine.png"), new Color(1f, 1f, 1f, 0.68f), Image.Type.Simple);
            handLine.raycastTarget = false;
            var handRoot = NewUI("HandRoot", table.transform, new Vector2(1240, 150), new Vector2(0, -318));
            var hand = handRoot.AddComponent<HandView>();
            hand.tilePrefab = set.tile.GetComponent<TileView>();
            hand.library = lib;
            hand.tileWidth = 78f; hand.overlap = 56f; hand.drawnGap = 26f; hand.maxWidth = 1240f;
            refs.handView = hand;

            var vfx = InstantiatePrefab(set.vfxHu, table.transform, "VFXHu");
            SetPos(vfx.GetComponent<RectTransform>(), new Vector2(0, 40));
            vfx.SetActive(false);
            refs.vfxHu = vfx.GetComponent<VFXHuView>();
            return refs;
        }

        static void AddFrame(Transform parent, float w, float h)
        {
            AddImage(parent, "FrameTop", new Vector2(w, 4), new Vector2(0, h * 0.5f),
                LoadSprite(Generated + "/GoldLine.png"), new Color(1f, 1f, 1f, 0.85f), Image.Type.Simple).raycastTarget = false;
            AddImage(parent, "FrameBottom", new Vector2(w, 4), new Vector2(0, -h * 0.5f),
                LoadSprite(Generated + "/GoldLine.png"), new Color(1f, 1f, 1f, 0.85f), Image.Type.Simple).raycastTarget = false;
            AddImage(parent, "FrameLeft", new Vector2(4, h), new Vector2(-w * 0.5f, 0),
                LoadSprite(Generated + "/GoldLine.png"), new Color(1f, 1f, 1f, 0.85f), Image.Type.Simple).raycastTarget = false;
            AddImage(parent, "FrameRight", new Vector2(4, h), new Vector2(w * 0.5f, 0),
                LoadSprite(Generated + "/GoldLine.png"), new Color(1f, 1f, 1f, 0.85f), Image.Type.Simple).raycastTarget = false;
        }

        static HudRefs BuildHud(Transform parent, PrefabSet set, TableRefs table)
        {
            var refs = new HudRefs();
            var top = AddImage(parent, "TopBar", new Vector2(1560, 86), new Vector2(0, 400),
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.9f), Image.Type.Sliced);
            top.raycastTarget = false;
            var title = AddText(parent, "Logo", new Vector2(320, 56), new Vector2(-540, 400),
                "一起胡牌", 42, new Color(0.96f, 0.84f, 0.50f), TextAnchor.MiddleLeft);
            title.fontStyle = FontStyle.Bold;
            AddOutline(title, new Color(0.12f, 0.06f, 0.02f, 0.9f), new Vector2(2, -2));
            refs.modeText = AddText(parent, "Mode", new Vector2(360, 28), new Vector2(-540, 362),
                "血战到底 · 单机 1v3", 17, new Color(0.64f, 0.74f, 0.68f), TextAnchor.MiddleLeft);
            refs.turnText = AddText(parent, "Turn", new Vector2(500, 42), new Vector2(0, 408),
                "点击「开始游戏」", 28, new Color(0.88f, 0.74f, 0.38f), TextAnchor.MiddleCenter);
            var timerBg = AddImage(parent, "TimerBg", new Vector2(300, 7), new Vector2(0, 378),
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.6f), Image.Type.Sliced);
            timerBg.raycastTarget = false;
            refs.timerFill = AddImage(parent, "TimerFill", new Vector2(300, 7), new Vector2(0, 378),
                LoadSprite(Generated + "/GoldLine.png"), Color.white, Image.Type.Simple);
            refs.timerFill.raycastTarget = false;
            refs.timerFill.type = Image.Type.Filled;
            refs.timerFill.fillMethod = Image.FillMethod.Horizontal;
            refs.timerFill.fillOrigin = 0;
            refs.timerFill.fillAmount = 1f;
            refs.wallText = AddText(parent, "Wall", new Vector2(180, 32), new Vector2(650, 405),
                "余牌 136", 20, new Color(0.76f, 0.82f, 0.76f), TextAnchor.MiddleRight);
            refs.roundText = AddText(parent, "Round", new Vector2(180, 24), new Vector2(650, 372),
                "第 0 局", 16, new Color(0.60f, 0.68f, 0.64f), TextAnchor.MiddleRight);

            Vector2[] spos = { new Vector2(-560, -300), new Vector2(650, -10), new Vector2(0, 300), new Vector2(-650, -10) };
            for (int s = 0; s < 4; s++)
            {
                var seat = InstantiatePrefab(set.seat, parent, "Seat_" + s);
                SetPos(seat.GetComponent<RectTransform>(), spos[s]);
                refs.seats[s] = seat.GetComponent<SeatView>();
            }

            var discard = BuildSceneButton(parent, "Discard", "出牌 (Space)", 190, 62, 24, true);
            SetPos(discard.GetComponent<RectTransform>(), new Vector2(590, -285));
            refs.discardButton = discard.GetComponent<Button>();

            var auto = BuildSceneButton(parent, "Auto", "托管：关", 156, 52, 18, false);
            SetPos(auto.GetComponent<RectTransform>(), new Vector2(-600, -322));
            refs.autoButton = auto.GetComponent<Button>();
            refs.autoText = auto.GetComponentInChildren<Text>();

            var restart = BuildSceneButton(parent, "Restart", "重开", 100, 42, 16, false);
            SetPos(restart.GetComponent<RectTransform>(), new Vector2(700, -285));
            refs.restartButton = restart.GetComponent<Button>();

            var hint = AddText(parent, "Hint", new Vector2(420, 26), new Vector2(-500, -375),
                "点击手牌选中 · 空格/出牌按钮打出", 15, new Color(0.58f, 0.66f, 0.62f), TextAnchor.MiddleLeft);

            var claim = InstantiatePrefab(set.claimBar, parent, "ClaimBar");
            SetPos(claim.GetComponent<RectTransform>(), new Vector2(0, -210));
            claim.SetActive(false);
            refs.claimBar = claim.GetComponent<ClaimBarView>();

            var ambient = NewUI("HudParticles", parent, new Vector2(1600, 900), Vector2.zero);
            FullScreen(ambient.GetComponent<RectTransform>());
            var fx = ambient.AddComponent<UIParticleFx>();
            fx.particleRoot = ambient.GetComponent<RectTransform>();
            fx.particlePrefab = null;
            fx.particleTemplate = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/ParticleQuad.prefab");
            fx.autoAmbient = true;
            fx.dotSprite = LoadSprite(Generated + "/ParticleDot.png");
            fx.starSprite = LoadSprite(Generated + "/ParticleStar.png");
            refs.particles = fx;
            return refs;
        }

        static LobbyRefs BuildLobby(Transform parent, PrefabSet set)
        {
            var refs = new LobbyRefs();
            var root = NewUI("Lobby", parent, new Vector2(1600, 900), Vector2.zero);
            FullScreen(root.GetComponent<RectTransform>());
            var group = root.AddComponent<CanvasGroup>();
            refs.lobbyGroup = group;

            var bg = AddImage(root.transform, "Backdrop", new Vector2(1600, 900), Vector2.zero,
                LoadSprite(ArtUI + "/活动横幅.png"), Color.white, Image.Type.Simple);
            FullScreen(bg.rectTransform);
            bg.raycastTarget = false;
            var shade = AddImage(root.transform, "Shade", new Vector2(1600, 900), Vector2.zero,
                null, new Color(0.01f, 0.025f, 0.02f, 0.38f), Image.Type.Simple);
            FullScreen(shade.rectTransform);
            shade.raycastTarget = false;
            var plate = AddImage(root.transform, "TitlePlate", new Vector2(880, 196), new Vector2(0, 252),
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.38f), Image.Type.Sliced);
            plate.raycastTarget = false;
            var plateLine = AddImage(root.transform, "TitleLine", new Vector2(800, 3), new Vector2(0, 168),
                LoadSprite(Generated + "/GoldLine.png"), new Color(1f, 1f, 1f, 0.58f), Image.Type.Simple);
            plateLine.raycastTarget = false;

            var badge = AddImage(root.transform, "Badge", new Vector2(96, 96), new Vector2(-540, 275),
                LoadSprite(ArtUI + "/段位徽章_透明.png"), new Color(1f, 0.96f, 0.82f, 0.9f), Image.Type.Simple);
            badge.preserveAspect = true;
            badge.raycastTarget = false;
            badge.gameObject.AddComponent<UIIdleFloat>().amplitude = 6f;

            var title = AddText(root.transform, "Title", new Vector2(900, 110), new Vector2(0, 285),
                "一起胡牌", 80, new Color(0.98f, 0.86f, 0.52f), TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;
            AddOutline(title, new Color(0.10f, 0.05f, 0.02f, 0.92f), new Vector2(3, -3));
            var sub = AddText(root.transform, "Subtitle", new Vector2(820, 38), new Vector2(0, 210),
                "血战到底 · 单机 1v3 · 墨玉金", 23, new Color(0.92f, 0.96f, 0.86f), TextAnchor.MiddleCenter);
            var modeLabel = AddText(root.transform, "ModeLabel", new Vector2(600, 30), new Vector2(0, 152),
                "选择玩法 · 四种规则", 18, new Color(0.98f, 0.84f, 0.44f), TextAnchor.MiddleCenter);
            modeLabel.fontStyle = FontStyle.Bold;

            refs.cards = new ModeCardView[TTMJModeCatalog.All.Length];
            for (int i = 0; i < TTMJModeCatalog.All.Length; i++)
            {
                var mode = TTMJModeCatalog.All[i];
                var cardGo = InstantiatePrefab(set.modeCard, root.transform, "ModeCard_" + mode.id);
                var rt = cardGo.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(276, 336);
                rt.anchoredPosition = new Vector2(-465 + i * 310, -88);
                var card = cardGo.GetComponent<ModeCardView>();
                card.Bind(mode.id, mode.title, mode.subtitle, mode.tag, mode.mark, "0" + (i + 1));
                refs.cards[i] = card;
            }

            refs.startButton = BuildSceneButton(root.transform, "Start", "进入牌桌", 300, 74, 27, true).GetComponent<Button>();
            SetPos(refs.startButton.GetComponent<RectTransform>(), new Vector2(0, -296));
            refs.rulesButton = BuildSceneButton(root.transform, "Rules", "玩法说明", 210, 50, 18, false).GetComponent<Button>();
            SetPos(refs.rulesButton.GetComponent<RectTransform>(), new Vector2(-118, -354));
            refs.settingsButton = BuildSceneButton(root.transform, "Settings", "设置", 210, 50, 18, false).GetComponent<Button>();
            SetPos(refs.settingsButton.GetComponent<RectTransform>(), new Vector2(118, -354));

            var statsPanel = AddImage(root.transform, "StatsPanel", new Vector2(344, 112), new Vector2(592, 286),
                LoadSprite(Generated + "/PanelDark.png"), new Color(1f, 1f, 1f, 0.90f), Image.Type.Sliced);
            statsPanel.raycastTarget = false;
            var statsTitle = AddText(root.transform, "StatsTitle", new Vector2(300, 22), new Vector2(592, 318),
                "本机战绩", 15, new Color(0.96f, 0.82f, 0.48f), TextAnchor.MiddleCenter);
            statsTitle.fontStyle = FontStyle.Bold;
            refs.statsText = AddText(root.transform, "Stats", new Vector2(316, 66), new Vector2(592, 276),
                "已对局 0 局  ·  最高 0\n上一局 0", 15, new Color(0.90f, 0.95f, 0.88f), TextAnchor.MiddleCenter);

            var rules = NewUI("Rules", parent, new Vector2(1600, 900), Vector2.zero);
            FullScreen(rules.GetComponent<RectTransform>());
            refs.rulesRoot = rules;
            var rShade = AddImage(rules.transform, "Shade", new Vector2(1600, 900), Vector2.zero,
                null, new Color(0f, 0f, 0f, 0.72f), Image.Type.Simple);
            rShade.raycastTarget = true;
            var panel = AddImage(rules.transform, "Panel", new Vector2(780, 580), Vector2.zero,
                LoadSprite(Generated + "/PanelJade.png"), new Color(1f, 1f, 1f, 0.97f), Image.Type.Sliced);
            panel.raycastTarget = false;
            var rTitle = AddText(panel.transform, "Title", new Vector2(600, 60), new Vector2(0, 230),
                "玩法说明", 38, new Color(0.96f, 0.84f, 0.52f), TextAnchor.MiddleCenter);
            rTitle.fontStyle = FontStyle.Bold;
            var body = AddText(panel.transform, "Body", new Vector2(670, 360), new Vector2(0, 20),
                "· 136 张牌，四人血战到底，开局自动定缺。\n" +
                "· 点击手牌选中，按「出牌」或空格打出。\n" +
                "· 可以碰、杠、胡时，底部会出现操作条。\n" +
                "· 自摸三家赔付，点炮由点炮者独付。\n" +
                "· 托管：开启后 AI 代打；R 重开一局。\n" +
                "· 大厅可切换极速 / 练习 / 高倍玩法。\n" +
                "· 胡牌会触发金印与粒子特效。", 20, new Color(0.82f, 0.88f, 0.80f), TextAnchor.UpperLeft);
            body.lineSpacing = 1.25f;
            refs.closeRulesButton = BuildSceneButton(panel.transform, "Close", "知道了", 220, 56, 22, true).GetComponent<Button>();
            SetPos(refs.closeRulesButton.GetComponent<RectTransform>(), new Vector2(0, -228));
            rules.SetActive(false);

            var settings = NewUI("Settings", parent, new Vector2(1600, 900), Vector2.zero);
            FullScreen(settings.GetComponent<RectTransform>());
            refs.settingsRoot = settings;
            var sShade = AddImage(settings.transform, "Shade", new Vector2(1600, 900), Vector2.zero,
                null, new Color(0f, 0f, 0f, 0.72f), Image.Type.Simple);
            sShade.raycastTarget = true;
            var sPanel = AddImage(settings.transform, "Panel", new Vector2(760, 600), Vector2.zero,
                LoadSprite(Generated + "/PanelJade.png"), new Color(1f, 1f, 1f, 0.97f), Image.Type.Sliced);
            sPanel.raycastTarget = false;
            var sTitle = AddText(sPanel.transform, "Title", new Vector2(600, 60), new Vector2(0, 232),
                "设  置", 38, new Color(0.96f, 0.84f, 0.52f), TextAnchor.MiddleCenter);
            sTitle.fontStyle = FontStyle.Bold;
            AddText(sPanel.transform, "Hint", new Vector2(620, 26), new Vector2(0, 190),
                "音频与特效开关 · 战绩记录保存在本机", 14, new Color(0.70f, 0.80f, 0.72f), TextAnchor.MiddleCenter);

            var musicGo = BuildSceneButton(sPanel.transform, "Music", "音乐 / 音效：开", 360, 56, 18, false);
            SetPos(musicGo.GetComponent<RectTransform>(), new Vector2(0, 128));
            refs.musicButton = musicGo.GetComponent<Button>();
            refs.musicText = musicGo.GetComponentInChildren<Text>();

            var sfxGo = BuildSceneButton(sPanel.transform, "Sfx", "操作音效：开", 360, 56, 18, false);
            SetPos(sfxGo.GetComponent<RectTransform>(), new Vector2(0, 58));
            refs.sfxButton = sfxGo.GetComponent<Button>();
            refs.sfxText = sfxGo.GetComponentInChildren<Text>();

            var fxGo = BuildSceneButton(sPanel.transform, "Fx", "华丽粒子：开", 360, 56, 18, false);
            SetPos(fxGo.GetComponent<RectTransform>(), new Vector2(0, -12));
            refs.fxButton = fxGo.GetComponent<Button>();
            refs.fxText = fxGo.GetComponentInChildren<Text>();

            var resetGo = BuildSceneButton(sPanel.transform, "Reset", "重置本机战绩", 260, 48, 16, false);
            SetPos(resetGo.GetComponent<RectTransform>(), new Vector2(0, -96));
            refs.resetStatsButton = resetGo.GetComponent<Button>();

            refs.closeSettingsButton = BuildSceneButton(sPanel.transform, "CloseSettings", "关闭", 220, 56, 20, true).GetComponent<Button>();
            SetPos(refs.closeSettingsButton.GetComponent<RectTransform>(), new Vector2(0, -210));
            settings.SetActive(false);

            return refs;
        }

        // =====================================================================
        // UI 工具
        // =====================================================================
        static GameObject NewUI(string name, Transform parent, Vector2 size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            return go;
        }

        static void FullScreen(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static void SetPos(RectTransform rt, Vector2 pos)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
        }

        static Image AddImage(Transform parent, string name, Vector2 size, Vector2 pos, Sprite sprite, Color color, Image.Type type)
        {
            var go = NewUI(name, parent, size, pos);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = type;
            img.raycastTarget = false;
            if (type == Image.Type.Sliced) img.pixelsPerUnitMultiplier = 1f;
            return img;
        }

        static Text AddText(Transform parent, string name, Vector2 size, Vector2 pos, string text,
            int fontSize, Color color, TextAnchor align)
        {
            var go = NewUI(name, parent, size, pos);
            var t = go.AddComponent<Text>();
            t.font = UIFont;
            t.text = text;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = align;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        static void AddOutline(Text t, Color color, Vector2 dist)
        {
            if (!t) return;
            var outline = t.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = dist;
        }

        static Font UIFont
        {
            get
            {
                if (_font) return _font;
                _font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fonts/SimHei.ttf");
                if (!_font) _font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (!_font) _font = Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 24);
                return _font;
            }
        }

        static GameObject BuildSceneButton(Transform parent, string name, string label, int w, int h, int fontSize, bool gold)
        {
            var go = NewUI(name, parent, new Vector2(w, h), Vector2.zero);
            var sprite = LoadSprite(Generated + (gold ? "/ButtonGold.png" : "/ButtonDark.png"));
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f;
            img.raycastTarget = true;
            var btn = go.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = img;
            go.AddComponent<UIButtonFX>();
            var text = AddText(go.transform, "Label", new Vector2(w - 16, h - 8), Vector2.zero,
                label, fontSize, gold ? new Color(0.10f, 0.16f, 0.12f) : new Color(0.93f, 0.87f, 0.70f),
                TextAnchor.MiddleCenter);
            text.fontStyle = FontStyle.Bold;
            return go;
        }

        static Canvas CreateCanvas(string name, int order, Camera cam, bool overlay)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            // UI 全部用 ScreenSpaceOverlay，避免 ScreenSpaceCamera 在不同窗口 DPI/分辨率下产生整体偏移与裁切。
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            // 16:10 全屏下按宽度匹配，避免按高度放大后横向内容被裁切、鼠标坐标与 UI 错位。
            scaler.matchWidthOrHeight = 0f;
            return canvas;
        }

        static GameObject InstantiatePrefab(GameObject prefab, Transform parent, string name)
        {
            var go = PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject;
            if (go) go.name = name;
            return go;
        }

        static GameObject SavePrefab(GameObject root, string path)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
