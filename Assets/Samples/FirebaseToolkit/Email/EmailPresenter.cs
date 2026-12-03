using System;
using System.Threading.Tasks;
using FirebaseToolkit.Authentication.Email;

namespace FirebaseToolkit.Samples.Email
{
    public sealed class EmailPresenter : IDisposable
    {
        private readonly IEmailView view;
        private readonly IEmailSignIn service;
        private readonly bool requireVerification;
        private readonly Func<Exception, string> describeError;
        private EmailScreen screen;
        private bool disposed;

        public EmailPresenter(IEmailView view, IEmailSignIn service, bool requireVerification,
            Func<Exception, string> describeError)
        {
            this.view = view;
            this.service = service;
            this.requireVerification = requireVerification;
            this.describeError = describeError;
            view.LoginFormRequested += OpenLogin;
            view.RegisterFormRequested += OpenRegister;
            view.LoginRequested += Login;
            view.RegistrationRequested += Register;
            Show(EmailScreen.Login);
        }

        private void OpenLogin()
        {
            if (screen == EmailScreen.Register) Show(EmailScreen.Login);
        }

        private void OpenRegister()
        {
            if (screen == EmailScreen.Login) Show(EmailScreen.Register);
        }

        private void Login(string email, string password)
        {
            if (screen == EmailScreen.Login)
                _ = AuthenticateAsync(email, password, null);
        }

        private void Register(string email, string password, string confirmation)
        {
            if (screen == EmailScreen.Register)
                _ = AuthenticateAsync(email, password, confirmation);
        }

        private async Task AuthenticateAsync(string email, string password, string confirmation)
        {
            var form = screen;
            bool registering = form == EmailScreen.Register;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                Show(form, "Enter your email and password.");
                return;
            }

            if (registering && password != confirmation)
            {
                Show(form, "The passwords do not match.");
                return;
            }

            Show(EmailScreen.Loading);
            try
            {
                email = email.Trim();
                var result = registering
                    ? await service.RegisterAsync(email, password, requireVerification)
                    : await service.SignInAsync(email, password, requireVerification);
                if (result.VerificationRequired)
                    Show(EmailScreen.Login, "Open the verification link in your inbox, then sign in.");
                else
                    Show(EmailScreen.Success, (registering ? "Account created for " : "Signed in as ") + result.Email);
            }
            catch (EmailVerificationDeliveryException error)
            {
                Show(EmailScreen.Login, "Your account exists. " + describeError(error.InnerException ?? error) +
                    " Sign in to retry email delivery.");
            }
            catch (Exception error)
            {
                Show(form, describeError(error));
            }
        }

        private void Show(EmailScreen next, string message = "")
        {
            if (disposed) return;
            screen = next;
            view.Render(next, message);
        }

        public void Dispose()
        {
            disposed = true;
            view.LoginFormRequested -= OpenLogin;
            view.RegisterFormRequested -= OpenRegister;
            view.LoginRequested -= Login;
            view.RegistrationRequested -= Register;
        }
    }
}
