using NUnit.Framework;

namespace Paradisius.Doubt.Tests
{
    /// <summary>
    /// Edit-mode tests for retry timing.
    /// </summary>
    public class RetryTimerTests
    {
        /// <summary>
        /// Verifies elapsed time and running state across a normal retry.
        /// </summary>
        [Test]
        public void EndReturnsElapsedTimeAndStopsTimer()
        {
            var timer = new RetryTimer();

            timer.Begin(12f);
            Assert.That(timer.IsRunning, Is.True);

            float elapsed = timer.End(14.5f);

            Assert.That(elapsed, Is.EqualTo(2.5f).Within(0.0001f));
            Assert.That(timer.IsRunning, Is.False);
        }

        /// <summary>
        /// Verifies a negative elapsed interval is clamped to zero.
        /// </summary>
        [Test]
        public void EndClampsNegativeElapsedTimeToZero()
        {
            var timer = new RetryTimer();
            timer.Begin(5f);

            Assert.That(timer.End(4f), Is.EqualTo(0f));
            Assert.That(timer.IsRunning, Is.False);
        }

        /// <summary>
        /// Verifies ending an idle timer returns zero.
        /// </summary>
        [Test]
        public void EndWhenNotRunningReturnsZero()
        {
            var timer = new RetryTimer();

            Assert.That(timer.End(10f), Is.EqualTo(0f));
            Assert.That(timer.IsRunning, Is.False);
        }
    }
}
