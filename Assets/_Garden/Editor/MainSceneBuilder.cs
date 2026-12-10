using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SproutPuzzle.Editor
{
    public static class MainSceneBuilder
    {
        internal const string ScenePath = "Assets/Scenes/Main.unity";
        internal const string LevelPath = "Assets/_Garden/Data/Harvest.asset";
        internal const string TilePrefabPath = "Assets/_Garden/Prefabs/CropTile.prefab";

        [MenuItem("Sprout Garden/Rebuild Main Scene")]
        public static void Build()
        {
            EnsureFolder("Data");
            var art = GameArtImporter.GetOrCreate();
            var layout = CreateLayout(art);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = GameUiLayout.Dark;

            var canvas = new GameObject("Garden Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(GameUiReferences));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540, 960);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var view = canvas.GetComponent<GameUiReferences>();
            layout.BuildScreens(view);
            InstallAudio(view);
            view.gameObject.AddComponent<UiParticleEmitter>();
            InstallGameplay(view, layout);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Main scene could not be saved.");
            PuzzleValidation.VerifyScene();
        }

        private static GameUiLayout CreateLayout(GameArtCatalog art)
        {
            var titleFont = AssetDatabase.LoadAssetAtPath<Font>($"{GameArtImporter.ArtFolder}/Fonts/Fraunces.ttf");
            var bodyFont = AssetDatabase.LoadAssetAtPath<Font>($"{GameArtImporter.ArtFolder}/Fonts/BeVietnamPro-Medium.ttf");
            return new GameUiLayout(art, titleFont, bodyFont);
        }

        private static void InstallGameplay(GameUiReferences view, GameUiLayout layout)
        {
            var tilePrefab = SaveTilePrefab(layout);
            var level = AssetDatabase.LoadAssetAtPath<LevelDefinition>(LevelPath);
            if (level == null)
            {
                level = ScriptableObject.CreateInstance<LevelDefinition>();
                AssetDatabase.CreateAsset(level, LevelPath);
            }
            var art = AssetDatabase.LoadAssetAtPath<GameArtCatalog>(GameArtImporter.ArtPath);
            var game = new SerializedObject(view.gameObject.AddComponent<RoundController>());
            game.FindProperty("level").objectReferenceValue = level;
            game.FindProperty("tilePrefab").objectReferenceValue = tilePrefab;
            game.FindProperty("art").objectReferenceValue = art;
            game.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static CropTileView SaveTilePrefab(GameUiLayout layout)
        {
            EnsureFolder("Prefabs");
            var tile = layout.CreateTile();
            try
            {
                var prefab = PrefabUtility.SaveAsPrefabAsset(tile.gameObject, TilePrefabPath);
                if (prefab == null)
                    throw new InvalidOperationException("The crop tile prefab could not be saved.");
                return prefab.GetComponent<CropTileView>();
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(tile.gameObject);
            }
        }

        private static void EnsureFolder(string name)
        {
            if (!AssetDatabase.IsValidFolder($"Assets/_Garden/{name}"))
                AssetDatabase.CreateFolder("Assets/_Garden", name);
        }

        private static void InstallAudio(GameUiReferences view)
        {
            var audio = view.gameObject.AddComponent<AudioCuePlayer>();
            audio.SoundSource = AudioChannel(view.transform, "Sound");
            audio.MusicSource = AudioChannel(view.transform, "Music");
            audio.SoundSource.volume = 0.58f;
            audio.MusicSource.volume = 0.28f;
            audio.MusicSource.loop = true;
            audio.MusicSource.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Garden/Audio/GardenTheme.wav");
            var audioSettings = new SerializedObject(audio);
            var cues = audioSettings.FindProperty("cues");
            var names = Enum.GetNames(typeof(AudioCue));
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

        internal static GameUiReferences GetView(Scene scene) => scene.GetRootGameObjects()
            .Select(root => root.GetComponent<GameUiReferences>())
            .FirstOrDefault(candidate => candidate != null);
    }
}
