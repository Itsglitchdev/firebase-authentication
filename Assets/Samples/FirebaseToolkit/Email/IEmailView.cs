using System;

namespace FirebaseToolkit.Samples.Email
{
    public enum EmailScreen
    {
        Login,
        Register,
        Loading,
        Success
    }

    public interface IEmailView
    {
        event Action LoginFormRequested;
        event Action RegisterFormRequested;
        event Action<string, string> LoginRequested;
        event Action<string, string, string> RegistrationRequested;

        void Render(EmailScreen screen, string message);
    }
}
