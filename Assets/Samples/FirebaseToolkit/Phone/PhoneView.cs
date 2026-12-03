using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FirebaseToolkit.Samples.Phone
{
    public sealed class PhoneView : MonoBehaviour, IPhoneView
    {
        [SerializeField] private GameObject login;
        [SerializeField] private GameObject codePanel;
        [SerializeField] private GameObject loading;
        [SerializeField] private GameObject success;
        [SerializeField] private TMP_Text successText;
        [SerializeField] private TMP_Text feedback;
        [SerializeField] private TMP_InputField number;
        [SerializeField] private TMP_InputField code;
        [SerializeField] private Button send;
        [SerializeField] private Button submit;

        public event Action<string> SendRequested;
        public event Action<string> CodeSubmitted;

        private void OnEnable()
        {
            send.onClick.AddListener(RequestCode);
            submit.onClick.AddListener(SubmitCode);
        }

        private void OnDisable()
        {
            send.onClick.RemoveListener(RequestCode);
            submit.onClick.RemoveListener(SubmitCode);
        }

        private void RequestCode() => SendRequested?.Invoke(number.text);
        private void SubmitCode() => CodeSubmitted?.Invoke(code.text);

        public void ClearCode() => code.SetTextWithoutNotify("");

        public void Render(PhoneScreen screen, string message)
        {
            login.SetActive(screen == PhoneScreen.Number || screen == PhoneScreen.Code);
            codePanel.SetActive(screen == PhoneScreen.Code);
            loading.SetActive(screen == PhoneScreen.Loading);
            success.SetActive(screen == PhoneScreen.Success);
            successText.text = screen == PhoneScreen.Success ? message : "";
            feedback.text = screen == PhoneScreen.Success ? "" : message;
        }
    }
}
