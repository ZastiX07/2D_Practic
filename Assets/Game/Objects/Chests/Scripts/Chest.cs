using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private Extraction _extraction;
    [SerializeField] private Animator _animator;

    private Vector3 _directionSpawn = Vector3.up;

    public static int s_stringToHashOpen = Animator.StringToHash("Open");

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
            Open();
    }

    private void Open()
    {
        if (_animator != null)
        _animator.SetTrigger(s_stringToHashOpen);

        Instantiate(_extraction, transform.position + _directionSpawn, Quaternion.identity);
    }
}