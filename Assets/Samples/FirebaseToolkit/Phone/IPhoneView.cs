using System;

namespace FirebaseToolkit.Samples.Phone
{
    public enum PhoneScreen
    {
        Number,
        Code,
        Loading,
        Success
    }

    public interface IPhoneView
    {
        event Action<string> SendRequested;
        event Action<string> CodeSubmitted;

        void ClearCode();
        void Render(PhoneScreen screen, string message);
    }
}
