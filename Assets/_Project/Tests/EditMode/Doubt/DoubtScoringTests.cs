using NUnit.Framework;

namespace Paradisius.Doubt.Tests
{
    /// <summary>
    /// Edit-mode tests for Doubt scoring behavior.
    /// </summary>
    public class DoubtScoringTests
    {
        private DoubtConfig config;

        /// <summary>
        /// Creates a fresh default configuration before each test.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            config = new DoubtConfig();
        }

        /// <summary>
        /// Verifies example death and retry-delay scores.
        /// </summary>
        [TestCase(1, 8f, 1, DoubtTier.Protective)]
        [TestCase(4, 1f, 5, DoubtTier.AngryManipulation)]
        [TestCase(4, 4f, 5, DoubtTier.AngryManipulation)]
        [TestCase(4, 8f, 4, DoubtTier.Assertive)]
        [TestCase(3, 5f, 4, DoubtTier.Assertive)]
        [TestCase(7, 12f, 7, DoubtTier.Begging)]
        [TestCase(2, 0.5f, 4, DoubtTier.Assertive)]
        public void ExampleScoresResolveToExpectedRoundedTier(
            int deaths,
            float retryDelay,
            int expectedRounded,
            DoubtTier expectedTier)
        {
            float score = DoubtScoring.Score(deaths, retryDelay, config);
            int rounded = DoubtScoring.RoundScore(score);

            Assert.That(rounded, Is.EqualTo(expectedRounded));
            Assert.That(DoubtScoring.GetTier(rounded, config), Is.EqualTo(expectedTier));
        }

        /// <summary>
        /// Verifies extreme mashing for the 0.5-second example.
        /// </summary>
        [Test]
        public void ExampleIsExtremeMashing()
        {
            Assert.That(DoubtScoring.IsExtremeMashing(0.5f, config), Is.True);
            Assert.That(DoubtScoring.IsExtremeMashing(1f, config), Is.False);
        }

        /// <summary>
        /// Verifies retry-delay bonus zone boundaries.
        /// </summary>
        [Test]
        public void ZoneBoundariesUseConfiguredCutoffs()
        {
            Assert.That(DoubtScoring.Bonus(1.99f, config), Is.EqualTo(1.4f).Within(0.0001f));
            Assert.That(DoubtScoring.Bonus(2f, config), Is.EqualTo(0.8f).Within(0.0001f));
            Assert.That(DoubtScoring.Bonus(6f, config), Is.EqualTo(0.8f).Within(0.0001f));
            Assert.That(DoubtScoring.Bonus(6.01f, config), Is.EqualTo(0.4f).Within(0.0001f));
        }

        /// <summary>
        /// Verifies that negative retry delays become zero urgency.
        /// </summary>
        [Test]
        public void NegativeRetryDelayClampsToZero()
        {
            Assert.That(DoubtScoring.RetryUrgency(-3f, config), Is.EqualTo(1f).Within(0.0001f));
        }

        /// <summary>
        /// Verifies midpoint rounding away from zero.
        /// </summary>
        [TestCase(2.5f, 3)]
        [TestCase(3.5f, 4)]
        [TestCase(2.4f, 2)]
        public void RoundScoreUsesAwayFromZero(float score, int expected)
        {
            Assert.That(DoubtScoring.RoundScore(score), Is.EqualTo(expected));
        }
    }
}
