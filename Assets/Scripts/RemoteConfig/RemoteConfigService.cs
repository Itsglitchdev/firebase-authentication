using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.RemoteConfig;
using UnityEngine;

public class RemoteConfigService : MonoBehaviour
{
    // Keys in one place so there are no typos
    public const string WelcomeMessageKey = "welcome_message";
    public const string StartingCoinsKey = "starting_coins";

    public string WelcomeMessage { get; private set; }
    public long StartingCoins { get; private set; }
    public bool IsReady { get; private set; }

    public event Action OnConfigReady;

    private async void Start()
    {
        await InitializeAsync();
    }

    public async Task InitializeAsync()
    {
        var status = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (status != DependencyStatus.Available)
        {
            Debug.LogError($"[RemoteConfig] Firebase dependencies not available: {status}");
            return;
        }

        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;

        // 1. Defaults (used when offline or the fetch fails)
        var defaults = new Dictionary<string, object>
        {
            { WelcomeMessageKey, "Welcome (default)" },
            { StartingCoinsKey, 50L }
        };
        await remoteConfig.SetDefaultsAsync(defaults);

        // 2. Dev only: allow fetching on every run. Remove or raise this in production.
        var settings = new ConfigSettings
        {
            MinimumFetchIntervalInMilliseconds  = 0
        };
        await remoteConfig.SetConfigSettingsAsync(settings);

        // 3. Fetch + activate
        try
        {
            bool activated = await remoteConfig.FetchAndActivateAsync();
            Debug.Log($"[RemoteConfig] Fetch done. New values activated: {activated}");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[RemoteConfig] Fetch failed, using defaults. {e.Message}");
        }

        // 4. Read values
        ReadValues(remoteConfig);

        IsReady = true;
        OnConfigReady?.Invoke();
    }

    private void ReadValues(FirebaseRemoteConfig remoteConfig)
    {
        var message = remoteConfig.GetValue(WelcomeMessageKey);
        var coins = remoteConfig.GetValue(StartingCoinsKey);

        WelcomeMessage = message.StringValue;
        StartingCoins = coins.LongValue;

        // Source tells you if it came from Default, Remote or Static
        Debug.Log($"[RemoteConfig] {WelcomeMessageKey} = {WelcomeMessage} (source: {message.Source})");
        Debug.Log($"[RemoteConfig] {StartingCoinsKey} = {StartingCoins} (source: {coins.Source})");
    }
}