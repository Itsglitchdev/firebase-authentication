using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowPuzzle
{
    public sealed class HomeView : MonoBehaviour, IHomeView
    {
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private Button playButton;
        [SerializeField] private TMP_Text playLabel;

        public event Action PlayRequested;

        private void OnEnable() => playButton.onClick.AddListener(RequestPlay);
        private void OnDisable() => playButton.onClick.RemoveListener(RequestPlay);
        private void RequestPlay() => PlayRequested?.Invoke();

        public void Render(int level, int levelCount, bool complete)
        {
            levelLabel.text = complete ? $"{levelCount} / {levelCount} cleared" : $"Level {level} / {levelCount}";
            playLabel.text = complete ? "Replay Final" : "Play";
        }
    }
}
