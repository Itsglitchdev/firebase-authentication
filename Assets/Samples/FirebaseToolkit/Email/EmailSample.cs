using FirebaseToolkit.Authentication;
using FirebaseToolkit.Authentication.Email;
using UnityEngine;

namespace FirebaseToolkit.Samples.Email
{
    public sealed class EmailSample : MonoBehaviour
    {
        [SerializeField] private EmailView view;
        [SerializeField] private bool requireVerification;

        private EmailPresenter presenter;

        private void Awake()
        {
            presenter = new EmailPresenter(view, new FirebaseEmailSignIn(), requireVerification, AuthErrors.Describe);
        }

        private void OnDestroy() => presenter?.Dispose();
    }
}
