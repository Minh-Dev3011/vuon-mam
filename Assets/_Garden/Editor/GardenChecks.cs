using System.Linq;
using UnityEditor;
using UnityEngine;

namespace VuonMam.Editor
{
    public static class GardenChecks
    {
        internal const string WinningRoute =
            "R1T1 R1T2 R2T1 R2T2 R1L1 R2L1 R3T1 R1L4 R2L2 R3T2 R2L3 R3L1 " +
            "R4T1 R3L2 R4L1 R4T2 R3L4 R4L2 R1L2 R3L3 R4L3 R1L3 R2L4 R4L4";
        internal const string LosingRoute = "R1T1 R2T2 R3T1 R3T2 R4T1 R4T2 R1L2";
        private const string SeventhSlotMatch = "R1T1 R2T2 R3T1 R3T2 R4T1 R1T2 R2T1";

        public static void BuildAndCheckGameplay()
        {
            GardenSceneBuilder.Build();
            VerifyGameplay();
        }

        internal static void VerifyGameplay()
        {
            var level = AssetDatabase.LoadAssetAtPath<GardenLevel>(GardenSceneBuilder.LevelPath);
            var layout = level.Layout();
            var round = new GardenRound(layout);
            var blocked = TileId("R1L2");
            var cover = TileId("R1T1");
            GardenSceneBuilder.Check(round.IsBlocked(blocked) && !round.TryPick(blocked, out _) &&
                round.Remaining == 24 && round.Tray.Count == 0, "Covered tile must reject input.");
            GardenSceneBuilder.Check(round.TryPick(cover, out _) && !round.IsBlocked(blocked) &&
                !round.TryPick(cover, out _), "Cover must expose the lower tile and reject duplicate input.");

            round = Play(layout, WinningRoute, out _);
            GardenSceneBuilder.Check(round.Outcome == RoundOutcome.Won && round.Remaining == 0 &&
                round.Tray.Count == 0, "Winning route did not clear the board and tray.");
            round = Play(layout, LosingRoute, out _);
            GardenSceneBuilder.Check(round.Outcome == RoundOutcome.Lost && round.Tray.Count == 7 &&
                !round.TryPick(TileId("R1T2"), out _), "A full unmatched tray must end the round.");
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

        internal static int TileId(string cell)
        {
            var row = cell[1] - '1';
            var column = cell[3] - '1';
            return cell[2] == 'L' ? row * 4 + column : 16 + row * 2 + column;
        }

        private static GardenRound Play(GardenTile[] layout, string route, out GardenMove move)
        {
            var round = new GardenRound(layout);
            move = default;
            foreach (var cell in route.Split(' '))
                GardenSceneBuilder.Check(round.TryPick(TileId(cell), out move), $"Route rejected tile {cell}.");
            return round;
        }
    }
}
