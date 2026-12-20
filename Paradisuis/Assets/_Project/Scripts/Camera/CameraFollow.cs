using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 followVelocity;

    private void Awake()
    {
        if (target == null)
        {
            Debug.LogError("CameraFollow needs a target. Assign the player in the Inspector.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref followVelocity,
            Mathf.Max(0.01f, smoothTime));
    }
}
