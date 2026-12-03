using System;
using System.Threading.Tasks;
using Firebase;
using UnityEngine;

namespace FirebaseToolkit.Core
{
    public static class FirebaseInitializer
    {
        private static readonly object Sync = new object();
        private static Task initialization;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            lock (Sync) initialization = null;
        }

        // Start on Unity's main thread. Features share the same dependency check.
        public static Task EnsureReadyAsync()
        {
            lock (Sync)
            {
                if (initialization == null || initialization.IsFaulted || initialization.IsCanceled)
                    initialization = CheckDependenciesAsync();
                return initialization;
            }
        }

        private static async Task CheckDependenciesAsync()
        {
            var status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
                throw new InvalidOperationException($"Firebase dependencies are unavailable ({status}).");
        }
    }
}
