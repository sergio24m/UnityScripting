using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 6.0f;
    [SerializeField] private float runSpeed = 10.0f;
    [SerializeField] private float jumpSpeed = 8.5f;
    [SerializeField] private float doubleJumpSpeed = 9.4f;
    [SerializeField] private float tripleJumpSpeed = 10.4f;
    [SerializeField] private float longJumpSpeed = 13.0f;
    [SerializeField] private float longJumpUpSpeed = 5.5f;
    [SerializeField] private float gravity = 24.0f;
    [SerializeField] private float jumpHoldGravity = 13.0f;
    [SerializeField] private float jumpHoldDuration = 0.18f;
    [SerializeField] private float groundAcceleration = 28.0f;
    [SerializeField] private float airAcceleration = 10.0f;
    [SerializeField] private float groundFriction = 20.0f;
    [SerializeField] private float turnSpeed = 720.0f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpChainWindow = 0.85f;
    [SerializeField] private float fallLimit = -10.0f;

    private CharacterController characterController;
    private Vector3 horizontalVelocity;
    private Vector3 respawnPosition;
    private float verticalVelocity;
    private float timeSinceGrounded;
    private float timeSinceLastJump = float.MaxValue;
    private float jumpHoldRemaining;
    private int consecutiveJumpCount;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        respawnPosition = transform.position;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;
        if (transform.position.y < fallLimit)
        {
            Respawn();
            return;
        }

        Vector2 movementInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical"));
        movementInput = Vector2.ClampMagnitude(movementInput, 1.0f);

        Vector3 inputDirection = GetCameraRelativeDirection(movementInput);
        bool grounded = characterController.isGrounded;
        if (grounded)
        {
            timeSinceGrounded = 0.0f;
            if (verticalVelocity < 0.0f)
            {
                verticalVelocity = -2.0f;
            }
        }
        else
        {
            timeSinceGrounded += deltaTime;
        }

        timeSinceLastJump += deltaTime;
        if (grounded && timeSinceLastJump > jumpChainWindow)
        {
            consecutiveJumpCount = 0;
        }

        UpdateHorizontalVelocity(inputDirection, movementInput.magnitude, grounded, deltaTime);
        if (Input.GetButtonDown("Jump") && (grounded || timeSinceGrounded <= coyoteTime))
        {
            StartJump(inputDirection, movementInput.magnitude);
        }

        float currentGravity = verticalVelocity > 0.0f &&
                               jumpHoldRemaining > 0.0f &&
                               Input.GetButton("Jump")
            ? jumpHoldGravity
            : gravity;
        verticalVelocity -= currentGravity * deltaTime;
        jumpHoldRemaining = Mathf.Max(0.0f, jumpHoldRemaining - deltaTime);

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        characterController.Move(velocity * deltaTime);
        RotateTowardsMovement(inputDirection, deltaTime);
    }

    private Vector3 GetCameraRelativeDirection(Vector2 movementInput)
    {
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            forward = Vector3.ProjectOnPlane(mainCamera.transform.forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(mainCamera.transform.right, Vector3.up).normalized;
        }

        return (forward * movementInput.y + right * movementInput.x).normalized;
    }

    private void UpdateHorizontalVelocity(Vector3 inputDirection, float inputMagnitude, bool grounded, float deltaTime)
    {
        if (inputMagnitude > 0.01f)
        {
            float maximumSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            Vector3 desiredVelocity = inputDirection * maximumSpeed * inputMagnitude;
            float acceleration = grounded ? groundAcceleration : airAcceleration;
            if (Vector3.Dot(horizontalVelocity, desiredVelocity) < 0.0f)
            {
                acceleration *= 1.5f;
            }

            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                desiredVelocity,
                acceleration * deltaTime);
        }
        else
        {
            float friction = grounded ? groundFriction : airAcceleration * 0.25f;
            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                Vector3.zero,
                friction * deltaTime);
        }
    }

    private void StartJump(Vector3 inputDirection, float inputMagnitude)
    {
        bool longJump = Input.GetKey(KeyCode.LeftControl) &&
                        horizontalVelocity.magnitude >= walkSpeed * 0.6f;
        if (longJump)
        {
            Vector3 direction = inputMagnitude > 0.1f
                ? inputDirection
                : horizontalVelocity.normalized;
            horizontalVelocity = direction * longJumpSpeed;
            verticalVelocity = longJumpUpSpeed;
            consecutiveJumpCount = 0;
        }
        else
        {
            if (timeSinceLastJump > jumpChainWindow || inputMagnitude < 0.1f)
            {
                consecutiveJumpCount = 0;
            }

            consecutiveJumpCount = Mathf.Min(consecutiveJumpCount + 1, 3);
            verticalVelocity = jumpSpeed;
            if (consecutiveJumpCount == 2)
            {
                verticalVelocity = doubleJumpSpeed;
            }
            else if (consecutiveJumpCount == 3 &&
                     inputMagnitude > 0.5f &&
                     horizontalVelocity.magnitude >= walkSpeed * 0.8f)
            {
                verticalVelocity = tripleJumpSpeed;
            }
            else if (consecutiveJumpCount == 3)
            {
                consecutiveJumpCount = 1;
            }
        }

        jumpHoldRemaining = jumpHoldDuration;
        timeSinceLastJump = 0.0f;
        timeSinceGrounded = coyoteTime + 1.0f;
    }

    private void RotateTowardsMovement(Vector3 inputDirection, float deltaTime)
    {
        Vector3 facingDirection = inputDirection.sqrMagnitude > 0.001f
            ? inputDirection
            : horizontalVelocity.normalized;
        if (facingDirection.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(facingDirection, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * deltaTime);
    }

    public void SetRespawnPosition(Vector3 position)
    {
        respawnPosition = position;
    }

    public void Respawn()
    {
        if (!CoinCounter.RegisterDeath())
        {
            characterController.enabled = false;
            enabled = false;
            return;
        }

        characterController.enabled = false;
        transform.position = respawnPosition;
        ResetMotion();
        characterController.enabled = true;
    }

    public void TeleportTo(Vector3 position)
    {
        characterController.enabled = false;
        transform.position = position;
        respawnPosition = position;
        ResetMotion();
        characterController.enabled = true;
    }

    private void ResetMotion()
    {
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0.0f;
        timeSinceGrounded = 0.0f;
        timeSinceLastJump = float.MaxValue;
        jumpHoldRemaining = 0.0f;
        consecutiveJumpCount = 0;
    }
}
