using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace FirebaseToolkit.Samples.Menu
{
    public sealed class AuthMenuView : MonoBehaviour, IAuthMenuView
    {
        [Serializable]
        private class Entry
        {
            public Button button;
            public GameObject screen;
        }

        [SerializeField] private GameObject menu;
        [SerializeField] private Entry[] entries;
        private UnityAction[] callbacks;

        public event Action<int> MethodSelected;

        private void OnEnable()
        {
            callbacks = new UnityAction[entries.Length];
            for (int i = 0; i < entries.Length; i++)
            {
                int index = i;
                callbacks[i] = () => MethodSelected?.Invoke(index);
                entries[i].button.onClick.AddListener(callbacks[i]);
            }
        }

        private void OnDisable()
        {
            for (int i = 0; i < entries.Length; i++)
                entries[i].button.onClick.RemoveListener(callbacks[i]);
        }

        public void ShowMenu()
        {
            foreach (var entry in entries) entry.screen.SetActive(false);
            menu.SetActive(true);
        }

        public void ShowMethod(int index)
        {
            menu.SetActive(false);
            entries[index].screen.SetActive(true);
        }
    }
}
