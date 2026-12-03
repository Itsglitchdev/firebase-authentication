using System;
using System.Threading;
using System.Threading.Tasks;
using Firebase.Auth;
using FirebaseToolkit.Core;

namespace FirebaseToolkit.Authentication.Phone
{
    public sealed class FirebasePhoneSignIn : IPhoneSignIn
    {
        public async Task StartVerificationAsync(string number, Action<string> codeSent,
            Action<Func<Task<string>>> autoVerified, Action<string> failed)
        {
            var context = SynchronizationContext.Current ??
                throw new InvalidOperationException("Start phone verification on Unity's main thread.");
            await FirebaseInitializer.EnsureReadyAsync();
            var auth = FirebaseAuth.DefaultInstance;
            var provider = PhoneAuthProvider.GetInstance(auth);
            var options = new PhoneAuthOptions { PhoneNumber = number, TimeoutInMilliseconds = 60_000 };
            bool codeDelivered = false;

            provider.VerifyPhoneNumber(options,
                verificationCompleted: credential => context.Post(_ =>
                    autoVerified(() => SignInAsync(auth, credential)), null),
                verificationFailed: error => context.Post(_ => failed(error), null),
                codeSent: (id, token) => context.Post(_ =>
                {
                    codeDelivered = true;
                    codeSent(id);
                }, null),
                codeAutoRetrievalTimeOut: id => context.Post(_ =>
                {
                    // Manual entry remains valid after automatic retrieval times out.
                    if (!codeDelivered)
                        failed("SMS verification timed out. Request a new code.");
                }, null));
        }

        public async Task<string> ConfirmCodeAsync(string verificationId, string code)
        {
            await FirebaseInitializer.EnsureReadyAsync();
            var auth = FirebaseAuth.DefaultInstance;
            var credential = PhoneAuthProvider.GetInstance(auth).GetCredential(verificationId, code);
            return await SignInAsync(auth, credential);
        }

        private static async Task<string> SignInAsync(FirebaseAuth auth, Credential credential)
        {
            var user = await auth.SignInWithCredentialAsync(credential);
            return user.PhoneNumber;
        }
    }
}
