using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public sealed class PlayerController : MonoBehaviour
{
    private float moveSpeed = 5f;
    private float jumpForce = 10f;
    private float dashForce = 12f;
    private const float DashDuration = 0.2f;
    private const float DashCooldown = 1f;
    private const float FloatGravity = 0.3f;
    private const float NormalGravity = 2f;
    private const float MaxFloatUpwardVelocity = 2f;

    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer = 1 << 10;
    [SerializeField] private float groundCheckRadius = 0.15f;

    private Rigidbody2D rb;
    private Animator animator;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private InputAction floatAction;
    private Vector2 moveInput;
    private int facingDirection = 1;
    private float nextDashTime;
    private float dashEndTime;
    private bool isGrounded;
    private bool isFloating;
    private bool isDashing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.gravityScale = NormalGravity;

        if (inputActions == null)
        {
            Debug.LogError($"{nameof(PlayerController)} requires an InputActionAsset.", this);
            enabled = false;
            return;
        }

        moveAction = inputActions.FindAction("Move", true);
        jumpAction = inputActions.FindAction("Jump", true);
        dashAction = inputActions.FindAction("Dash", true);
        floatAction = inputActions.FindAction("Float", true);
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        jumpAction?.Enable();
        dashAction?.Enable();
        floatAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        jumpAction?.Disable();
        dashAction?.Disable();
        floatAction?.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        if (dashAction.WasPressedThisFrame())
        {
            TryDash();
        }

        if (jumpAction.WasPressedThisFrame() && isGrounded && !isDashing)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void FixedUpdate()
    {
        UpdateGrounded();

        if (isDashing)
        {
            if (Time.time >= dashEndTime)
            {
                EndDash();
            }

            UpdateAnimator();
            return;
        }

        ApplyMovement();
        ApplyFloat();
        UpdateAnimator();
    }

    private void ApplyMovement()
    {
        float moveX = moveInput.x;

        if (Mathf.Abs(moveX) > 0.01f)
        {
            facingDirection = moveX > 0f ? 1 : -1;
        }

        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
    }

    private void ApplyFloat()
    {
        isFloating = floatAction.IsPressed();
        rb.gravityScale = isFloating ? FloatGravity : NormalGravity;

        if (isFloating && rb.linearVelocity.y > MaxFloatUpwardVelocity)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, MaxFloatUpwardVelocity);
        }
    }

    private void TryDash()
    {
        if (isDashing || Time.time < nextDashTime)
        {
            return;
        }

        isDashing = true;
        isFloating = false;
        dashEndTime = Time.time + DashDuration;
        nextDashTime = Time.time + DashCooldown;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(facingDirection * dashForce, 0f);
    }

    private void EndDash()
    {
        isDashing = false;
        rb.gravityScale = floatAction.IsPressed() ? FloatGravity : NormalGravity;
    }

    private void UpdateGrounded()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    public void ApplyFormStats(float speed, float dash, float jump)
    {
        moveSpeed = speed;
        dashForce = dash;
        jumpForce = jump;
    }

    private void UpdateAnimator()
    {
        animator.SetFloat("velocityX", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isFloating", isFloating);
        animator.SetBool("isDashing", isDashing);
        animator.SetBool("isJumping", !isGrounded && !isFloating && !isDashing);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
