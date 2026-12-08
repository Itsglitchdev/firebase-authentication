using UnityEngine;

namespace ArrowPuzzle
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private UIManager ui;
        [SerializeField] private InputManager input;
        [SerializeField] private GameplayBoard board;

        private GameplayController gameplay;
        private UIFlowController flow;

        private void Awake()
        {
            var levels = config.LoadLevels();
            var events = new EventBus();
            board.Bind(events);
            input.Bind(events, board);
            flow = new UIFlowController(ui, events);
            gameplay = new GameplayController(events, new ProgressSaveService(), levels, config.MaxLives);
        }

        private void Start() => gameplay.ShowHome();

        private void OnDestroy()
        {
            gameplay?.Dispose();
            flow?.Dispose();
        }
    }
}
