using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpImpulse = 6f;
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private float groundPadding = 0.1f;

    private Rigidbody body;
    private Collider playerCollider;
    private float horizontal;
    private bool jumpRequested;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        body.constraints |= RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        velocity.x = horizontal * moveSpeed;
        velocity.z = 0f;
        body.linearVelocity = velocity;

        if (jumpRequested)
        {
            body.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            jumpRequested = false;
        }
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
}
