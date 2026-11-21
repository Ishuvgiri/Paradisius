namespace Paradisius.Doubt
{
    /// <summary>
    /// Represents one computed Doubt state published to listeners.
    /// </summary>
    public readonly struct DoubtState
    {
        /// <summary>Gets the obstacle identifier.</summary>
        public string ObstacleId { get; }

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
        {
            ObstacleId = obstacleId;
            RawScore = rawScore;
            RoundedScore = roundedScore;
            Tier = tier;
            IsExtremeMashing = isExtremeMashing;
        }
    }
}
