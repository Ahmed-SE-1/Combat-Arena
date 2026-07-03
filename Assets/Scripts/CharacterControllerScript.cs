using PinePie.SimpleJoystick;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ADVANCED TPS/FPS PLAYER CONTROLLER (MOBILE READY)
/// =================================
/// FEATURES:
/// - Mobile Joystick Movement (Transform Directional - FPS Style)
/// - Mobile Camera/Player Rotation
/// - UI Button Run & Jump
/// - Walking/Running Animation
/// - Death Animation
/// - Gravity
/// </summary>

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // =====================================================
    // MOBILE INPUTS
    // =====================================================

    [Header("=== MOBILE INPUTS ===")]
    public JoystickController movementJoystick; // Left Joystick for Movement
    public JoystickController cameraJoystick;   // Right Joystick for Camera Look

    [Space]
    public float cameraLookSpeed = 2f;     // Speed for looking Up/Down
    public float turnSpeed = 150f;         // Speed for turning Left/Right (New)
    private bool isRunningPressed = false; // Controlled by UI Button
    private float verticalLookRotation = 0f;

    // =====================================================
    // MOVEMENT
    // =====================================================

    [Header("=== MOVEMENT ===")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;

    // =====================================================
    // JUMP & GRAVITY
    // =====================================================

    [Header("=== JUMP & GRAVITY ===")]
    public float jumpHeight = 2f;
    public float gravity = -20f;

    // =====================================================
    // GROUND CHECK
    // =====================================================

    [Header("=== GROUND CHECK ===")]
    public Transform groundCheck;
    public float groundDistance = 0.3f;
    public LayerMask groundMask;

    // =====================================================
    // CAMERA
    // =====================================================

    [Header("=== CAMERA ===")]
    public Transform cameraTransform;

    // =====================================================
    // ANIMATOR & HEALTH
    // =====================================================

    [Header("=== ANIMATOR ===")]
    public Animator animator;

    [Header("=== HEALTH ===")]
    public int maxHealth = 100;
    private int currentHealth;
    public Slider playerhealth;

    // =====================================================
    // PRIVATE VARIABLES
    // =====================================================

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isDead = false;

    

    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        controller = GetComponent<CharacterController>();
        currentHealth = maxHealth;

        // AUTO CAMERA ASSIGN
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (isDead) return;

        GroundCheck();
        HandleRotation();   // Right Joystick Camera & Player Rotation
        MovePlayer();       // Left Joystick Movement
        ApplyGravity();
        UpdateAnimations();
    }

    // =====================================================
    // ROTATION (RIGHT JOYSTICK)
    // =====================================================

    void HandleRotation()
    {
        if (cameraJoystick == null) return;

        // X Axis Right Joystick ka Player ko left/right rotate karega
        float turnInput = cameraJoystick.InputDirection.x;
        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime);

        // Y Axis Right Joystick ka Camera ko Up/Down rotate karega
        if (cameraTransform != null)
        {
            float lookY = cameraJoystick.InputDirection.y * cameraLookSpeed;
            verticalLookRotation -= lookY;
            verticalLookRotation = Mathf.Clamp(verticalLookRotation, -45f, 45f); // Clamp to avoid flipping
            cameraTransform.localEulerAngles = new Vector3(verticalLookRotation, cameraTransform.localEulerAngles.y, 0f);
        }
    }

    // =====================================================
    // MOVEMENT (LEFT JOYSTICK)
    // =====================================================

    void MovePlayer()
    {
        float horizontalInput = movementJoystick != null ? movementJoystick.InputDirection.x : 0f;
        float verticalInput = movementJoystick != null ? movementJoystick.InputDirection.y : 0f;

        // Movement player ki aage aur side ki direction ke hisaab se hogi
        Vector3 moveDirection = transform.right * horizontalInput + transform.forward * verticalInput;

        if (moveDirection.magnitude >= 0.01f)
        {
            float currentSpeed = isRunningPressed ? runSpeed : walkSpeed;
            controller.Move(moveDirection.normalized * currentSpeed * Time.deltaTime);
        }
    }

    // =====================================================
    // JUMP (CALLED BY UI BUTTON)
    // =====================================================

    public void Jump()
    {
        Debug.Log("Jump Button Pressed! Kya Zameen Par Hai? " + isGrounded);
        if (isGrounded && !isDead)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }
    }

    // =====================================================
    // GRAVITY & GROUND CHECK
    // =====================================================

    void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // =====================================================
    // UI BUTTON EVENTS FOR RUNNING
    // =====================================================

    // Call this from EventTrigger (PointerDown)
    public void OnRunButtonPressed()
    {
        isRunningPressed = true;
    }

    // Call this from EventTrigger (PointerUp)
    public void OnRunButtonReleased()
    {
        isRunningPressed = false;
    }

    // =====================================================
    // ANIMATIONS
    // =====================================================

    void UpdateAnimations()
    {
        if (animator == null) return;

        float horizontal = movementJoystick != null ? movementJoystick.InputDirection.x : 0f;
        float vertical = movementJoystick != null ? movementJoystick.InputDirection.y : 0f;

        Vector2 movement = new Vector2(horizontal, vertical);
        bool isMoving = movement.magnitude > 0.1f;

        animator.SetBool("IsWalking", isMoving && !isRunningPressed);
        animator.SetBool("IsRunning", isMoving && isRunningPressed);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("MoveSpeed", movement.magnitude);

        //Debug.Log("Speed: " + movement.magnitude + " | Running: " + isRunningPressed);
    }

    // =====================================================
    // DAMAGE & DEATH SYSTEM
    // =====================================================

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("Player Health: " + currentHealth);

        // === NAYI LINE: UI Bar ko update karne ke liye ===
        if (playerhealth != null)
        {
            playerhealth.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        velocity = Vector3.zero;

        if (animator != null) animator.SetTrigger("Die");
        if (animator != null) animator.SetLayerWeight(1, 0f);
        controller.enabled = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Invoke("LoseGame", 2f); // 2 second baad panel dikhayen
        }
    }

    public void Revive()
    {
        currentHealth = maxHealth;
        isDead = false;
        controller.enabled = true;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}