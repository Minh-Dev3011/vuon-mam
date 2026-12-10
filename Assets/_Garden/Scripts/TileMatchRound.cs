using System;
using System.Collections.Generic;

namespace SproutPuzzle
{
    public enum RoundOutcome { Playing, Won, Lost }

    public readonly struct TileMove
    {
        public readonly int[] BeforeMatch;
        public readonly int[] Matched;

        public TileMove(int[] beforeMatch, int[] matched)
        {
            BeforeMatch = beforeMatch;
            Matched = matched;
        }
    }

    public sealed class TileMatchRound
    {
        public const int TrayCapacity = 7;
        private readonly TilePlacement[] tiles;
        private readonly bool[] onBoard;
        private readonly List<int> tray = new(TrayCapacity);

        public IReadOnlyList<int> Tray => tray;
        public int Remaining { get; private set; }
        public RoundOutcome Outcome { get; private set; }

        public TileMatchRound(TilePlacement[] layout)
        {
            tiles = layout;
            onBoard = new bool[tiles.Length];
            Array.Fill(onBoard, true);
            Remaining = tiles.Length;
        }

        public bool IsOnBoard(int id) => id >= 0 && id < onBoard.Length && onBoard[id];

        public bool IsBlocked(int id)
        {
            if (!IsOnBoard(id))
                return false;
            foreach (var cover in tiles[id].CoverIds)
                if (IsOnBoard(cover))
                    return true;
            return false;
        }

        public bool TryPick(int id, out TileMove move)
        {
            move = default;
            if (Outcome != RoundOutcome.Playing || !IsOnBoard(id) || IsBlocked(id))
                return false;

            var kind = tiles[id].Kind;
            var lastMatch = tray.FindLastIndex(candidate => tiles[candidate].Kind == kind);
            var position = lastMatch < 0 ? tray.Count : lastMatch + 1;
            tray.Insert(position, id);
            onBoard[id] = false;
            Remaining--;

            var beforeMatch = tray.ToArray();
            var matched = Array.Empty<int>();
            if (position >= 2 && tiles[tray[position - 2]].Kind == kind &&
                tiles[tray[position - 1]].Kind == kind)
            {
                matched = new[] { tray[position - 2], tray[position - 1], id };
                tray.RemoveRange(position - 2, 3);
            }

            move = new TileMove(beforeMatch, matched);
            if (Remaining == 0 && tray.Count == 0)
                Outcome = RoundOutcome.Won;
            else if (tray.Count == TrayCapacity)
                Outcome = RoundOutcome.Lost;
            return true;
        }
    }
}
