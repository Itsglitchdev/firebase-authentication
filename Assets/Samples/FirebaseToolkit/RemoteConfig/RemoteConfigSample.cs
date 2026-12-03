using System;
using FirebaseToolkit.RemoteConfig;
using UnityEngine;

namespace FirebaseToolkit.Samples.RemoteConfig
{
    public sealed class RemoteConfigSample : MonoBehaviour
    {
        [SerializeField] private HomeView view;

        private async void Start()
        {
            var lifetime = destroyCancellationToken;
            var presenter = new HomePresenter(view, new RemoteConfigService());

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
    }
}
