using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public PlayerInput playerInput;

    [Header("Movement Variables")]
    [SerializeField] float Speed = 8f;
    [SerializeField] float JumpForce = 16;
    [SerializeField] float jumpCutMultiplier = .5f;
    [SerializeField] float normalGravity;
    [SerializeField] float fallGravity;
    [SerializeField] float jumpGravity;

    public int facingDirection = 1;
    public Vector2 moveInput;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    private bool isGrounded;



    private void Start()
    {
        rb.gravityScale = normalGravity;
    }


    void Update()
    {
        ApplyVariableGravity();
        CheckGrounded();
        Flip();
    }
    
    private void FixedUpdate()
    {
        float targetSpeed = moveInput.x * Speed;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
    }

    void ApplyVariableGravity()
    {
        if(rb.linearVelocity.y < -0.1f)     //falling
        {
          rb.gravityScale = fallGravity;  
        }
        else if(rb.linearVelocity.y > 0.1f)     //rising
        {
            rb.gravityScale = jumpGravity;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void Flip()
    {
        if(moveInput.x > 0.1f)
        {
            facingDirection = 1;
        }
        else if(moveInput.x < -0.1f)
        {
            facingDirection = -1;
        }

        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpForce);
        }
        else //button is released
        {
            if (rb.linearVelocity.y > 0) //if still going up
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(groundCheck.position, groundCheckRadius);
    }


}
