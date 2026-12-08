using UnityEngine;

namespace ArrowPuzzle
{
    public sealed class UIManager : MonoBehaviour
    {
        [SerializeField] private HomeView home;
        [SerializeField] private InGameView inGame;
        [SerializeField] private GameStatusView status;

        public HomeView Home => home;
        public InGameView InGame => inGame;
        public GameStatusView Status => status;

        public void Show(GameScreen screen)
        {
            home.gameObject.SetActive(screen == GameScreen.Home);
            inGame.gameObject.SetActive(screen == GameScreen.Playing);
            status.gameObject.SetActive(screen == GameScreen.Won || screen == GameScreen.Lost);
        }
    }
}
