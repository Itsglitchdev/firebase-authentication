using UnityEngine;

namespace ArrowPuzzle
{
    public readonly struct ArrowEntity
    {
        public ArrowEntity(Vector2Int cell, Vector2Int direction, System.Collections.Generic.IReadOnlyList<Vector2Int> path)
        {
            Cell = cell;
            Direction = direction;
            Path = path;
        }

        public System.Collections.Generic.IReadOnlyList<Vector2Int> Path { get; }
        public Vector2Int Cell { get; }
        public Vector2Int Direction { get; }
    }
}
