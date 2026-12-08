using System;
using System.Linq;
using UnityEngine;

namespace VuonMam
{
    public enum TileKind { Strawberry, Carrot, Mushroom, Grape, Blueberry, Corn, Broccoli, Pumpkin }

    public readonly struct GardenTile
    {
        public readonly int Id;
        public readonly TileKind Kind;
        public readonly int CoverId;
        public readonly Vector2 Position;

        public GardenTile(int id, TileKind kind, int coverId, Vector2 position)
        {
            Id = id;
            Kind = kind;
            CoverId = coverId;
            Position = position;
        }
    }

    [CreateAssetMenu(menuName = "Vườn Mầm/Garden Level")]
    public sealed class GardenLevel : ScriptableObject
    {
        [SerializeField] private string[] rows = { "BGHCAA", "BCDHAB", "DEGFCD", "EFGHEF" };

        public GardenTile[] Layout()
        {
            if (rows == null || rows.Length != 4)
                throw new InvalidOperationException("A garden bed needs four rows.");

            var tiles = new GardenTile[24];
            for (var row = 0; row < rows.Length; row++)
            {
                var codes = rows[row];
                if (codes == null || codes.Length != 6 || codes.Any(code => code < 'A' || code > 'H'))
                    throw new InvalidOperationException($"Row {row + 1} must define four lower and two upper tiles.");

                var y = (1.5f - row) * 104;
                for (var column = 0; column < 4; column++)
                {
                    var id = row * 4 + column;
                    tiles[id] = new GardenTile(id, (TileKind)(codes[column] - 'A'), 16 + row * 2 + column / 2,
                        new Vector2((column - 1.5f) * 88, y));
                }

                for (var column = 0; column < 2; column++)
                {
                    var id = 16 + row * 2 + column;
                    tiles[id] = new GardenTile(id, (TileKind)(codes[column + 4] - 'A'), -1,
                        new Vector2((column * 2 - 1) * 88, y + 23));
                }
            }

            if (tiles.GroupBy(tile => tile.Kind).Count(group => group.Count() == 3) != 8)
                throw new InvalidOperationException("The layout needs exactly three tiles of each kind.");
            return tiles;
        }
    }
}
