using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    [SerializeField] private CollectorCoin _collectorCoin;
    [SerializeField] private TextMeshProUGUI _text;

    private void Update()
    {
        GlobalEventManager.SendCoinCollected();
    }

    private void OnEnable()
    {
        GlobalEventManager.onCoinCollected += Message;
    }

    private void OnDisable()
    {
        GlobalEventManager.onCoinCollected -= Message;
    }

    private void Message()
    {
        if(_text != null)
        _text.text = $"{_collectorCoin.CoinCount}";
    }
}