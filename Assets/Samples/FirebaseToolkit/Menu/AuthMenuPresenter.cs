using System;

namespace FirebaseToolkit.Samples.Menu
{
    public interface IAuthMenuView
    {
        event Action<int> MethodSelected;
        void ShowMenu();
        void ShowMethod(int index);
    }

    public sealed class AuthMenuPresenter : IDisposable
    {
        private readonly IAuthMenuView view;

        public AuthMenuPresenter(IAuthMenuView view)
        {
            this.view = view;
            view.MethodSelected += view.ShowMethod;
            view.ShowMenu();
        }

        public void Dispose() => view.MethodSelected -= view.ShowMethod;
    }
}
