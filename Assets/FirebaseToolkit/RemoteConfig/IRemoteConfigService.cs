using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FirebaseToolkit.RemoteConfig
{
    public interface IRemoteConfigService
    {
        Task InitializeAsync(IDictionary<string, object> defaults);
        Task<bool> RefreshAsync(TimeSpan? cacheExpiration = null);
        string GetString(string key);
        long GetLong(string key);
        double GetDouble(string key);
        bool GetBool(string key);
    }
}
