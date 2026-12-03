using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FirebaseToolkit.Samples.Anonymous
{
    public sealed class AnonymousView : MonoBehaviour, IAnonymousView
    {
        [SerializeField] private GameObject login;
        [SerializeField] private GameObject loading;
        [SerializeField] private GameObject success;
        [SerializeField] private Button submit;
        [SerializeField] private TMP_Text feedback;
        [SerializeField] private TMP_Text successText;

        public event Action SignInRequested;

        private void OnEnable() => submit.onClick.AddListener(RequestSignIn);
        private void OnDisable() => submit.onClick.RemoveListener(RequestSignIn);
        private void RequestSignIn() => SignInRequested?.Invoke();

        public void ShowLogin(string message)
        {
            feedback.text = message;
            ShowPanel(login);
        }

        public void ShowLoading()
        {
            feedback.text = string.Empty;
            ShowPanel(loading);
        }

        public void ShowSuccess(string userId)
        {
            successText.text = "Signed in as guest " + userId;
            ShowPanel(success);
        }

        private void ShowPanel(GameObject selected)
        {
            login.SetActive(selected == login);
            loading.SetActive(selected == loading);
            success.SetActive(selected == success);
        }
    }
}
