using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;

    public float acceleration = 30f;

    [Header("Jump")]
    public float jumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _castDistance = 0.7f;
    [SerializeField] private Vector2 _boxSize = new Vector2(0.8f, 0.1f);
    
    private Rigidbody2D _rigidBody;
    private Vector2 moveInput;
    public bool isGrounded;
    
    private Animator animator;


    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        isGrounded = GetIsGrounded();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void Move()
    {
        if (isGrounded)
        {
            _rigidBody.linearVelocity = new Vector2(moveInput.x * moveSpeed, _rigidBody.linearVelocity.y);
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        Move();
        HandleRotation();
        HandleAnimator();
    }
    
    private bool GetIsGrounded()
    {
        return Physics2D.BoxCast(transform.position, _boxSize, 0, -transform.up, _castDistance, _groundLayer);
    }

    private void HandleRotation()
    {
        if (moveInput.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if (moveInput.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position - transform.up * _castDistance, _boxSize);
    }
    private void HandleAnimator()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(_rigidBody.linearVelocity.x));
            animator.SetBool("isJumping", !isGrounded && _rigidBody.linearVelocity.y > 0f);
        }
    }
}