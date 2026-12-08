using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowPuzzle
{
    public sealed class GameStatusView : MonoBehaviour, IGameStatusView
    {
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private Button homeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button nextButton;

        public event Action HomeRequested;
        public event Action RestartRequested;
        public event Action NextRequested;

        private void OnEnable()
        {
            homeButton.onClick.AddListener(RequestHome);
            restartButton.onClick.AddListener(RequestRestart);
            nextButton.onClick.AddListener(RequestNext);
        }

        private void OnDisable()
        {
            homeButton.onClick.RemoveListener(RequestHome);
            restartButton.onClick.RemoveListener(RequestRestart);
            nextButton.onClick.RemoveListener(RequestNext);
        }

        private void RequestHome() => HomeRequested?.Invoke();
        private void RequestRestart() => RestartRequested?.Invoke();
        private void RequestNext() => NextRequested?.Invoke();

        public void Render(string title, string detail, bool restart, bool next)
        {
            statusLabel.text = title;
            levelLabel.text = detail;
            restartButton.gameObject.SetActive(restart);
            nextButton.gameObject.SetActive(next);
        }
    }
}
