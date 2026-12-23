using System;
using UnityEngine;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Coordinates telemetry, scoring, tier selection, dialogue, and state publication.
    /// </summary>
    public class DoubtEngine : MonoBehaviour
    {
        [SerializeField] private DoubtConfig config = new DoubtConfig();
        [SerializeField] private DialogueSelector dialogueSelector;

        [Header("Tier Dialogue Pools")]
        [SerializeField] private DialoguePool protectivePool;
        [SerializeField] private DialoguePool assertivePool;
        [SerializeField] private DialoguePool angryManipulationPool;
        [SerializeField] private DialoguePool beggingPool;

        [Header("Special Dialogue Pools")]
        [SerializeField] private DialoguePool extremeMashingPool;
        [SerializeField] private DialoguePool successPool;
        [SerializeField] private DialoguePool deathScreenPool;

        private readonly TelemetryStore telemetryStore = new TelemetryStore();

        /// <summary>
        /// Published once whenever a retry produces a computed Doubt state.
        /// </summary>
        public static event Action<DoubtState> OnDoubtStateChanged;

        /// <summary>
        /// Published after a completed-floor summary has been recorded.
        /// </summary>
        public static event Action<FloorRecord> OnFloorSummaryRecorded;

        /// <summary>
        /// Records a death and plays a line from the DeathScreen pool.
        /// </summary>
        public void OnPlayerDied(string obstacleId)
        {
            telemetryStore.RecordDeath(obstacleId);
            ShowLine(deathScreenPool);
        }

        /// <summary>
        /// Records a retry, calculates state, selects dialogue, and publishes the state.
        /// </summary>
        public void OnPlayerRetried(string obstacleId, float retryDelay)
        {
            telemetryStore.RecordRetry(obstacleId, retryDelay);
            ObstacleRecord record = telemetryStore.GetOrCreateObstacle(obstacleId);

            float rawScore = DoubtScoring.Score(record.DeathCount, retryDelay, config);
            int roundedScore = DoubtScoring.RoundScore(rawScore);
            DoubtTier tier = DoubtScoring.GetTier(roundedScore, config);
            bool extremeMashing = DoubtScoring.IsExtremeMashing(retryDelay, config);
            telemetryStore.RecordDoubtTier(tier);

            DialoguePool selectedPool = extremeMashing
                ? extremeMashingPool
                : GetTierPool(tier);
            ShowLine(selectedPool);

            var state = new DoubtState(
                obstacleId,
                rawScore,
                roundedScore,
                tier,
                extremeMashing);
            OnDoubtStateChanged?.Invoke(state);
        }

        /// <summary>
        /// Records an obstacle clear and plays Success dialogue for qualifying clears.
        /// </summary>
        public void OnObstacleCleared(string obstacleId, float completionTime)
        {
            ObstacleRecord record = telemetryStore.GetOrCreateObstacle(obstacleId);
            bool firstTry = record.DeathCount == 0 && record.AttemptCount <= 1;
            telemetryStore.RecordClear(obstacleId, firstTry, completionTime);

            if (firstTry || completionTime < config.FastClearThreshold)
            {
                ShowLine(successPool);
            }
        }

        /// <summary>
        /// Records and publishes the summary for a completed floor.
        /// </summary>
        public void OnFloorCompleted(string floorId, float completionTime)
        {
            FloorRecord floor = telemetryStore.CompleteFloor(floorId, completionTime);
            OnFloorSummaryRecorded?.Invoke(floor);
        }

        private void Awake()
        {
            if (dialogueSelector == null)
            {
                dialogueSelector = GetComponent<DialogueSelector>();
            }

            if (dialogueSelector == null)
            {
                dialogueSelector = gameObject.AddComponent<DialogueSelector>();
            }
        }

        private void ShowLine(DialoguePool pool)
        {
            string line = dialogueSelector.PickLine(pool);
            if (!string.IsNullOrEmpty(line))
            {
                Debug.Log("[Doubt] " + line);
            }
        }

        private DialoguePool GetTierPool(DoubtTier tier)
        {
            switch (tier)
            {
                case DoubtTier.Protective:
                    return protectivePool;
                case DoubtTier.Assertive:
                    return assertivePool;
                case DoubtTier.AngryManipulation:
                    return angryManipulationPool;
                default:
                    return beggingPool;
            }
        }
    }
}
