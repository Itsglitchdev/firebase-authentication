using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowPuzzle
{
    public sealed class InGameView : MonoBehaviour, IInGameView
    {
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private Button restartButton;
        [SerializeField] private Image[] hearts;

        public event Action RestartRequested;

        private void OnEnable() => restartButton.onClick.AddListener(RequestRestart);
        private void OnDisable() => restartButton.onClick.RemoveListener(RequestRestart);
        private void RequestRestart() => RestartRequested?.Invoke();

        public void Render(int level, int lives)
        {
            levelLabel.text = $"Level {level:00}";
            for (int index = 0; index < hearts.Length; index++)
                hearts[index].color = index < lives ? Color.white : new Color(1f, 1f, 1f, 0.25f);
        }
    }
}
