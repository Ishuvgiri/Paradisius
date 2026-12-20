using System;
using Paradisius.Doubt;
using Paradisius.Level;
using Paradisius.Player;
using UnityEngine;

namespace Paradisius.Core
{
    /// <summary>
    /// Identifies the current level-flow phase.
    /// </summary>
    public enum GameFlowState
    {
        Intro,
        Playing,
        Dead,
        Dialogue,
        Choice
    }

    /// <summary>
    /// Coordinates death, retry timing, checkpoint respawns, and input blocking.
    /// </summary>
    public sealed class GameFlowController : MonoBehaviour
    {
        [SerializeField] private PlayerController25D player;
        [SerializeField] private DoubtEngine doubtEngine;
        [SerializeField] private CheckpointManager checkpointManager;

        private readonly RetryTimer retryTimer = new RetryTimer();
        private ObstacleSection activeSection;
        private float levelStartedAt;

        /// <summary>Raised when the flow state changes.</summary>
        public event Action<GameFlowState> StateChanged;

        /// <summary>Raised after a death retry has respawned the player.</summary>
        public event Action RetryAccepted;

        /// <summary>Gets the current flow state.</summary>
        public GameFlowState State { get; private set; }

        /// <summary>Gets elapsed level time in scaled seconds.</summary>
        public float LevelElapsedTime
        {
            get { return Mathf.Max(0f, Time.time - levelStartedAt); }
        }

        private void Awake()
        {
            if (player == null || doubtEngine == null || checkpointManager == null)
            {
                Debug.LogError(
                    "GameFlowController requires player, DoubtEngine, and CheckpointManager references.",
                    this);
                enabled = false;
                return;
            }

            player.PlayerDied += HandlePlayerDied;
            player.RetryRequested += HandleRetryRequested;
        }

        private void OnDestroy()
        {
            if (player != null)
            {
                player.PlayerDied -= HandlePlayerDied;
                player.RetryRequested -= HandleRetryRequested;
            }
        }

        /// <summary>
        /// Enters the intro state and starts the level clock.
        /// </summary>
        public void BeginIntro()
        {
            levelStartedAt = Time.time;
            SetState(GameFlowState.Intro);
        }

        /// <summary>
        /// Enables gameplay after the intro.
        /// </summary>
        public void BeginPlaying()
        {
            SetState(GameFlowState.Playing);
        }

        /// <summary>
        /// Blocks player actions while an exit choice is shown.
        /// </summary>
        public void EnterChoice()
        {
            SetState(GameFlowState.Choice);
        }

        /// <summary>
        /// Sets the active section used for death and retry telemetry.
        /// </summary>
        public void SetActiveSection(ObstacleSection section)
        {
            activeSection = section;
        }

        /// <summary>
        /// Clears the active section after it has been completed.
        /// </summary>
        public void ClearActiveSection(ObstacleSection section)
        {
            if (activeSection == section)
            {
                activeSection = null;
            }
        }

        private void HandlePlayerDied(PlayerController25D deadPlayer)
        {
            if (State != GameFlowState.Playing)
            {
                return;
            }

            if (activeSection == null)
            {
                Debug.LogError("Player died without an active obstacle section.", this);
            }

            retryTimer.Begin(Time.unscaledTime);
            SetState(GameFlowState.Dead);
            doubtEngine.OnPlayerDied(activeSection == null ? "Unknown" : activeSection.ObstacleId);
        }

        private void HandleRetryRequested()
        {
            if (State != GameFlowState.Dead)
            {
                return;
            }

            float retryDelay = retryTimer.End(Time.unscaledTime);
            checkpointManager.RespawnPlayer();

            if (activeSection != null)
            {
                activeSection.RecordRespawnAttempt(player);
            }

            SetState(GameFlowState.Playing);
            RetryAccepted?.Invoke();
            doubtEngine.OnPlayerRetried(
                activeSection == null ? "Unknown" : activeSection.ObstacleId,
                retryDelay);
        }

        private void SetState(GameFlowState state)
        {
            State = state;
            player.SetInputEnabled(state != GameFlowState.Intro && state != GameFlowState.Choice);
            StateChanged?.Invoke(state);
        }
    }
}
