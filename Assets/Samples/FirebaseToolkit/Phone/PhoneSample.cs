using FirebaseToolkit.Authentication;
using FirebaseToolkit.Authentication.Phone;
using UnityEngine;

namespace FirebaseToolkit.Samples.Phone
{
    public sealed class PhoneSample : MonoBehaviour
    {
        [SerializeField] private PhoneView view;
        [SerializeField] private string defaultCountryCode = "+91";

        private PhonePresenter presenter;

        private void Awake()
        {
            presenter = new PhonePresenter(view, new FirebasePhoneSignIn(), defaultCountryCode,
                AuthErrors.Describe, AuthErrors.IsPhoneSessionExpired);
        }

        private void OnDestroy() => presenter?.Dispose();
    }
}
