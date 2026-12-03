using System;
using System.Threading.Tasks;

namespace FirebaseToolkit.Authentication.Phone
{
    public interface IPhoneSignIn
    {
        // Start on Unity's main thread. The task completes when verification starts.
        // The autoVerified callback receives a sign-in operation so the caller can
        // ignore an obsolete attempt before it changes the Firebase session.
        Task StartVerificationAsync(string number, Action<string> codeSent,
            Action<Func<Task<string>>> autoVerified, Action<string> failed);

        Task<string> ConfirmCodeAsync(string verificationId, string code);
    }
}
