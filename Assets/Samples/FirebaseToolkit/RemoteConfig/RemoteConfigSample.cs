using System;
using FirebaseToolkit.RemoteConfig;
using UnityEngine;

namespace FirebaseToolkit.Samples.RemoteConfig
{
    public sealed class RemoteConfigSample : MonoBehaviour
    {
        [SerializeField] private RemoteConfigView view;

        private RemoteConfigPresenter presenter;

        private void Awake()
        {
            presenter = new RemoteConfigPresenter(view, new RemoteConfigService());
        }

        private async void Start()
        {
            var lifetime = destroyCancellationToken;

            try
            {
                await presenter.LoadAsync(lifetime);
            }
            catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
            catch (Exception error)
            {
                Debug.LogWarning($"Remote Config could not refresh. {error.Message}");
            }
        }

        private void OnDestroy() => presenter = null;
    }
}
