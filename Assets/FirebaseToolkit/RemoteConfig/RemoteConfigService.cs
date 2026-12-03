using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.RemoteConfig;
using FirebaseToolkit.Core;

namespace FirebaseToolkit.RemoteConfig
{
    public sealed class RemoteConfigService : IRemoteConfigService
    {
        private FirebaseRemoteConfig config;

        private FirebaseRemoteConfig Config => config ??
            throw new InvalidOperationException("Initialize Remote Config before using it.");

        public async Task InitializeAsync(IDictionary<string, object> defaults)
        {
            if (defaults == null) throw new ArgumentNullException(nameof(defaults));

            await FirebaseInitializer.EnsureReadyAsync();
            var instance = FirebaseRemoteConfig.DefaultInstance;
            await instance.SetDefaultsAsync(defaults);
            config = instance;
        }

        public async Task<bool> RefreshAsync(TimeSpan? cacheExpiration = null)
        {
            var instance = Config;
            if (!cacheExpiration.HasValue) return await instance.FetchAndActivateAsync();

            await instance.FetchAsync(cacheExpiration.Value);
            return await instance.ActivateAsync();
        }

        public string GetString(string key) => Config.GetValue(key).StringValue;
        public long GetLong(string key) => Config.GetValue(key).LongValue;
        public double GetDouble(string key) => Config.GetValue(key).DoubleValue;
        public bool GetBool(string key) => Config.GetValue(key).BooleanValue;
    }
}
