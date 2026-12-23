namespace Paradisius.Doubt
{
    /// <summary>
    /// Represents one computed Doubt state published to listeners.
    /// </summary>
    public readonly struct DoubtState
    {
        /// <summary>Gets the obstacle identifier.</summary>
        public string ObstacleId { get; }

        /// <summary>Gets the number of deaths on this obstacle for this retry.</summary>
        public int DeathCount { get; }

        /// <summary>Gets the time from death to retry.</summary>
        public float RetryDelay { get; }

        /// <summary>Gets the urgency value used to calculate the score.</summary>
        public float Urgency { get; }

        /// <summary>Gets the unrounded score.</summary>
        public float RawScore { get; }

        /// <summary>Gets the score rounded away from zero.</summary>
        public int RoundedScore { get; }

        /// <summary>Gets the selected response tier.</summary>
        public DoubtTier Tier { get; }

        /// <summary>Gets whether this retry qualifies for the extreme-mashing pool.</summary>
        public bool IsExtremeMashing { get; }

        /// <summary>
        /// Initializes a computed Doubt state.
        /// </summary>
        public DoubtState(
            string obstacleId,
            float rawScore,
            int roundedScore,
            DoubtTier tier,
            bool isExtremeMashing)
            : this(obstacleId, 0, 0f, 0f, rawScore, roundedScore, tier, isExtremeMashing)
        {
        }

        /// <summary>
        /// Initializes a computed Doubt state with the scoring inputs.
        /// </summary>
        public DoubtState(
            string obstacleId,
            int deathCount,
            float retryDelay,
            float urgency,
            float rawScore,
            int roundedScore,
            DoubtTier tier,
            bool isExtremeMashing)
        {
            ObstacleId = obstacleId;
            DeathCount = deathCount;
            RetryDelay = retryDelay;
            Urgency = urgency;
            RawScore = rawScore;
            RoundedScore = roundedScore;
            Tier = tier;
            IsExtremeMashing = isExtremeMashing;
        }
    }
}
