using System;
using System.Linq;
using UnityEngine;

namespace SproutPuzzle
{
    public enum TileKind { Strawberry, Carrot, Mushroom, Grape, Blueberry, Corn, Broccoli, Pumpkin }

    public readonly struct TilePlacement
    {
        public readonly int Id;
        public readonly TileKind Kind;
        public readonly int[] CoverIds;
        public readonly Vector2 Position;

        public TilePlacement(int id, TileKind kind, int[] coverIds, Vector2 position)
        {
            Id = id;
            Kind = kind;
            CoverIds = coverIds;
            Position = position;
        }
    }

    [CreateAssetMenu(menuName = "Sprout Garden/Level Definition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        public const float TileSize = 70;

        [Serializable]
        private struct Cell
        {
            public TileKind Kind;
            public Vector2 Position;
            public bool Upper;
        }

        [SerializeField] private Cell[] cells = Array.Empty<Cell>();
        [SerializeField, HideInInspector] private string[] rows = { "BGHCAA", "BCDHAB", "DEGFCD", "EFGHEF" };

        public TilePlacement[] Layout()
        {
            var tiles = cells != null && cells.Length > 0 ? PositionedLayout() : LegacyLayout();
            if (tiles.GroupBy(tile => tile.Kind).Count(group => group.Count() == 3) != 8)
                throw new InvalidOperationException("The layout needs exactly three tiles of each kind.");
            return tiles;
        }

        private TilePlacement[] PositionedLayout()
        {
            // Keep lower tiles first so Unity's sibling order matches the coverage rules.
            var ordered = cells.OrderBy(cell => cell.Upper).ToArray();
            if (ordered.Length != 24)
                throw new InvalidOperationException("A garden layout needs 24 tiles.");

            var tiles = new TilePlacement[ordered.Length];
            for (var id = 0; id < ordered.Length; id++)
            {
                var cell = ordered[id];
                var covers = cell.Upper ? Array.Empty<int>() : Enumerable.Range(id + 1, ordered.Length - id - 1)
                    .Where(index => ordered[index].Upper && Overlaps(cell.Position, ordered[index].Position))
                    .ToArray();
                tiles[id] = new TilePlacement(id, cell.Kind, covers, cell.Position);
            }
            return tiles;
        }

        private static bool Overlaps(Vector2 first, Vector2 second) =>
            Mathf.Abs(first.x - second.x) < TileSize && Mathf.Abs(first.y - second.y) < TileSize;

        private TilePlacement[] LegacyLayout()
        {
            if (rows == null || rows.Length != 4)
                throw new InvalidOperationException("A garden bed needs four rows.");

            var tiles = new TilePlacement[24];
            for (var row = 0; row < rows.Length; row++)
            {
                var codes = rows[row];
                if (codes == null || codes.Length != 6 || codes.Any(code => code < 'A' || code > 'H'))
                    throw new InvalidOperationException($"Row {row + 1} must define four lower and two upper tiles.");

                var y = (1.5f - row) * 104;
                for (var column = 0; column < 4; column++)
                {
                    var id = row * 4 + column;
                    tiles[id] = new TilePlacement(id, (TileKind)(codes[column] - 'A'), new[] { 16 + row * 2 + column / 2 },
                        new Vector2((column - 1.5f) * 88, y));
                }

                for (var column = 0; column < 2; column++)
                {
                    var id = 16 + row * 2 + column;
                    tiles[id] = new TilePlacement(id, (TileKind)(codes[column + 4] - 'A'), Array.Empty<int>(),
                        new Vector2((column * 2 - 1) * 88, y + 23));
                }
            }

            return tiles;
        }
    }
}
