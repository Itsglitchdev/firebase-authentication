using System;

namespace ArrowPuzzle
{
    public sealed class UIFlowController : IDisposable
    {
        private readonly UIManager ui;
        private readonly EventBus events;
        private readonly HomePresenter home;
        private readonly InGamePresenter inGame;
        private readonly GameStatusPresenter status;

        public UIFlowController(UIManager ui, EventBus events)
        {
            this.ui = ui;
            this.events = events;
            home = new HomePresenter(ui.Home, events);
            inGame = new InGamePresenter(ui.InGame, events);
            status = new GameStatusPresenter(ui.Status, events);
            events.Subscribe<GameState>(Render);
        }

        private void Render(GameState state)
        {
            switch (state.Screen)
            {
                case GameScreen.Home: home.Render(state); break;
                case GameScreen.Playing: inGame.Render(state); break;
                default: status.Render(state); break;
            }
            ui.Show(state.Screen);
        }

        public void Dispose()
        {
            events.Unsubscribe<GameState>(Render);
            home.Dispose();
            inGame.Dispose();
            status.Dispose();
        }
    }
}
