using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SproutPuzzle.Editor
{
    public static class PuzzleValidation
    {
        internal const int BlockedTile = 1;
        internal static readonly int[] WinningRoute =
            { 8, 10, 14, 9, 13, 0, 15, 19, 3, 12, 22, 2, 11, 18, 1, 16, 20, 5, 17, 21, 4, 23, 6, 7 };
        internal static readonly int[] LosingRoute = { 8, 9, 15, 11, 16, 12, 17 };
        private static readonly int[] SeventhSlotMatch = { 8, 9, 15, 11, 16, 10, 14 };

        public static void VerifyGameplay()
        {
            var level = AssetDatabase.LoadAssetAtPath<LevelDefinition>(MainSceneBuilder.LevelPath);
            var layout = level.Layout();
            var round = new TileMatchRound(layout);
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

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MainSceneBuilder.TilePrefabPath);
            Check(prefab != null, "The crop tile prefab is missing.");
            CheckScriptReferences(prefab);
            var tile = prefab.GetComponent<CropTileView>();
            Check(tile != null && tile.Button != null && tile.Surface != null && tile.Artwork != null,
                "Reusable tile prefab is incomplete.");
            Debug.Log("VUONMAM_GATE_2: win, lose, seventh-slot match, covered and duplicate input, tile prefab.");
        }

        private static TileMatchRound Play(TilePlacement[] layout, int[] route, out TileMove move)
        {
            var round = new TileMatchRound(layout);
            move = default;
            foreach (var id in route)
                Check(round.TryPick(id, out move), $"Route rejected tile {id}.");
            return round;
        }

        public static void VerifyScene()
        {
            var scene = SceneManager.GetActiveScene();
            foreach (var root in scene.GetRootGameObjects())
                CheckScriptReferences(root);
            var view = MainSceneBuilder.GetView(scene);
            Check(PlayerSettings.productName == "Sprout Garden", "The Unity product name must match the Home wordmark.");
            Check(view != null && view.Frame.sizeDelta == new Vector2(540, 960), "Missing portrait frame.");
            var game = view.GetComponent<RoundController>();
            Check(game != null, "Main is missing its round controller.");
            using var setup = new SerializedObject(game);
            Check(setup.FindProperty("level").objectReferenceValue is LevelDefinition &&
                setup.FindProperty("tilePrefab").objectReferenceValue is CropTileView &&
                setup.FindProperty("art").objectReferenceValue is GameArtCatalog,
                "The round controller must reference its level, tile prefab and art.");
            Check(view.Home.gameObject.activeSelf && !view.Game.gameObject.activeSelf &&
                  !view.Result.gameObject.activeSelf && !view.SettingsOverlay.gameObject.activeSelf,
                "Startup should display only Home.");
            Check(view.Slots.Length == TileMatchRound.TrayCapacity && view.Slots.All(slot => slot != null),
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
            var homeArt = AssetDatabase.LoadAssetAtPath<GameArtCatalog>(GameArtImporter.ArtPath);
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
            Check(EditorBuildSettings.scenes.Any(entry => entry.enabled && entry.path == MainSceneBuilder.ScenePath),
                "Main is missing from the build settings.");
            Debug.Log("VUONMAM_GATE_1: portrait wireframe, 7 slots, 8 controls, modal blocker, scene registration.");
        }

        private static void CheckScriptReferences(GameObject root)
        {
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0,
                    $"{child.name} has a missing script.");
        }

        internal static void VerifyArt()
        {
            var art = AssetDatabase.LoadAssetAtPath<GameArtCatalog>(GameArtImporter.ArtPath);
            var expected = Enum.GetNames(typeof(TileKind));
            Check(art.Crops.Select(sprite => sprite.name).SequenceEqual(expected) &&
                art.Crops.All(sprite => sprite.rect.width > 350 && sprite.rect.height > 350 &&
                    AssetDatabase.GetAssetPath(sprite).EndsWith("/Rain-Crops.png", StringComparison.Ordinal)),
                "Each crop needs its own correctly sliced sprite.");
            Check(art.Illustration.rect.width > 1000 &&
                art.RoundedSurface.border.x > 0 && art.RainBackground.rect.height > 1500 &&
                art.SettingsIcon != null, "Illustration, gear or rounded surface was not imported correctly.");
            Check(art.HomeBackground != null && art.HomeBackground.rect.height > 1500 &&
                art.HomeWordmark != null && art.HomeWordmark.rect.width > 1000 &&
                AssetDatabase.GetAssetPath(art.HomeWordmark) == $"{GameArtImporter.ArtFolder}/Sprout-Garden-Wordmark.png",
                "Home needs a portrait background and a separate wordmark.");
            foreach (var file in new[] { "Fraunces.ttf", "BeVietnamPro-Medium.ttf" })
            {
                var font = AssetDatabase.LoadAssetAtPath<Font>($"{GameArtImporter.ArtFolder}/Fonts/{file}");
                Check(font != null && "Play Settings Garden Cleared! Tray Full."
                    .All(character => character == ' ' || font.HasCharacter(character)), $"Missing English UI glyph in {file}.");
            }
            Debug.Log("VUONMAM_GATE_4: eight named crop sprites, large illustration, sliced surfaces, English glyphs.");
        }

        internal static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
