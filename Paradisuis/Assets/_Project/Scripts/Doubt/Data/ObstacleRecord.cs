using System.Collections.Generic;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Stores telemetry for one obstacle.
    /// </summary>
    public class ObstacleRecord
    {
        /// <summary>Gets or sets the obstacle identifier.</summary>
        public string ObstacleId { get; set; }

        /// <summary>Gets or sets the number of deaths on this obstacle.</summary>
        public int DeathCount { get; set; }

        /// <summary>Gets or sets the number of attempts on this obstacle.</summary>
        public int AttemptCount { get; set; }

        /// <summary>Gets or sets the most recent retry delay.</summary>
        public float LastRetryDelay { get; set; }

        /// <summary>Gets the last five retry delays.</summary>
        public Queue<float> RecentRetryDelays { get; } = new Queue<float>(5);

        /// <summary>Gets or sets whether the obstacle was cleared on the first try.</summary>
        public bool FirstTryCleared { get; set; }

        /// <summary>
        /// Initializes an empty obstacle record.
        /// </summary>
        public ObstacleRecord(string obstacleId)
        {
            ObstacleId = obstacleId;
        }
    }
}
