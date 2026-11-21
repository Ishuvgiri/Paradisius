using System;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Provides deterministic scoring and tier calculations for the Doubt engine.
    /// </summary>
    public static class DoubtScoring
    {
        /// <summary>
        /// Calculates retry urgency after clamping the delay to zero.
        /// </summary>
        public static float RetryUrgency(float retryDelay, DoubtConfig config)
        {
            float divisor = config == null || config.UrgencyDivisor <= 0f ? 10f : config.UrgencyDivisor;
            float clampedDelay = retryDelay < 0f ? 0f : retryDelay;
            float urgency = 1f - Math.Min(clampedDelay / divisor, 1f);
            return urgency;
        }

        /// <summary>
        /// Calculates the retry delay bonus.
        /// </summary>
        public static float Bonus(float retryDelay, DoubtConfig config)
        {
            float t = retryDelay < 0f ? 0f : retryDelay;
            if (t < config.NormalZoneCutoff)
            {
                return config.MashingBonus;
            }

            if (t <= config.WaitingZoneCutoff)
            {
                return config.NormalBonus;
            }

            return config.WaitingBonus;
        }

        /// <summary>
        /// Calculates the raw Doubt score.
        /// </summary>
        public static float Score(int deathCount, float retryDelay, DoubtConfig config)
        {
            float urgency = RetryUrgency(retryDelay, config);
            float bonus = Bonus(retryDelay, config);
            return (deathCount * config.DeathWeight) + (urgency * config.UrgencyWeight) + bonus;
        }

        /// <summary>
        /// Rounds a score away from zero.
        /// </summary>
        public static int RoundScore(float score)
        {
            return (int)Math.Round((double)score, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Converts a rounded score to a Doubt tier.
        /// </summary>
        public static DoubtTier GetTier(int roundedScore, DoubtConfig config)
        {
            if (roundedScore <= config.ProtectiveThreshold)
            {
                return DoubtTier.Protective;
            }

            if (roundedScore <= config.AssertiveThreshold)
            {
                return DoubtTier.Assertive;
            }

            if (roundedScore <= config.AngryManipulationThreshold)
            {
                return DoubtTier.AngryManipulation;
            }

            return DoubtTier.Begging;
        }

        /// <summary>
        /// Returns whether a retry delay qualifies for the extreme-mashing pool.
        /// </summary>
        public static bool IsExtremeMashing(float retryDelay, DoubtConfig config)
        {
            float t = retryDelay < 0f ? 0f : retryDelay;
            return t < config.MashingZoneCutoff;
        }
    }
}
