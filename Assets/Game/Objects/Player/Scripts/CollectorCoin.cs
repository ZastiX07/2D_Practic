using System.Collections.Generic;
using UnityEngine;

public class CollectorCoin : MonoBehaviour
{
    private List<Coin> _coins = new List<Coin>();

    public int CoinCount => _coins.Count;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Coin coin))
            CollectionCoin(coin);
    }

    private void CollectionCoin(Coin coin)
    {
        _coins.Add(coin);
        coin.Collect();
    }
}