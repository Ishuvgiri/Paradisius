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
        /// Records a completed floor.
        /// </summary>
        public void CompleteFloor(string floorId, DoubtTier tier, float time)
        {
            int failCount = 0;
            foreach (ObstacleRecord record in Obstacles.Values)
            {
                failCount += record.DeathCount;
            }

            Floors.Add(new FloorRecord(floorId, failCount, tier, time));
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
