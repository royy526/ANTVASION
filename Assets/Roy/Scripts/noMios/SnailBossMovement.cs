using UnityEngine;

public class SnailBossMovement : MonoBehaviour
{
    public float Speed = 5.0f;
    private Rigidbody2D _rigidBody;
    private Vector2 _direction;
    void Start()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        _direction = new Vector2(1, 1).normalized;
    }

    private void FixedUpdate()
    {
       _rigidBody.linearVelocity = _direction * Speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 WallContact = collision.contacts[0].normal;
            _direction = Vector2.Reflect(_direction, WallContact);
        }
    }
}
