using TMPro;
using UnityEngine;

public class HomeView : MonoBehaviour
{
    [SerializeField] private RemoteConfigService remoteConfigService;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text coinsText;

    private void OnEnable()
    {
        remoteConfigService.OnConfigReady += Refresh;

        // If the config finished loading before this subscribed, show it right away
        if (remoteConfigService.IsReady)
            Refresh();
    }

    private void OnDisable()
    {
        remoteConfigService.OnConfigReady -= Refresh;
    }

    private void Refresh()
    {
        messageText.text = remoteConfigService.WelcomeMessage;
        coinsText.text = $"Coins: {remoteConfigService.StartingCoins}";
    }
}