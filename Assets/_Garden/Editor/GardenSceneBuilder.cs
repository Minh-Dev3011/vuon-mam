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
        internal const string ScenePath = "Assets/Scenes/Main.unity";
        internal const string LevelPath = "Assets/_Garden/Data/Harvest.asset";
        internal const string TilePrefabPath = "Assets/_Garden/Prefabs/CropTile.prefab";

        [MenuItem("Sprout Garden/Rebuild Main Scene")]
        public static void Build()
        {
            EnsureFolder("Data");
            var art = GardenArtBuilder.GetOrCreate();
            var layout = CreateLayout(art);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = GardenSceneLayout.Dark;

            var canvas = new GameObject("Garden Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(GardenView));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540, 960);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var view = canvas.GetComponent<GardenView>();
            layout.BuildScreens(view);
            InstallAudio(view);
            view.gameObject.AddComponent<GardenEffects>();
            InstallGameplay(view, layout);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Main scene could not be saved.");
            GardenChecks.VerifyScene();
        }

        public static void RebuildHome()
        {
            EnsureFolder("Data");
            var art = GardenArtBuilder.GetOrCreate();
            var layout = CreateLayout(art);
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var view = GetView(scene);
            GardenChecks.Check(view != null, "Main is missing its GardenView.");
            for (var index = view.Home.childCount - 1; index >= 0; index--)
                UnityEngine.Object.DestroyImmediate(view.Home.GetChild(index).gameObject);
            layout.BuildHome(view);
            GardenChecks.VerifyScene();
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Main could not be saved after rebuilding Home.");
        }

        private static GardenSceneLayout CreateLayout(GardenArt art)
        {
            var titleFont = AssetDatabase.LoadAssetAtPath<Font>($"{GardenArtBuilder.ArtFolder}/Fonts/Fraunces.ttf");
            var bodyFont = AssetDatabase.LoadAssetAtPath<Font>($"{GardenArtBuilder.ArtFolder}/Fonts/BeVietnamPro-Medium.ttf");
            return new GardenSceneLayout(art, titleFont, bodyFont);
        }

        private static void InstallGameplay(GardenView view, GardenSceneLayout layout)
        {
            var tilePrefab = SaveTilePrefab(layout);
            var level = AssetDatabase.LoadAssetAtPath<GardenLevel>(LevelPath);
            if (level == null)
            {
                level = ScriptableObject.CreateInstance<GardenLevel>();
                AssetDatabase.CreateAsset(level, LevelPath);
            }
            var art = AssetDatabase.LoadAssetAtPath<GardenArt>(GardenArtBuilder.ArtPath);
            var game = new SerializedObject(view.gameObject.AddComponent<GardenGame>());
            game.FindProperty("level").objectReferenceValue = level;
            game.FindProperty("tilePrefab").objectReferenceValue = tilePrefab;
            game.FindProperty("art").objectReferenceValue = art;
            game.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static GardenTileView SaveTilePrefab(GardenSceneLayout layout)
        {
            EnsureFolder("Prefabs");
            var tile = layout.CreateTile();
            try
            {
                var prefab = PrefabUtility.SaveAsPrefabAsset(tile.gameObject, TilePrefabPath);
                if (prefab == null)
                    throw new InvalidOperationException("The crop tile prefab could not be saved.");
                return prefab.GetComponent<GardenTileView>();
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

        internal static GardenView GetView(Scene scene) => scene.GetRootGameObjects()
            .Select(root => root.GetComponent<GardenView>())
            .FirstOrDefault(candidate => candidate != null);
    }
}
