using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VuonMam.Editor
{
    public static class GardenChecks
    {
        internal const int BlockedTile = 1;
        internal static readonly int[] WinningRoute =
            { 8, 10, 14, 9, 13, 0, 15, 19, 3, 12, 22, 2, 11, 18, 1, 16, 20, 5, 17, 21, 4, 23, 6, 7 };
        internal static readonly int[] LosingRoute = { 8, 9, 15, 11, 16, 12, 17 };
        private static readonly int[] SeventhSlotMatch = { 8, 9, 15, 11, 16, 10, 14 };

        public static void BuildAndCheckGameplay()
        {
            GardenSceneBuilder.Build();
            VerifyGameplay();
        }

        public static void VerifyGameplay()
        {
            var level = AssetDatabase.LoadAssetAtPath<GardenLevel>(GardenSceneBuilder.LevelPath);
            var layout = level.Layout();
            var round = new GardenRound(layout);
            var covers = layout[BlockedTile].CoverIds;
            Check(covers.Length == 4 && round.IsBlocked(BlockedTile) &&
                !round.TryPick(BlockedTile, out _) &&
                round.Remaining == 24 && round.Tray.Count == 0, "Covered tile must reject input.");
            foreach (var cover in covers.Take(covers.Length - 1))
                Check(round.TryPick(cover, out _) && round.IsBlocked(BlockedTile) &&
                    !round.TryPick(cover, out _), "A lower tile must wait for every upper tile.");
            Check(round.TryPick(covers.Last(), out _) && !round.IsBlocked(BlockedTile),
                "Clearing the last cover must expose the lower tile.");

            round = Play(layout, WinningRoute, out _);
            Check(round.Outcome == RoundOutcome.Won && round.Remaining == 0 &&
                round.Tray.Count == 0, "Winning route did not clear the board and tray.");
            round = Play(layout, LosingRoute, out _);
            Check(round.Outcome == RoundOutcome.Lost && round.Tray.Count == 7 &&
                !round.TryPick(10, out _), "A full unmatched tray must end the round.");
            round = Play(layout, SeventhSlotMatch, out var lastMove);
            Check(lastMove.BeforeMatch.Length == 7 && lastMove.Matched.Length == 3 &&
                round.Outcome == RoundOutcome.Playing &&
                round.Tray.Select(id => layout[id].Kind).SequenceEqual(new[] { TileKind.Carrot, TileKind.Mushroom,
                    TileKind.Grape, TileKind.Blueberry }), "A match on slot seven must clear before defeat is evaluated.");

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GardenSceneBuilder.TilePrefabPath);
            var tile = prefab.GetComponent<GardenTileView>();
            Check(tile.Button != null && tile.Surface != null && tile.Artwork != null,
                "Reusable tile prefab is incomplete.");
            Debug.Log("VUONMAM_GATE_2: win, lose, seventh-slot match, covered and duplicate input, tile prefab.");
        }

        private static GardenRound Play(GardenTile[] layout, int[] route, out GardenMove move)
        {
            var round = new GardenRound(layout);
            move = default;
            foreach (var id in route)
                Check(round.TryPick(id, out move), $"Route rejected tile {id}.");
            return round;
        }

        public static void VerifyScene()
        {
            var scene = SceneManager.GetActiveScene();
            var view = GardenSceneBuilder.GetView(scene);
            Check(PlayerSettings.productName == "Sprout Garden", "The Unity product name must match the Home wordmark.");
            Check(view != null && view.Frame.sizeDelta == new Vector2(540, 960), "Missing portrait frame.");
            var game = view.GetComponent<GardenGame>();
            Check(game != null, "Main is missing its round controller.");
            using var setup = new SerializedObject(game);
            Check(setup.FindProperty("level").objectReferenceValue is GardenLevel &&
                setup.FindProperty("tilePrefab").objectReferenceValue is GardenTileView &&
                setup.FindProperty("art").objectReferenceValue is GardenArt,
                "The round controller must reference its level, tile prefab and art.");
            Check(view.Home.gameObject.activeSelf && !view.Game.gameObject.activeSelf &&
                  !view.Result.gameObject.activeSelf && !view.SettingsOverlay.gameObject.activeSelf,
                "Startup should display only Home.");
            Check(view.Slots.Length == GardenRound.TrayCapacity && view.Slots.All(slot => slot != null),
                "Tray must have seven slots.");
            Check(view.Slots.Zip(view.Slots.Skip(1), (left, right) =>
                right.anchoredPosition.x - left.anchoredPosition.x >= left.sizeDelta.x).All(fits => fits),
                "Tray slots overlap.");

            var buttons = new[] { view.Play, view.HomeSettings, view.GameSettings, view.Replay, view.ReturnHome,
                view.Sound, view.Music, view.CloseSettings };
            Check(buttons.All(button => button != null && button.targetGraphic != null &&
                ((RectTransform)button.transform).sizeDelta.y >= 44), "Missing button or undersized hit target.");
            Check(view.SettingsOverlay.GetComponent<Image>().raycastTarget, "Settings must block clicks behind it.");
            Check(view.Game.GetComponentsInChildren<Text>(true).Length == 0,
                "Gameplay must show no title, count or other text.");
            var homeArt = AssetDatabase.LoadAssetAtPath<GardenArt>(GardenArtBuilder.ArtPath);
            Check(homeArt.HomeWordmark != null &&
                view.Home.GetComponentsInChildren<Text>(true).Select(label => label.text)
                    .SequenceEqual(new[] { "Play" }) &&
                view.Home.GetComponentsInChildren<Image>(true).Any(image => image.sprite == homeArt.HomeWordmark),
                "The Home scene needs the wordmark and a single labeled action.");
            Check(view.SettingsPanel.GetComponentsInChildren<Text>(true).Select(label => label.text)
                    .SequenceEqual(new[] { "Settings", "Sound Effects", "Music", "On", "On", "Close" }),
                "The Settings panel must use English labels and default states.");
            Check(view.Result.GetComponentsInChildren<Text>(true).Select(label => label.text)
                    .SequenceEqual(new[] { "Garden Cleared!", "A perfect harvest.", "Play Again", "Home" }),
                "The Result scene must use English labels.");
            Check(scene.GetRootGameObjects().Any(root => root.GetComponent<InputSystemUIInputModule>() != null),
                "UI input module missing.");
            Check(EditorBuildSettings.scenes.Any(entry => entry.enabled && entry.path == GardenSceneBuilder.ScenePath),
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
