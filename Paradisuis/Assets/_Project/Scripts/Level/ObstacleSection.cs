using Paradisius.Core;
using Paradisius.Doubt;
using Paradisius.Player;
using UnityEngine;

namespace Paradisius.Level
{
    /// <summary>
    /// Records attempts and clears for one obstacle section.
    /// </summary>
    public sealed class ObstacleSection : MonoBehaviour
    {
        [SerializeField] private string obstacleId;
        [SerializeField] private Collider startTrigger;
        [SerializeField] private Collider endTrigger;
        [SerializeField] private DoubtEngine doubtEngine;
        [SerializeField] private GameFlowController gameFlow;
        [SerializeField] private bool unlockDashOnEnter;

        private PlayerController25D activePlayer;
        private float enteredAt;
        private bool isActive;

        /// <summary>Gets the telemetry identifier for this section.</summary>
        public string ObstacleId
        {
            get { return obstacleId; }
        }

        private void Start()
        {
            if (string.IsNullOrWhiteSpace(obstacleId))
            {
                Debug.LogError("ObstacleSection requires an obstacleId.", this);
            }

            if (doubtEngine == null || gameFlow == null)
            {
                Debug.LogError("ObstacleSection requires DoubtEngine and GameFlowController.", this);
            }

            ValidateTrigger(startTrigger, "startTrigger");
            ValidateTrigger(endTrigger, "endTrigger");
        }

        /// <summary>
        /// Records the player's first entry into this obstacle.
        /// </summary>
        public void Enter(PlayerController25D player)
        {
            if (player == null || isActive)
            {
                return;
            }

            activePlayer = player;
            isActive = true;
            enteredAt = Time.time;
            doubtEngine.RecordAttempt(obstacleId);
            gameFlow.SetActiveSection(this);
            if (unlockDashOnEnter)
            {
                player.SetDashUnlocked(true);
            }
        }

        /// <summary>
        /// Records a new attempt after a respawn into this section.
        /// </summary>
        public void RecordRespawnAttempt(PlayerController25D player)
        {
            if (player == null)
            {
                return;
            }

            activePlayer = player;
            isActive = true;
            enteredAt = Time.time;
            doubtEngine.RecordAttempt(obstacleId);
        }

        /// <summary>
        /// Records completion when the player reaches this section's end trigger.
        /// </summary>
        public void Clear(PlayerController25D player)
        {
            if (!isActive || player == null || player != activePlayer)
            {
                return;
            }

            float completionTime = Mathf.Max(0f, Time.time - enteredAt);
            isActive = false;
            doubtEngine.OnObstacleCleared(obstacleId, completionTime);
            gameFlow.ClearActiveSection(this);
        }

        private void ValidateTrigger(Collider trigger, string fieldName)
        {
            if (trigger == null)
            {
                Debug.LogError("ObstacleSection requires a " + fieldName + " reference.", this);
            }
            else if (!trigger.isTrigger)
            {
                Debug.LogError("ObstacleSection " + fieldName + " must be a trigger.", trigger);
            }
        }
    }
}
