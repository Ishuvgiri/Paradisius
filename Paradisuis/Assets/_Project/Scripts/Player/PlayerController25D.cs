using System;
using UnityEngine;

namespace Paradisius.Player
{
    /// <summary>
    /// Controls 2.5D movement, jumping, dashing, death, and respawning.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public sealed class PlayerController25D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 6f;
        [SerializeField, Min(0f)] private float jumpHeight = 2.2f;
        [SerializeField, Min(0.01f)] private float gravityMultiplier = 2f;
        [SerializeField, Range(0f, 1f)] private float jumpCutMultiplier = 0.5f;
        [SerializeField, Min(0f)] private float coyoteTime = 0.1f;
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField, Min(0f)] private float groundPadding = 0.1f;
        [SerializeField] private MonoBehaviour inputSource;

        [Header("Dash")]
        [SerializeField] private bool dashUnlocked;
        [SerializeField, Min(0f)] private float dashDistance = 4f;
        [SerializeField, Min(0.01f)] private float dashDuration = 0.16f;
        [SerializeField, Min(0f)] private float dashCooldown = 0.8f;

        private Rigidbody body;
        private Collider playerCollider;
        private IPlayerInput playerInput;
        private float horizontalInput;
        private float lastGroundedTime = float.NegativeInfinity;
        private float lastJumpPressedTime = float.NegativeInfinity;
        private float dashRemaining;
        private float nextDashTime;
        private float dashDirection = 1f;
        private bool jumpWasHeld;
        private bool jumpReleasePending;
        private bool jumpInProgress;
        private bool dashRequested;
        private bool bodyWasKinematic;
        private bool inputEnabled = true;

        /// <summary>Raised when the player dies.</summary>
        public event Action<PlayerController25D> PlayerDied;

        /// <summary>Raised when the player presses retry.</summary>
        public event Action RetryRequested;

        /// <summary>Gets whether the player is currently dead.</summary>
        public bool IsDead { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            playerCollider = GetComponent<Collider>();
            playerInput = ResolveInput();

            if (playerInput == null)
            {
                Debug.LogError(
                    "PlayerController25D requires a component that implements IPlayerInput.",
                    this);
                enabled = false;
                return;
            }

            body.constraints |= RigidbodyConstraints.FreezePositionZ
                | RigidbodyConstraints.FreezeRotation;
            body.useGravity = false;

            Vector3 position = body.position;
            position.z = 0f;
            body.position = position;
        }

        private void Update()
        {
            if (!inputEnabled)
            {
                horizontalInput = 0f;
                dashRequested = false;
                lastJumpPressedTime = float.NegativeInfinity;
                jumpReleasePending = false;
                return;
            }

            if (IsDead)
            {
                if (playerInput.RetryPressed)
                {
                    RetryRequested?.Invoke();
                }

                return;
            }

            horizontalInput = Mathf.Clamp(playerInput.Horizontal, -1f, 1f);
            if (Mathf.Abs(horizontalInput) > 0.01f)
            {
                dashDirection = Mathf.Sign(horizontalInput);
            }

            if (playerInput.JumpPressed)
            {
                lastJumpPressedTime = Time.time;
            }

            bool jumpHeld = playerInput.JumpHeld;
            if (jumpWasHeld && !jumpHeld)
            {
                jumpReleasePending = true;
            }

            jumpWasHeld = jumpHeld;

            if (playerInput.DashPressed)
            {
                dashRequested = true;
            }

            if (playerInput.RetryPressed)
            {
                RetryRequested?.Invoke();
            }

            if (IsGrounded())
            {
                lastGroundedTime = Time.time;
            }
        }

        private void FixedUpdate()
        {
            if (IsDead)
            {
                return;
            }

            if (!inputEnabled)
            {
                Vector3 blockedVelocity = body.linearVelocity;
                blockedVelocity.x = 0f;
                blockedVelocity.z = 0f;
                body.linearVelocity = blockedVelocity;
                body.AddForce(Physics.gravity * gravityMultiplier, ForceMode.Acceleration);
                return;
            }

            Vector3 velocity = body.linearVelocity;
            if (jumpReleasePending && jumpInProgress && velocity.y > 0f)
            {
                velocity.y *= jumpCutMultiplier;
                body.linearVelocity = velocity;
                jumpInProgress = false;
            }

            jumpReleasePending = false;

            if (IsGrounded())
            {
                lastGroundedTime = Time.time;
                if (body.linearVelocity.y <= 0f)
                {
                    jumpInProgress = false;
                }
            }

            if (HasBufferedJump())
            {
                float effectiveGravity = Mathf.Abs(Physics.gravity.y) * gravityMultiplier;
                if (effectiveGravity <= 0f)
                {
                    Debug.LogError("Player jump requires non-zero vertical gravity.", this);
                    lastJumpPressedTime = float.NegativeInfinity;
                }
                else
                {
                    velocity = body.linearVelocity;
                    velocity.y = Mathf.Sqrt(2f * effectiveGravity * jumpHeight);
                    if (!playerInput.JumpHeld)
                    {
                        velocity.y *= jumpCutMultiplier;
                    }

                    body.linearVelocity = velocity;
                    jumpInProgress = playerInput.JumpHeld;
                    lastGroundedTime = float.NegativeInfinity;
                    lastJumpPressedTime = float.NegativeInfinity;
                }
            }

            if (dashRequested)
            {
                dashRequested = false;
                TryBeginDash();
            }

            if (dashRemaining > 0f)
            {
                velocity = body.linearVelocity;
                velocity.x = dashDirection * dashDistance / dashDuration;
                velocity.y = 0f;
                velocity.z = 0f;
                body.linearVelocity = velocity;
                dashRemaining = Mathf.Max(0f, dashRemaining - Time.fixedDeltaTime);
                return;
            }

            velocity = body.linearVelocity;
            velocity.x = horizontalInput * moveSpeed;
            velocity.z = 0f;
            body.linearVelocity = velocity;
            body.AddForce(Physics.gravity * gravityMultiplier, ForceMode.Acceleration);
        }

        /// <summary>
        /// Sets whether this level has unlocked the dash ability.
        /// </summary>
        public void SetDashUnlocked(bool unlocked)
        {
            dashUnlocked = unlocked;
        }

        /// <summary>
        /// Enables or blocks movement and player action input.
        /// </summary>
        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            if (!enabled)
            {
                horizontalInput = 0f;
                dashRequested = false;
                lastJumpPressedTime = float.NegativeInfinity;
                jumpReleasePending = false;
            }
        }

        /// <summary>
        /// Stops the player and raises the death event once.
        /// </summary>
        public void Die()
        {
            if (IsDead)
            {
                return;
            }

            IsDead = true;
            bodyWasKinematic = body.isKinematic;
            body.linearVelocity = Vector3.zero;
            body.isKinematic = true;
            dashRemaining = 0f;
            dashRequested = false;
            PlayerDied?.Invoke(this);
        }

        /// <summary>
        /// Moves the player to a checkpoint and restores movement.
        /// </summary>
        public void Respawn(Vector3 position)
        {
            bool restoreKinematic = IsDead ? bodyWasKinematic : body.isKinematic;
            body.isKinematic = false;
            body.position = new Vector3(position.x, position.y, 0f);
            body.linearVelocity = Vector3.zero;
            body.isKinematic = restoreKinematic;

            IsDead = false;
            jumpInProgress = false;
            jumpReleasePending = false;
            dashRemaining = 0f;
            dashRequested = false;
            lastGroundedTime = float.NegativeInfinity;
            lastJumpPressedTime = float.NegativeInfinity;
        }

        private IPlayerInput ResolveInput()
        {
            if (inputSource != null)
            {
                IPlayerInput assignedInput = inputSource as IPlayerInput;
                if (assignedInput == null)
                {
                    Debug.LogError("The assigned input source does not implement IPlayerInput.", this);
                }

                return assignedInput;
            }

            MonoBehaviour[] behaviours = GetComponents<MonoBehaviour>();
            for (int index = 0; index < behaviours.Length; index++)
            {
                IPlayerInput candidate = behaviours[index] as IPlayerInput;
                if (candidate != null)
                {
                    return candidate;
                }
            }

            return null;
        }

        private bool IsGrounded()
        {
            float distance = playerCollider.bounds.extents.y + groundPadding;
            return Physics.Raycast(
                body.position,
                Vector3.down,
                distance,
                groundLayers,
                QueryTriggerInteraction.Ignore);
        }

        private bool HasBufferedJump()
        {
            return Time.time - lastJumpPressedTime <= jumpBufferTime
                && Time.time - lastGroundedTime <= coyoteTime;
        }

        private void TryBeginDash()
        {
            if (!dashUnlocked || Time.time < nextDashTime)
            {
                return;
            }

            dashRemaining = dashDuration;
            nextDashTime = Time.time + dashCooldown;
        }
    }
}
