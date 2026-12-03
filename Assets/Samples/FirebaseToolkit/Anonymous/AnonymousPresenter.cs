using System;
using System.Threading.Tasks;
using FirebaseToolkit.Authentication.Anonymous;

namespace FirebaseToolkit.Samples.Anonymous
{
    public interface IAnonymousView
    {
        event Action SignInRequested;
        void ShowLogin(string message);
        void ShowLoading();
        void ShowSuccess(string userId);
    }

    public sealed class AnonymousPresenter : IDisposable
    {
        private readonly IAnonymousView view;
        private readonly IAnonymousSignIn signIn;
        private readonly Func<Exception, string> describeError;
        private bool busy;
        private bool disposed;

        public AnonymousPresenter(IAnonymousView view, IAnonymousSignIn signIn, Func<Exception, string> describeError)
        {
            this.view = view;
            this.signIn = signIn;
            this.describeError = describeError;
            view.SignInRequested += OnSignIn;
            view.ShowLogin(string.Empty);
        }

        private void OnSignIn() => _ = SignInAsync();

        private async Task SignInAsync()
        {
            if (busy || disposed) return;
            busy = true;
            view.ShowLoading();
            try
            {
                string userId = await signIn.SignInAsync();
                if (!disposed) view.ShowSuccess(userId);
            }
            catch (Exception error)
            {
                if (!disposed) view.ShowLogin(describeError(error));
            }
            finally
            {
                busy = false;
            }
        }

        public void Dispose()
        {
            disposed = true;
            view.SignInRequested -= OnSignIn;
        }
    }
}
