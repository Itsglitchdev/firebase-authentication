using System;
using System.Threading.Tasks;
using Firebase.Auth;
using FirebaseToolkit.Core;

namespace FirebaseToolkit.Authentication.Email
{
    public sealed class FirebaseEmailSignIn : IEmailSignIn
    {
        private string verificationSentTo;

        public async Task<EmailAuthResult> RegisterAsync(string email, string password, bool requireVerification)
        {
            await FirebaseInitializer.EnsureReadyAsync();
            var auth = FirebaseAuth.DefaultInstance;
            var result = await auth.CreateUserWithEmailAndPasswordAsync(email, password);
            return await CompleteAsync(auth, result.User, requireVerification, refreshVerification: false);
        }

        public async Task<EmailAuthResult> SignInAsync(string email, string password, bool requireVerification)
        {
            await FirebaseInitializer.EnsureReadyAsync();
            var auth = FirebaseAuth.DefaultInstance;
            var result = await auth.SignInWithEmailAndPasswordAsync(email, password);
            return await CompleteAsync(auth, result.User, requireVerification, refreshVerification: true);
        }

        private async Task<EmailAuthResult> CompleteAsync(FirebaseAuth auth, FirebaseUser user,
            bool requireVerification, bool refreshVerification)
        {
            string email = user.Email;
            if (!requireVerification)
                return new EmailAuthResult(email, false);

            string userId = user.UserId;
            bool verified = false;
            try
            {
                if (refreshVerification)
                    await user.ReloadAsync();
                verified = user.IsEmailVerified;
                if (!verified && verificationSentTo != userId)
                {
                    try
                    {
                        await user.SendEmailVerificationAsync();
                        verificationSentTo = userId;
                    }
                    catch (Exception error)
                    {
                        throw new EmailVerificationDeliveryException(error);
                    }
                }
                return new EmailAuthResult(email, !verified);
            }
            finally
            {
                // Another sign-in may have replaced this user during the network operation.
                if (!verified && auth.CurrentUser?.UserId == userId)
                    auth.SignOut();
            }
        }
    }
}
