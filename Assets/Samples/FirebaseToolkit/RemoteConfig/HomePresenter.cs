using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FirebaseToolkit.RemoteConfig;

namespace FirebaseToolkit.Samples.RemoteConfig
{
    public sealed class HomePresenter
    {
        private const string WelcomeMessageKey = "welcome_message";
        private const string StartingCoinsKey = "starting_coins";
        private const string DefaultMessage = "Welcome (default)";
        private const long DefaultCoins = 50;

        private readonly IHomeView view;
        private readonly IRemoteConfigService config;

        public HomePresenter(IHomeView view, IRemoteConfigService config)
        {
            this.view = view;
            this.config = config;
        }

        public async Task LoadAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            view.ShowConfig(DefaultMessage, DefaultCoins);
            await config.InitializeAsync(new Dictionary<string, object>
            {
                { WelcomeMessageKey, DefaultMessage },
                { StartingCoinsKey, DefaultCoins }
            });

            // Display previously activated values even when this fetch is offline.
            ShowCurrentValues(cancellationToken);
            await config.RefreshAsync(TimeSpan.Zero);
            ShowCurrentValues(cancellationToken);
        }

        private void ShowCurrentValues(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            view.ShowConfig(config.GetString(WelcomeMessageKey), config.GetLong(StartingCoinsKey));
        }
    }
}
