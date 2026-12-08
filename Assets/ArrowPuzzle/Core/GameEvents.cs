using UnityEngine;

namespace ArrowPuzzle
{
    public enum GameAction { Play, Restart, Next, Home }
    public enum GameScreen { Home, Playing, Won, Lost }

    public readonly struct GameState
    {
        public GameState(GameScreen screen, int levelNumber, int levelCount, int lives, bool campaignComplete)
        {
            Screen = screen;
            LevelNumber = levelNumber;
            LevelCount = levelCount;
            Lives = lives;
            CampaignComplete = campaignComplete;
        }

        public GameScreen Screen { get; }
        public int LevelNumber { get; }
        public int LevelCount { get; }
        public int Lives { get; }
        public bool CampaignComplete { get; }
        public bool HasNextLevel => LevelNumber < LevelCount;
    }

    public readonly struct BoardOpened
    {
        public BoardOpened(LevelLayout layout) => Layout = layout;
        public LevelLayout Layout { get; }
    }

    public readonly struct BoardClosed { }

    public readonly struct CellPressed
    {
        public CellPressed(Vector2Int cell) => Cell = cell;
        public Vector2Int Cell { get; }
    }

    public readonly struct ArrowResolved
    {
        public ArrowResolved(Vector2Int cell, bool escaped)
        {
            Cell = cell;
            Escaped = escaped;
        }

        public Vector2Int Cell { get; }
        public bool Escaped { get; }
    }
}
