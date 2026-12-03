using TMPro;
using UnityEngine;

namespace FirebaseToolkit.Samples.RemoteConfig
{
    public interface IHomeView
    {
        void ShowConfig(string welcomeMessage, long startingCoins);
    }

    public sealed class HomeView : MonoBehaviour, IHomeView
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
