using UnityEngine;
using System;
public class GlobalEventManager : MonoBehaviour
{
    public static Action onCoinCollected;

    public static void SendCoinCollected()
    {
        onCoinCollected?.Invoke();
    }
}