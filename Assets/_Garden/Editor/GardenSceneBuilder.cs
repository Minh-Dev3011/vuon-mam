using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VuonMam.Editor
{
    public static class GardenSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        internal const string LevelPath = "Assets/_Garden/Data/Harvest.asset";
        private static readonly Color Paper = new Color32(248, 234, 202, 255);
        private static readonly Color Dark = new Color32(35, 59, 42, 255);
        private static readonly Color Leaf = new Color32(45, 86, 54, 255);
        private static readonly Color Soft = new Color32(220, 222, 182, 255);
        private static readonly Color Cream = new Color32(255, 247, 222, 255);
        private static readonly Color Soil = new Color32(87, 103, 65, 255);
        private static readonly Color Wood = new Color32(145, 89, 55, 255);
        private static readonly Color Ochre = new Color32(229, 184, 111, 255);
        private static GardenArt art;
        private static Font titleFont;
        private static Font bodyFont;

        [MenuItem("Vườn Mầm/Rebuild Main Scene")]
        public static void Build()
        {
            EnsureFolder("Data");
            art = GardenArtBuilder.GetOrCreate();
            titleFont = AssetDatabase.LoadAssetAtPath<Font>($"{GardenArtBuilder.ArtFolder}/Fonts/Fraunces.ttf");
            bodyFont = AssetDatabase.LoadAssetAtPath<Font>($"{GardenArtBuilder.ArtFolder}/Fonts/BeVietnamPro-Medium.ttf");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Dark;

            var canvas = new GameObject("Garden Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(GardenView));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540, 960);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var view = canvas.GetComponent<GardenView>();
            view.Frame = Rect(canvas.transform, "Portrait Frame", 0, 0, 540, 960);
            view.Frame.gameObject.AddComponent<RectMask2D>();
            view.Home = Screen(view.Frame, "Home");
            view.Game = Screen(view.Frame, "Game");
            view.Result = Screen(view.Frame, "Result");
            BuildHome(view);
            BuildGame(view);
            BuildResult(view);
            BuildSettings(view);

            view.Transition = Box(view.Frame, "Transition", 0, 0, 540, 960, Leaf).rectTransform;
            view.Transition.GetComponent<Image>().raycastTarget = true;
            view.Transition.gameObject.SetActive(false);
            view.Game.gameObject.SetActive(false);
            view.Result.gameObject.SetActive(false);
            view.SettingsOverlay.gameObject.SetActive(false);
            InstallAudio(view);
            view.gameObject.AddComponent<GardenEffects>();
            InstallGameplay(view);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Main scene could not be saved.");
            VerifyWireframe();
        }

        private static void InstallGameplay(GardenView view)
        {
            EnsureFolder("Prefabs");
            var level = AssetDatabase.LoadAssetAtPath<GardenLevel>(LevelPath);
            if (level == null)
            {
                level = ScriptableObject.CreateInstance<GardenLevel>();
                AssetDatabase.CreateAsset(level, LevelPath);
            }
            var game = new SerializedObject(view.gameObject.AddComponent<GardenGame>());
            game.FindProperty("level").objectReferenceValue = level;
            game.FindProperty("tilePrefab").objectReferenceValue = BuildTilePrefab();
            game.FindProperty("art").objectReferenceValue = art;
            game.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static void EnsureFolder(string name)
        {
            if (!AssetDatabase.IsValidFolder($"Assets/_Garden/{name}"))
                AssetDatabase.CreateFolder("Assets/_Garden", name);
        }

        private static GardenTileView BuildTilePrefab()
        {
            var root = new GameObject("Crop Tile", typeof(RectTransform), typeof(Image), typeof(Button),
                typeof(GardenTileView));
            var tile = root.GetComponent<GardenTileView>();
            tile.Rect.sizeDelta = new Vector2(76, 80);
            tile.Surface = root.GetComponent<Image>();
            Round(tile.Surface, Cream);
            tile.Button = root.GetComponent<Button>();
            tile.Button.targetGraphic = tile.Surface;
            tile.Button.transition = Selectable.Transition.None;
            tile.Artwork = Box(root.transform, "Artwork", 0, 1, 62, 62, Color.white);
            tile.Artwork.rectTransform.anchorMin = Vector2.zero;
            tile.Artwork.rectTransform.anchorMax = Vector2.one;
            tile.Artwork.rectTransform.offsetMin = new Vector2(6, 6);
            tile.Artwork.rectTransform.offsetMax = new Vector2(-6, -5);
            tile.Artwork.enabled = false;
            tile.Artwork.preserveAspect = true;
            tile.Placeholder = Label(root.transform, "Placeholder", "A", 0, 0, 70, 74, 35, Dark);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/_Garden/Prefabs/CropTile.prefab");
            UnityEngine.Object.DestroyImmediate(root);
            return prefab.GetComponent<GardenTileView>();
        }

        private static void BuildHome(GardenView view)
        {
            Box(view.Home, "Home Background", 0, 0, 540, 960, Paper);
            Title(view.Home, "Title", "Vườn Mầm", 0, 342, 490, 102, 76, Dark);
            Label(view.Home, "Premise", "Gom ba, thu hoạch cả vườn", 0, 272, 476, 45, 23, Dark);
            ArtCard(view.Home, "Hero Art", 29, 486, 365, art.Illustration);
            view.Play = Control(view.Home, "Play", "Bắt đầu", 0, -247, 309, 72);
            view.HomeSettings = Control(view.Home, "Settings", "Cài đặt", 0, -340, 220, 56, true);
        }

        private static void BuildGame(GardenView view)
        {
            Box(view.Game, "Game Background", 0, 0, 540, 960, Paper);
            var title = Title(view.Game, "Title", "Thu hoạch", -84, 400, 309, 58, 45, Dark);
            title.alignment = TextAnchor.MiddleLeft;
            view.Remaining = Label(view.Game, "Remaining", "24 ô trong vườn", -84, 351, 309, 34, 21, Dark);
            view.Remaining.alignment = TextAnchor.MiddleLeft;
            view.GameSettings = Control(view.Game, "Settings", "Cài đặt", 178, 385, 121, 53, true);

            Round(Box(view.Game, "Garden Bed Shadow", 0, 51, 490, 497, new Color32(201, 163, 108, 255)));
            view.Board = Round(Box(view.Game, "Garden Bed", 0, 61, 490, 496, Soil)).rectTransform;
            Round(Box(view.Board, "Bed Edge", 0, 1, 472, 478, new Color32(105, 119, 75, 255)));
            for (var row = 0; row < 4; row++)
            {
                var y = (1.5f - row) * 104 + 8;
                Round(Box(view.Board, $"Planting Row {row + 1}", 0, y, 432, 87, new Color32(90, 108, 68, 255)));
                Round(Box(view.Board, $"Soil Ridge {row + 1}", 0, y - 46, 400, 3, Soil));
            }
            view.TileLayer = Rect(view.Game, "Tiles", 0, 61, 490, 496);
            Round(Box(view.Game, "Tray Shadow", 0, -281, 504, 91, new Color32(197, 157, 102, 255)));
            var tray = Round(Box(view.Game, "Tray", 0, -273, 504, 92, Wood)).rectTransform;
            Round(Box(tray, "Tray Lip", 0, 32, 469, 3, Ochre));
            view.Slots = new RectTransform[7];
            for (var i = 0; i < view.Slots.Length; i++)
                view.Slots[i] = Round(Box(tray, $"Slot {i + 1:00}", (i - 3) * 67, -4, 61, 63,
                    new Color32(100, 63, 44, 255))).rectTransform;
            Label(view.Game, "Rule", "Gom 3 ô cùng loại vào khay", 0, -359, 490, 47, 22, Dark);
            view.EffectsLayer = Rect(view.Game, "Effects", 0, 0, 540, 960);
        }

        private static void BuildResult(GardenView view)
        {
            Box(view.Result, "Result Background", 0, 0, 540, 960, Paper);
            view.ResultArt = ArtCard(view.Result, "Result Art", 149, 448, 336, art.Illustration);
            view.ResultTitle = Title(view.Result, "Result Title", "Vườn đã sạch!", 0, -91, 486, 84, 57, Dark);
            view.ResultSubtitle = Label(view.Result, "Result Subtitle", "Một vụ thu hoạch trọn vẹn", 0, -155, 480, 48, 22, Dark);
            view.Replay = Control(view.Result, "Replay", "Chơi lại", 0, -267, 278, 70);
            view.ReturnHome = Control(view.Result, "Home", "Trang chủ", 0, -354, 225, 54, true);
        }

        private static void BuildSettings(GardenView view)
        {
            var shade = Box(view.Frame, "Settings Overlay", 0, 0, 540, 960, new Color(0.10f, 0.17f, 0.13f, 0.74f));
            shade.raycastTarget = true;
            view.SettingsOverlay = shade.rectTransform;
            view.SettingsOverlay.gameObject.AddComponent<CanvasGroup>();
            view.SettingsPanel = Round(Box(view.SettingsOverlay, "Settings Panel", 0, 0, 422, 369, Cream)).rectTransform;
            var panel = view.SettingsPanel;
            Title(panel, "Title", "Cài đặt", 0, 124, 368, 60, 48, Dark);
            Round(Box(panel, "Divider", 0, 79, 345, 2, Ochre));
            Label(panel, "Sound Label", "Hiệu ứng", -83, 40, 218, 48, 26, Dark);
            Label(panel, "Music Label", "Nhạc nền", -83, -37, 218, 48, 26, Dark);
            view.Sound = Control(panel, "Sound", "Bật", 115, 40, 121, 54, true);
            view.Music = Control(panel, "Music", "Bật", 115, -37, 121, 54, true);
            view.SoundState = view.Sound.GetComponentInChildren<Text>();
            view.MusicState = view.Music.GetComponentInChildren<Text>();
            view.CloseSettings = Control(panel, "Close", "Đóng", 0, -118, 224, 56);
        }

        private static Image ArtCard(Transform parent, string name, float y, float width, float height, Sprite sprite)
        {
            Round(Box(parent, $"{name} Shadow", 0, y - 10, width + 8, height + 8, Wood));
            Round(Box(parent, $"{name} Frame", 0, y, width + 8, height + 8, Ochre));
            var mask = Round(Box(parent, name, 0, y, width, height, Color.white));
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var image = Box(mask.transform, "Illustration", 0, 0, width, height, Color.white);
            image.sprite = sprite;
            image.preserveAspect = true;
            return image;
        }

        private static Image Round(Image image)
        {
            return Round(image, image.color);
        }

        private static Image Round(Image image, Color color)
        {
            image.sprite = art.RoundedSurface;
            image.type = Image.Type.Sliced;
            image.color = color;
            return image;
        }

        private static RectTransform Screen(Transform parent, string name)
        {
            var screen = Rect(parent, name, 0, 0, 540, 960);
            screen.gameObject.AddComponent<CanvasGroup>();
            return screen;
        }

        private static void InstallAudio(GardenView view)
        {
            var audio = view.gameObject.AddComponent<GardenAudio>();
            audio.SoundSource = AudioChannel(view.transform, "Sound");
            audio.MusicSource = AudioChannel(view.transform, "Music");
            audio.SoundSource.volume = 0.58f;
            audio.MusicSource.volume = 0.28f;
            audio.MusicSource.loop = true;
            audio.MusicSource.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Garden/Audio/GardenTheme.wav");
            var audioSettings = new SerializedObject(audio);
            var cues = audioSettings.FindProperty("cues");
            var names = Enum.GetNames(typeof(GardenCue));
            cues.arraySize = names.Length;
            for (var index = 0; index < names.Length; index++)
                cues.GetArrayElementAtIndex(index).objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/_Garden/Audio/{names[index]}.wav");
            audioSettings.ApplyModifiedPropertiesWithoutUndo();
        }

        private static AudioSource AudioChannel(Transform parent, string name)
        {
            var channel = new GameObject(name, typeof(AudioSource)).GetComponent<AudioSource>();
            channel.transform.SetParent(parent, false);
            channel.playOnAwake = false;
            channel.spatialBlend = 0;
            return channel;
        }

        internal static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        internal static Image Box(Transform parent, string name, float x, float y, float width, float height, Color color)
        {
            var image = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        internal static Text Label(Transform parent, string name, string content, float x, float y,
            float width, float height, int size, Color color)
        {
            var label = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Text>();
            label.font = bodyFont;
            label.text = content;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        private static Text Title(Transform parent, string name, string content, float x, float y,
            float width, float height, int size, Color color)
        {
            var label = Label(parent, name, content, x, y, width, height, size, color);
            label.font = titleFont;
            return label;
        }

        private static Button Control(Transform parent, string name, string caption, float x, float y,
            float width, float height, bool secondary = false)
        {
            var image = Round(Box(parent, name, x, y, width, height, secondary ? Soft : Leaf));
            var edge = Round(Box(image.transform, "Button Lip", 0, -height / 2 + 6, width - 10, 4,
                secondary ? new Color32(186, 198, 144, 255) : new Color32(33, 67, 45, 255)));
            edge.transform.SetAsFirstSibling();
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            image.gameObject.AddComponent<GardenPressMotion>();
            Label(image.transform, "Label", caption, 0, 1, width - 14, height, secondary ? 21 : 25,
                secondary ? Dark : Cream);
            return button;
        }

        public static void VerifyWireframe()
        {
            var scene = SceneManager.GetActiveScene();
            var view = scene.GetRootGameObjects()
                .Select(root => root.GetComponent<GardenView>())
                .FirstOrDefault(candidate => candidate != null);
            Check(view != null && view.Frame.sizeDelta == new Vector2(540, 960), "Missing portrait frame.");
            Check(view.Home.gameObject.activeSelf && !view.Game.gameObject.activeSelf &&
                  !view.Result.gameObject.activeSelf && !view.SettingsOverlay.gameObject.activeSelf,
                "Startup should display only Home.");
            Check(view.Slots.Length == 7 && view.Slots.All(slot => slot != null), "Tray must have seven slots.");
            Check(view.Slots.Zip(view.Slots.Skip(1), (left, right) =>
                right.anchoredPosition.x - left.anchoredPosition.x >= left.sizeDelta.x).All(fits => fits),
                "Tray slots overlap.");

            var buttons = new[] { view.Play, view.HomeSettings, view.GameSettings, view.Replay, view.ReturnHome,
                view.Sound, view.Music, view.CloseSettings };
            Check(buttons.All(button => button != null && button.targetGraphic != null &&
                ((RectTransform)button.transform).sizeDelta.y >= 44), "Missing button or undersized hit target.");
            Check(view.SettingsOverlay.GetComponent<Image>().raycastTarget, "Settings must block clicks behind it.");
            Check(scene.GetRootGameObjects().Any(root => root.GetComponent<InputSystemUIInputModule>() != null),
                "UI input module missing.");
            Check(EditorBuildSettings.scenes.Any(entry => entry.enabled && entry.path == ScenePath),
                "Main is missing from the build settings.");
            Debug.Log("VUONMAM_GATE_1: portrait wireframe, 7 slots, 8 controls, modal blocker, scene registration.");
        }

        internal static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
