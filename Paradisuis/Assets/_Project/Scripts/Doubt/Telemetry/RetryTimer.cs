using System;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Measures elapsed time between a death and a retry without Unity dependencies.
    /// </summary>
    public class RetryTimer
    {
        private float beginTime;

        /// <summary>Gets whether the timer has begun and has not ended.</summary>
        public bool IsRunning { get; private set; }

        /// <summary>Starts or restarts the timer at the supplied time.</summary>
        public void Begin(float now)
        {
            beginTime = now;
            IsRunning = true;
        }

        /// <summary>
        /// Ends the timer and returns the non-negative elapsed time.
        /// Returns zero if the timer is not running.
        /// </summary>
        public float End(float now)
        {
            if (!IsRunning)
            {
                return 0f;
            }

            IsRunning = false;
            return Math.Max(0f, now - beginTime);
        }
    }
}
