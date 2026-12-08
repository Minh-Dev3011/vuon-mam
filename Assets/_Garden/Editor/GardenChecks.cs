using System.Linq;
using UnityEditor;
using UnityEngine;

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
            GardenSceneBuilder.Check(covers.Length == 4 && round.IsBlocked(BlockedTile) &&
                !round.TryPick(BlockedTile, out _) &&
                round.Remaining == 24 && round.Tray.Count == 0, "Covered tile must reject input.");
            foreach (var cover in covers.Take(covers.Length - 1))
                GardenSceneBuilder.Check(round.TryPick(cover, out _) && round.IsBlocked(BlockedTile) &&
                    !round.TryPick(cover, out _), "A lower tile must wait for every upper tile.");
            GardenSceneBuilder.Check(round.TryPick(covers.Last(), out _) && !round.IsBlocked(BlockedTile),
                "Clearing the last cover must expose the lower tile.");

            round = Play(layout, WinningRoute, out _);
            GardenSceneBuilder.Check(round.Outcome == RoundOutcome.Won && round.Remaining == 0 &&
                round.Tray.Count == 0, "Winning route did not clear the board and tray.");
            round = Play(layout, LosingRoute, out _);
            GardenSceneBuilder.Check(round.Outcome == RoundOutcome.Lost && round.Tray.Count == 7 &&
                !round.TryPick(10, out _), "A full unmatched tray must end the round.");
            round = Play(layout, SeventhSlotMatch, out var lastMove);
            GardenSceneBuilder.Check(lastMove.BeforeMatch.Length == 7 && lastMove.Matched.Length == 3 &&
                round.Outcome == RoundOutcome.Playing &&
                round.Tray.Select(id => layout[id].Kind).SequenceEqual(new[] { TileKind.Carrot, TileKind.Mushroom,
                    TileKind.Grape, TileKind.Blueberry }), "A match on slot seven must clear before defeat is evaluated.");

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Garden/Prefabs/CropTile.prefab");
            var tile = prefab.GetComponent<GardenTileView>();
            GardenSceneBuilder.Check(tile.Button != null && tile.Surface != null && tile.Artwork != null,
                "Reusable tile prefab is incomplete.");
            Debug.Log("VUONMAM_GATE_2: win, lose, seventh-slot match, covered and duplicate input, tile prefab.");
        }

        private static GardenRound Play(GardenTile[] layout, int[] route, out GardenMove move)
        {
            var round = new GardenRound(layout);
            move = default;
            foreach (var id in route)
                GardenSceneBuilder.Check(round.TryPick(id, out move), $"Route rejected tile {id}.");
            return round;
        }
    }
}
