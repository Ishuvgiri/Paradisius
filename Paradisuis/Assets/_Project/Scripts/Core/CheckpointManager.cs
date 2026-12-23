using Paradisius.Player;
using UnityEngine;

namespace Paradisius.Core
{
    /// <summary>
    /// Tracks the latest checkpoint and respawns the player there.
    /// </summary>
    public sealed class CheckpointManager : MonoBehaviour
    {
        [SerializeField] private PlayerController25D player;
        [SerializeField] private Transform initialCheckpoint;

        private Vector3 checkpointPosition;
        private bool hasCheckpoint;

        /// <summary>Gets the current checkpoint position.</summary>
        public Vector3 CheckpointPosition
        {
            get { return checkpointPosition; }
        }

        private void Start()
        {
            if (initialCheckpoint != null)
            {
                SetCheckpoint(initialCheckpoint.position);
            }
            else if (player != null)
            {
                SetCheckpoint(player.transform.position);
            }
            else
            {
                Debug.LogError("CheckpointManager requires a player or initial checkpoint.", this);
            }
        }

        /// <summary>
        /// Stores a new checkpoint position.
        /// </summary>
        public void SetCheckpoint(Vector3 position)
        {
            checkpointPosition = new Vector3(position.x, position.y, 0f);
            hasCheckpoint = true;
        }

        /// <summary>
        /// Respawns the configured player at the latest checkpoint.
        /// </summary>
        public void RespawnPlayer()
        {
            if (player == null)
            {
                Debug.LogError("CheckpointManager has no PlayerController25D reference.", this);
                return;
            }

            if (!hasCheckpoint)
            {
                Debug.LogError("CheckpointManager has no checkpoint to respawn at.", this);
                return;
            }

            player.Respawn(checkpointPosition);
        }
    }
}
