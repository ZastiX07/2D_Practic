using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private AudioClip _audioClip;

    public void Collect()
    {
        if (_audioClip != null)
            AudioSource.PlayClipAtPoint(_audioClip, transform.position);

        Destroy(gameObject);
    }
}