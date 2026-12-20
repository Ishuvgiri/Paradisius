using System.Collections.Generic;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Holds simple attempt, death, retry, clear, and floor telemetry.
    /// </summary>
    public class TelemetryStore
    {
        /// <summary>Gets obstacle telemetry keyed by obstacle identifier.</summary>
        public Dictionary<string, ObstacleRecord> Obstacles { get; } =
            new Dictionary<string, ObstacleRecord>();

        /// <summary>Gets the completed-floor records.</summary>
        public List<FloorRecord> Floors { get; } = new List<FloorRecord>();

        /// <summary>Gets the number of times the player chose to stay on Paradisius.</summary>
        public int StayCount { get; private set; }

        private int currentFloorDeathCount;
        private DoubtTier currentFloorHighestTier;
        private bool currentFloorHasTier;

        /// <summary>
        /// Records or initializes an attempt for an obstacle.
        /// </summary>
        public void RecordAttempt(string obstacleId)
        {
            ObstacleRecord record = GetOrCreateObstacle(obstacleId);
            record.AttemptCount++;
        }

        /// <summary>
        /// Records a death on an obstacle.
        /// </summary>
        public void RecordDeath(string obstacleId)
        {
            ObstacleRecord record = GetOrCreateObstacle(obstacleId);
            record.DeathCount++;
            record.AttemptCount++;
            currentFloorDeathCount++;
        }

        /// <summary>
        /// Records a retry delay for an obstacle.
        /// </summary>
        public void RecordRetry(string obstacleId, float delay)
        {
            ObstacleRecord record = GetOrCreateObstacle(obstacleId);
            record.LastRetryDelay = delay < 0f ? 0f : delay;
            record.RecentRetryDelays.Enqueue(record.LastRetryDelay);

            if (record.RecentRetryDelays.Count > 5)
            {
                record.RecentRetryDelays.Dequeue();
            }
        }

        /// <summary>
        /// Records an obstacle clear.
        /// </summary>
        public void RecordClear(string obstacleId, bool firstTry, float time)
        {
            ObstacleRecord record = GetOrCreateObstacle(obstacleId);
            record.FirstTryCleared = firstTry;
        }

        /// <summary>
        /// Records the highest Doubt tier reached on the current floor.
        /// </summary>
        public void RecordDoubtTier(DoubtTier tier)
        {
            if (!currentFloorHasTier || (int)tier > (int)currentFloorHighestTier)
            {
                currentFloorHighestTier = tier;
                currentFloorHasTier = true;
            }
        }

        /// <summary>
        /// Records a choice to stay on the current floor.
        /// </summary>
        public void RecordStay()
        {
            StayCount++;
        }

        /// <summary>
        /// Records a completed floor and resets floor-scoped counters.
        /// </summary>
        public FloorRecord CompleteFloor(string floorId, float time)
        {
            DoubtTier highestTier = currentFloorHasTier
                ? currentFloorHighestTier
                : DoubtTier.Protective;
            var floor = new FloorRecord(floorId, currentFloorDeathCount, highestTier, time);
            Floors.Add(floor);

            currentFloorDeathCount = 0;
            currentFloorHighestTier = DoubtTier.Protective;
            currentFloorHasTier = false;
            return floor;
        }

        /// <summary>
        /// Records the supplied tier and completes the floor.
        /// </summary>
        public FloorRecord CompleteFloor(string floorId, DoubtTier tier, float time)
        {
            RecordDoubtTier(tier);
            return CompleteFloor(floorId, time);
        }

        /// <summary>
        /// Gets an obstacle record or creates it if absent.
        /// </summary>
        public ObstacleRecord GetOrCreateObstacle(string obstacleId)
        {
            if (string.IsNullOrEmpty(obstacleId))
            {
                obstacleId = "Unknown";
            }

            ObstacleRecord record;
            if (!Obstacles.TryGetValue(obstacleId, out record))
            {
                record = new ObstacleRecord(obstacleId);
                Obstacles.Add(obstacleId, record);
            }

            return record;
        }
    }
}
