using UnityEngine;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Configures scoring zones and tier thresholds for the Doubt engine.
    /// </summary>
    [System.Serializable]
    public class DoubtConfig
    {
        [Tooltip("Weight applied to retry urgency.")]
        [SerializeField] private float urgencyWeight = 0.4f;

        [Tooltip("Weight applied to deaths on the current obstacle.")]
        [SerializeField] private float deathWeight = 0.9f;

        [Tooltip("Seconds used to scale retry urgency to a 0-to-1 range.")]
        [SerializeField] private float urgencyDivisor = 10f;

        [Tooltip("Lower retry zone boundary in seconds.")]
        [SerializeField] private float mashingZoneCutoff = 1f;

        [Tooltip("Upper retry zone boundary in seconds.")]
        [SerializeField] private float normalZoneCutoff = 2f;

        [Tooltip("Waiting zone boundary in seconds.")]
        [SerializeField] private float waitingZoneCutoff = 6f;

        [Tooltip("Bonus applied to retries faster than the mashing zone cutoff.")]
        [SerializeField] private float mashingBonus = 1.4f;

        [Tooltip("Bonus applied during the normal retry zone.")]
        [SerializeField] private float normalBonus = 0.8f;

        [Tooltip("Bonus applied during the waiting retry zone.")]
        [SerializeField] private float waitingBonus = 0.4f;

        [Tooltip("Highest rounded score considered Protective.")]
        [SerializeField] private int protectiveThreshold = 2;

        [Tooltip("Highest rounded score considered Assertive.")]
        [SerializeField] private int assertiveThreshold = 4;

        [Tooltip("Highest rounded score considered AngryManipulation.")]
        [SerializeField] private int angryManipulationThreshold = 6;

        [Tooltip("Attempts that clear this quickly qualify for a Success line.")]
        [SerializeField] private float fastClearThreshold = 10f;

        /// <summary>Gets or sets the weight applied to retry urgency.</summary>
        public float UrgencyWeight
        {
            get { return urgencyWeight; }
            set { urgencyWeight = value; }
        }

        /// <summary>Gets or sets the weight applied to obstacle deaths.</summary>
        public float DeathWeight
        {
            get { return deathWeight; }
            set { deathWeight = value; }
        }

        /// <summary>Gets or sets the seconds used to divide retry delay urgency.</summary>
        public float UrgencyDivisor
        {
            get { return urgencyDivisor; }
            set { urgencyDivisor = value; }
        }

        /// <summary>Gets or sets the lower retry-zone cutoff.</summary>
        public float MashingZoneCutoff
        {
            get { return mashingZoneCutoff; }
            set { mashingZoneCutoff = value; }
        }

        /// <summary>Gets or sets the normal retry-zone cutoff.</summary>
        public float NormalZoneCutoff
        {
            get { return normalZoneCutoff; }
            set { normalZoneCutoff = value; }
        }

        /// <summary>Gets or sets the waiting retry-zone cutoff.</summary>
        public float WaitingZoneCutoff
        {
            get { return waitingZoneCutoff; }
            set { waitingZoneCutoff = value; }
        }

        /// <summary>Gets or sets the mashing bonus.</summary>
        public float MashingBonus
        {
            get { return mashingBonus; }
            set { mashingBonus = value; }
        }

        /// <summary>Gets or sets the normal retry bonus.</summary>
        public float NormalBonus
        {
            get { return normalBonus; }
            set { normalBonus = value; }
        }

        /// <summary>Gets or sets the waiting retry bonus.</summary>
        public float WaitingBonus
        {
            get { return waitingBonus; }
            set { waitingBonus = value; }
        }

        /// <summary>Gets or sets the Protective tier threshold.</summary>
        public int ProtectiveThreshold
        {
            get { return protectiveThreshold; }
            set { protectiveThreshold = value; }
        }

        /// <summary>Gets or sets the Assertive tier threshold.</summary>
        public int AssertiveThreshold
        {
            get { return assertiveThreshold; }
            set { assertiveThreshold = value; }
        }

        /// <summary>Gets or sets the AngryManipulation tier threshold.</summary>
        public int AngryManipulationThreshold
        {
            get { return angryManipulationThreshold; }
            set { angryManipulationThreshold = value; }
        }

        /// <summary>Gets or sets the completion time considered a fast clear.</summary>
        public float FastClearThreshold
        {
            get { return fastClearThreshold; }
            set { fastClearThreshold = value; }
        }
    }
}
