using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle
{
    public sealed class LevelLayout
    {
        public LevelLayout(string[] rows)
        {
            Width = rows[0].Length;
            Height = rows.Length;
            var arrows = new List<ArrowEntity>();
            for (int row = 0; row < Height; row++)
            {
                if (rows[row].Length != Width)
                    throw new ArgumentException("Each row in a puzzle must have the same width.");
                for (int column = 0; column < Width; column++)
                {
                    char symbol = rows[row][column];
                    if (symbol == '.' || "udlr".Contains(symbol)) continue;
                    var direction = symbol switch
                    {
                        '^' => Vector2Int.up,
                        '>' => Vector2Int.right,
                        'v' => Vector2Int.down,
                        '<' => Vector2Int.left,
                        _ => throw new ArgumentException($"Unknown arrow symbol '{symbol}'.")
                    };
                    var head = new Vector2Int(column, Height - row - 1);
                    var path = new List<Vector2Int> { head };
                    var cursor = head;
                    // Body symbols point to the next cell toward the arrowhead.
                    while (true)
                    {
                        if (PointsTo(cursor + Vector2Int.left, 'r')) cursor += Vector2Int.left;
                        else if (PointsTo(cursor + Vector2Int.right, 'l')) cursor += Vector2Int.right;
                        else if (PointsTo(cursor + Vector2Int.down, 'u')) cursor += Vector2Int.down;
                        else if (PointsTo(cursor + Vector2Int.up, 'd')) cursor += Vector2Int.up;
                        else break;
                        path.Add(cursor);
                    }
                    arrows.Add(new ArrowEntity(head, direction, path.AsReadOnly()));
                }
            }
            if (arrows.Count == 0) throw new ArgumentException("A puzzle must contain at least one arrow.");
            Arrows = arrows.AsReadOnly();

            bool PointsTo(Vector2Int cell, char symbol) =>
                cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height &&
                rows[Height - 1 - cell.y][cell.x] == symbol;
        }

        public int Width { get; }
        public int Height { get; }
        public IReadOnlyList<ArrowEntity> Arrows { get; }
    }
}
