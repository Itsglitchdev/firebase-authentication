using TMPro;
using UnityEngine;

namespace FirebaseToolkit.Samples.RemoteConfig
{
    public sealed class RemoteConfigView : MonoBehaviour, IRemoteConfigView
    {
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private TMP_Text coinsText;

        public void ShowConfig(string welcomeMessage, long startingCoins)
        {
            messageText.text = welcomeMessage;
            coinsText.text = $"Coins: {startingCoins}";
        }
    }
}
