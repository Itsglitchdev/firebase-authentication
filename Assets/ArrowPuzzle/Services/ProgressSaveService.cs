using UnityEngine;

namespace ArrowPuzzle
{
    public interface IProgressSaveService
    {
        int LoadCompletedLevels();
        void SaveCompletedLevels(int count);
    }

    public sealed class ProgressSaveService : IProgressSaveService
    {
        private const string CompletedLevelsKey = "ArrowPuzzle.CompletedLevels";

        public int LoadCompletedLevels() => PlayerPrefs.GetInt(CompletedLevelsKey, 0);

        public void SaveCompletedLevels(int count)
        {
            if (count <= LoadCompletedLevels()) return;
            PlayerPrefs.SetInt(CompletedLevelsKey, count);
            PlayerPrefs.Save();
        }
    }
}
