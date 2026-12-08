using System;
using System.Threading.Tasks;
using FirebaseToolkit.Authentication.Phone;

namespace FirebaseToolkit.Samples.Phone
{
    public sealed class PhonePresenter : IDisposable
    {
        private readonly IPhoneView view;
        private readonly IPhoneSignIn service;
        private readonly Func<Exception, string> describeError;
        private readonly Func<Exception, bool> isSessionExpired;
        private readonly string defaultCountryCode;
        private PhoneScreen screen;
        private string verificationId;
        private int attempt;
        private bool confirming;
        private Func<Task<string>> pendingAutoSignIn;

        public PhonePresenter(IPhoneView view, IPhoneSignIn service, string defaultCountryCode,
            Func<Exception, string> describeError, Func<Exception, bool> isSessionExpired)
        {
            this.view = view;
            this.service = service;
            this.defaultCountryCode = defaultCountryCode;
            this.describeError = describeError;
            this.isSessionExpired = isSessionExpired;
            view.SendRequested += SendCode;
            view.CodeSubmitted += SubmitCode;
            Show(PhoneScreen.Number);
        }

        private void SendCode(string number)
        {
            if (screen != PhoneScreen.Number && screen != PhoneScreen.Code) return;
            if (string.IsNullOrWhiteSpace(number))
            {
                Show(screen, "Enter your phone number.");
                return;
            }

            number = number.Trim();
            if (!number.StartsWith("+", StringComparison.Ordinal)) number = defaultCountryCode + number;
            verificationId = null;
            view.ClearCode();
            Show(PhoneScreen.Loading);
            _ = StartVerificationAsync(++attempt, number);
        }

        private async Task StartVerificationAsync(int request, string number)
        {
            try
            {
                await service.StartVerificationAsync(number,
                    id => CodeSent(request, id),
                    signIn => AutoVerified(request, signIn),
                    message => VerificationFailed(request, message));
            }
            catch (Exception error)
            {
                VerificationFailed(request, describeError(error));
            }
        }

        private void CodeSent(int request, string id)
        {
            if (request != attempt) return;
            verificationId = id;
            if (!confirming) Show(PhoneScreen.Code);
        }

        private void VerificationFailed(int request, string message)
        {
            if (request != attempt || confirming) return;
            attempt++;
            verificationId = null;
            Show(PhoneScreen.Number, message);
        }

        private void AutoVerified(int request, Func<Task<string>> signIn)
        {
            if (request != attempt) return;
            if (confirming)
            {
                // Manual entry can race Android auto-verification. Use the credential if entry fails.
                if (pendingAutoSignIn == null) pendingAutoSignIn = signIn;
                return;
            }

            _ = ConfirmAsync(request, signIn, manual: false);
        }

        private void SubmitCode(string code)
        {
            if (screen != PhoneScreen.Code) return;
            if (string.IsNullOrWhiteSpace(code))
            {
                Show(PhoneScreen.Code, "Enter the code from your SMS.");
                return;
            }

            _ = ConfirmAsync(attempt, () => service.ConfirmCodeAsync(verificationId, code.Trim()), manual: true);
        }

        private async Task ConfirmAsync(int request, Func<Task<string>> signIn, bool manual)
        {
            confirming = true;
            Show(PhoneScreen.Loading);
            try
            {
                string phoneNumber = await signIn();
                if (request != attempt) return;
                attempt++;
                verificationId = null;
                Show(PhoneScreen.Success, "Signed in with " + phoneNumber);
            }
            catch (Exception error)
            {
                if (request != attempt) return;
                var autoSignIn = pendingAutoSignIn;
                if (manual && autoSignIn != null)
                {
                    pendingAutoSignIn = null;
                    await ConfirmAsync(request, autoSignIn, manual: false);
                }
                else
                {
                    if (isSessionExpired(error)) verificationId = null;
                    if (verificationId == null) attempt++;
                    Show(verificationId == null ? PhoneScreen.Number : PhoneScreen.Code, describeError(error));
                }
            }
            finally
            {
                confirming = false;
                pendingAutoSignIn = null;
            }
        }

        private void Show(PhoneScreen next, string message = "")
        {
            screen = next;
            view.Render(next, message);
        }

        public void Dispose()
        {
            attempt++;
            verificationId = null;
            pendingAutoSignIn = null;
            view.SendRequested -= SendCode;
            view.CodeSubmitted -= SubmitCode;
        }
    }
}
