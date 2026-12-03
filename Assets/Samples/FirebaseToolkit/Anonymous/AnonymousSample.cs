using FirebaseToolkit.Authentication;
using FirebaseToolkit.Authentication.Anonymous;
using UnityEngine;

namespace FirebaseToolkit.Samples.Anonymous
{
    public sealed class AnonymousSample : MonoBehaviour
    {
        [SerializeField] private AnonymousView view;
        private AnonymousPresenter presenter;

        private void Awake() => presenter = new AnonymousPresenter(view, new FirebaseAnonymousSignIn(), AuthErrors.Describe);
        private void OnDestroy() => presenter?.Dispose();
    }
}
