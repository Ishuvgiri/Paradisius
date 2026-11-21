namespace Paradisius.Doubt
{
    /// <summary>
    /// Stores summarized telemetry for a completed floor.
    /// </summary>
    public class FloorRecord
    {
        /// <summary>Gets or sets the floor identifier.</summary>
        public string FloorId { get; set; }

        /// <summary>Gets or sets the number of failures on this floor.</summary>
        public int FailCount { get; set; }

        /// <summary>Gets or sets the highest tier reached on this floor.</summary>
        public DoubtTier TierReached { get; set; }

        /// <summary>Gets or sets the floor completion time.</summary>
        public float CompletionTime { get; set; }

        /// <summary>
        /// Initializes a floor record.
        /// </summary>
        public FloorRecord(string floorId, int failCount, DoubtTier tierReached, float completionTime)
        {
            FloorId = floorId;
            FailCount = failCount;
            TierReached = tierReached;
            CompletionTime = completionTime;
        }
    }
}
