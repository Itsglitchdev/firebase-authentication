using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FirebaseToolkit.Samples.Email
{
    public sealed class EmailView : MonoBehaviour, IEmailView
    {
        [Header("Panels")]
        [SerializeField] private GameObject login;
        [SerializeField] private GameObject register;
        [SerializeField] private GameObject loading;
        [SerializeField] private GameObject success;
        [SerializeField] private TMP_Text successText;
        [SerializeField] private TMP_Text feedback;

        [Header("Login")]
        [SerializeField] private TMP_InputField loginEmail;
        [SerializeField] private TMP_InputField loginPassword;
        [SerializeField] private Button loginButton;
        [SerializeField] private Button openRegister;

        [Header("Registration")]
        [SerializeField] private TMP_InputField registerEmail;
        [SerializeField] private TMP_InputField registerPassword;
        [SerializeField] private TMP_InputField confirmPassword;
        [SerializeField] private Button registerButton;
        [SerializeField] private Button openLogin;

        public event Action LoginFormRequested;
        public event Action RegisterFormRequested;
        public event Action<string, string> LoginRequested;
        public event Action<string, string, string> RegistrationRequested;

        private void OnEnable()
        {
            openLogin.onClick.AddListener(RequestLoginForm);
            openRegister.onClick.AddListener(RequestRegisterForm);
            loginButton.onClick.AddListener(RequestLogin);
            registerButton.onClick.AddListener(RequestRegistration);
        }

        private void OnDisable()
        {
            openLogin.onClick.RemoveListener(RequestLoginForm);
            openRegister.onClick.RemoveListener(RequestRegisterForm);
            loginButton.onClick.RemoveListener(RequestLogin);
            registerButton.onClick.RemoveListener(RequestRegistration);
        }

        private void RequestLoginForm() => LoginFormRequested?.Invoke();
        private void RequestRegisterForm() => RegisterFormRequested?.Invoke();
        private void RequestLogin() => LoginRequested?.Invoke(loginEmail.text, loginPassword.text);
        private void RequestRegistration() =>
            RegistrationRequested?.Invoke(registerEmail.text, registerPassword.text, confirmPassword.text);

        public void Render(EmailScreen screen, string message)
        {
            login.SetActive(screen == EmailScreen.Login);
            register.SetActive(screen == EmailScreen.Register);
            loading.SetActive(screen == EmailScreen.Loading);
            success.SetActive(screen == EmailScreen.Success);
            successText.text = screen == EmailScreen.Success ? message : "";
            feedback.text = screen == EmailScreen.Success ? "" : message;
        }
    }
}
