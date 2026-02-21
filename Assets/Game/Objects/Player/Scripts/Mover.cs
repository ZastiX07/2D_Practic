using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("Setting")]
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _groungChecker;
    [SerializeField] private LayerMask _ground;

    [SerializeField] private float _speed = 1f;
    [SerializeField] private float _jumpheight = 3f;
    [SerializeField] private float _checkRadius = 0.1f;

    private void Update()
    {
        if (Input.GetKey(KeyCode.A)) MoveLeft();

        if (Input.GetKey(KeyCode.D)) MoveRight();
        
        if (Input.GetKey(KeyCode.Space) && IsGrounded()) Jump();
    }

    private void MoveLeft()
    {

        _rigidbody.linearVelocity = new Vector2(-_speed, _rigidbody.linearVelocity.y);
    }

    private void MoveRight()
    {
        _rigidbody.linearVelocity = new Vector2(_speed, _rigidbody.linearVelocity.y);
    }

    private void Jump()
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpheight);
    }

    private bool IsGrounded()
    {
        Collider2D hit = Physics2D.OverlapCircle(_groungChecker.transform.position, _checkRadius, _ground);

        return hit != null;
    }
}