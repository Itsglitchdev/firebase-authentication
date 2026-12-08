using System;

namespace ArrowPuzzle
{
    public sealed class HomePresenter : IDisposable
    {
        private readonly IHomeView view;
        private readonly EventBus events;

        public HomePresenter(IHomeView view, EventBus events)
        {
            this.view = view;
            this.events = events;
            view.PlayRequested += Play;
        }

        public void Render(GameState state) => view.Render(state.LevelNumber, state.LevelCount, state.CampaignComplete);
        private void Play() => events.Publish(GameAction.Play);
        public void Dispose() => view.PlayRequested -= Play;
    }

    public sealed class InGamePresenter : IDisposable
    {
        private readonly IInGameView view;
        private readonly EventBus events;

        public InGamePresenter(IInGameView view, EventBus events)
        {
            this.view = view;
            this.events = events;
            view.RestartRequested += Restart;
        }

        public void Render(GameState state) => view.Render(state.LevelNumber, state.Lives);
        private void Restart() => events.Publish(GameAction.Restart);
        public void Dispose() => view.RestartRequested -= Restart;
    }

    public sealed class GameStatusPresenter : IDisposable
    {
        private readonly IGameStatusView view;
        private readonly EventBus events;

        public GameStatusPresenter(IGameStatusView view, EventBus events)
        {
            this.view = view;
            this.events = events;
            view.HomeRequested += Home;
            view.RestartRequested += Restart;
            view.NextRequested += Next;
        }

        public void Render(GameState state)
        {
            bool won = state.Screen == GameScreen.Won;
            string title = won ? "Level cleared" : "Out of lives";
            string detail = won && !state.HasNextLevel ? $"All {state.LevelCount} puzzles cleared" : $"Level {state.LevelNumber:00}";
            view.Render(title, detail, restart: !won, next: won && state.HasNextLevel);
        }

        private void Home() => events.Publish(GameAction.Home);
        private void Restart() => events.Publish(GameAction.Restart);
        private void Next() => events.Publish(GameAction.Next);

        public void Dispose()
        {
            view.HomeRequested -= Home;
            view.RestartRequested -= Restart;
            view.NextRequested -= Next;
        }
    }
}
