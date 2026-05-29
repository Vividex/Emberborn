using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public sealed class PlayerController : MonoBehaviour
{
    private const float MoveSpeed = 5f;
    private const float DashForce = 12f;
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
        dashAction = inputActions.FindAction("Dash", true);
        floatAction = inputActions.FindAction("Float", true);
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        dashAction?.Enable();
        floatAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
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

        rb.velocity = new Vector2(moveX * MoveSpeed, rb.velocity.y);
    }

    private void ApplyFloat()
    {
        isFloating = floatAction.IsPressed();
        rb.gravityScale = isFloating ? FloatGravity : NormalGravity;

        if (isFloating && rb.velocity.y > MaxFloatUpwardVelocity)
        {
            rb.velocity = new Vector2(rb.velocity.x, MaxFloatUpwardVelocity);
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
        rb.velocity = new Vector2(facingDirection * DashForce, 0f);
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

    private void UpdateAnimator()
    {
        animator.SetFloat("velocityX", Mathf.Abs(rb.velocity.x));
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isFloating", isFloating);
        animator.SetBool("isDashing", isDashing);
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
