using Paradisius.Player;
using UnityEngine;

namespace Paradisius.Core
{
    /// <summary>
    /// Activates a checkpoint when the player enters its trigger.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class Checkpoint : MonoBehaviour
    {
        [SerializeField] private CheckpointManager checkpointManager;

        private void Start()
        {
            Collider checkpointCollider = GetComponent<Collider>();
            if (!checkpointCollider.isTrigger)
            {
                Debug.LogError("Checkpoint requires a trigger collider.", this);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController25D player = other.GetComponentInParent<PlayerController25D>();
            if (player == null)
            {
                return;
            }

            if (checkpointManager == null)
            {
                Debug.LogError("Checkpoint has no CheckpointManager reference.", this);
                return;
            }

            checkpointManager.SetCheckpoint(transform.position);
        }
    }
}
