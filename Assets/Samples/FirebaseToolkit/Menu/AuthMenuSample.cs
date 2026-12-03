using UnityEngine;

namespace FirebaseToolkit.Samples.Menu
{
    public sealed class AuthMenuSample : MonoBehaviour
    {
        [SerializeField] private AuthMenuView view;
        private AuthMenuPresenter presenter;

        private void Awake() => presenter = new AuthMenuPresenter(view);
        private void OnDestroy() => presenter?.Dispose();
    }
}
