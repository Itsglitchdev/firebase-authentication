using System;
using UnityEngine;

namespace ArrowPuzzle
{
    public sealed class GameplayController : IDisposable
    {
        private readonly EventBus events;
        private readonly IProgressSaveService save;
        private readonly LevelLayout[] levels;
        private readonly int maxLives;
        private int completed;
        private int levelNumber;
        private int lives;
        private GameScreen screen;
        private LevelBoard board;

        public GameplayController(EventBus events, IProgressSaveService save, LevelLayout[] levels, int maxLives)
        {
            this.events = events;
            this.save = save;
            this.levels = levels;
            this.maxLives = maxLives;
            completed = Mathf.Clamp(save.LoadCompletedLevels(), 0, levels.Length);
            events.Subscribe<GameAction>(HandleAction);
            events.Subscribe<CellPressed>(HandleCell);
        }

        public void ShowHome()
        {
            board = null;
            levelNumber = Mathf.Min(completed + 1, levels.Length);
            events.Publish(new BoardClosed());
            Show(GameScreen.Home);
        }

        private void HandleAction(GameAction action)
        {
            switch (action)
            {
                case GameAction.Play when screen == GameScreen.Home:
                case GameAction.Restart when screen == GameScreen.Playing || screen == GameScreen.Lost:
                    StartLevel();
                    break;
                case GameAction.Next when screen == GameScreen.Won && levelNumber < levels.Length:
                    levelNumber++;
                    StartLevel();
                    break;
                case GameAction.Home when screen == GameScreen.Won || screen == GameScreen.Lost:
                    ShowHome();
                    break;
            }
        }

        private void StartLevel()
        {
            var layout = levels[levelNumber - 1];
            board = new LevelBoard(layout);
            lives = maxLives;
            // Show the canvas first so the world board can fit to its actual screen bounds.
            Show(GameScreen.Playing);
            events.Publish(new BoardOpened(layout));
        }

        private void HandleCell(CellPressed press)
        {
            if (screen != GameScreen.Playing) return;
            var head = board.HeadAt(press.Cell);
            var result = board.Tap(head);
            if (result == TapResult.Empty) return;

            events.Publish(new ArrowResolved(head, result == TapResult.Escaped));
            if (result == TapResult.Blocked)
            {
                lives--;
                Show(lives == 0 ? GameScreen.Lost : GameScreen.Playing);
            }
            else if (board.IsCleared)
            {
                completed = Mathf.Max(completed, levelNumber);
                save.SaveCompletedLevels(completed);
                Show(GameScreen.Won);
            }
        }

        private void Show(GameScreen next)
        {
            screen = next;
            events.Publish(new GameState(screen, levelNumber, levels.Length, lives, completed == levels.Length));
        }

        public void Dispose()
        {
            events.Unsubscribe<GameAction>(HandleAction);
            events.Unsubscribe<CellPressed>(HandleCell);
        }
    }
}
