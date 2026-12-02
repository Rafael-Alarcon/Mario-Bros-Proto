using System;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidBody;
    public float moveSpeed = 8f;
    public bool facingRight = true;
    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (facingRight)
        {
            _rigidBody.linearVelocity = new Vector2(moveSpeed, _rigidBody.linearVelocity.y);
        }
        else
        {
            _rigidBody.linearVelocity = new Vector2(-moveSpeed, _rigidBody.linearVelocity.y);
        }

        HandleRotation();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform.CompareTag("Player") || other.transform.CompareTag("Enemy"))
        {
            facingRight = !facingRight;
        }
    }
    private void HandleRotation()
    {
        if (_rigidBody.linearVelocity.x < 0)
        {
            _spriteRenderer.flipX = true; 
        }
        else if (_rigidBody.linearVelocity.x > 0)
        {
            _spriteRenderer.flipX = false;
        }
    }
}
