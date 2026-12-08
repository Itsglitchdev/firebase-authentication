using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle
{
    public enum TapResult { Empty, Blocked, Escaped }

    public sealed class LevelBoard
    {
        private readonly LevelLayout layout;
        private readonly Dictionary<Vector2Int, ArrowEntity> remaining = new Dictionary<Vector2Int, ArrowEntity>();

        public LevelBoard(LevelLayout layout)
        {
            this.layout = layout;
            foreach (var arrow in layout.Arrows)
                foreach (var cell in arrow.Path) remaining.Add(cell, arrow);
        }

        public bool IsCleared => remaining.Count == 0;

        public Vector2Int HeadAt(Vector2Int cell) => remaining.TryGetValue(cell, out var arrow) ? arrow.Cell : cell;

        public TapResult Tap(Vector2Int cell)
        {
            if (!remaining.TryGetValue(cell, out var arrow)) return TapResult.Empty;
            for (var next = arrow.Cell + arrow.Direction; Contains(next); next += arrow.Direction)
                if (remaining.ContainsKey(next)) return TapResult.Blocked;

            foreach (var segment in arrow.Path) remaining.Remove(segment);
            return TapResult.Escaped;
        }

        private bool Contains(Vector2Int cell) =>
            cell.x >= 0 && cell.x < layout.Width && cell.y >= 0 && cell.y < layout.Height;
    }
}
