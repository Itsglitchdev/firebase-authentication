using System;
using UnityEngine;

namespace ArrowPuzzle
{
    [CreateAssetMenu(menuName = "Arrow Puzzle/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [SerializeField] private TextAsset levels;
        [SerializeField, Min(1)] private int maxLives = 3;
        public int MaxLives => maxLives;

        public LevelLayout[] LoadLevels()
        {
            var definitions = levels.text.Replace("\r", "").Trim().Split(
                new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
            var layouts = new LevelLayout[definitions.Length];
            for (int index = 0; index < definitions.Length; index++)
                layouts[index] = new LevelLayout(definitions[index].Split('\n'));
            if (layouts.Length == 0) throw new InvalidOperationException("Add at least one puzzle level.");
            return layouts;
        }
    }
}
