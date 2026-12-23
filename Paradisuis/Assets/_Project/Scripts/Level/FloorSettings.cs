using UnityEngine;

namespace Paradisius.Level
{
    /// <summary>
    /// Stores floor-specific darkness and dialogue-box scaling.
    /// </summary>
    [CreateAssetMenu(menuName = "Paradisius/Level/Floor Settings")]
    public sealed class FloorSettings : ScriptableObject
    {
        [SerializeField, Min(0)] private int floorIndex;
        [SerializeField, Min(1)] private int totalFloors = 1;
        [SerializeField, Range(0f, 1f)] private float darkness;
        [SerializeField] private AnimationCurve dialogueBoxScale =
            AnimationCurve.Linear(0f, 1.3f, 1f, 0.7f);

        /// <summary>Gets the zero-based floor index.</summary>
        public int FloorIndex
        {
            get { return floorIndex; }
        }

        /// <summary>Gets the total number of floors.</summary>
        public int TotalFloors
        {
            get { return totalFloors; }
        }

        /// <summary>Gets the floor darkness from 0 to 1.</summary>
        public float Darkness
        {
            get { return darkness; }
        }

        /// <summary>Gets progress through the configured floors from 0 to 1.</summary>
        public float FloorProgress
        {
            get
            {
                return totalFloors <= 1
                    ? 0f
                    : Mathf.Clamp01((float)floorIndex / (totalFloors - 1));
            }
        }

        /// <summary>Gets the dialogue-box scale at this floor's progress.</summary>
        public float DialogueBoxScale
        {
            get { return Mathf.Max(0f, dialogueBoxScale.Evaluate(FloorProgress)); }
        }
    }
}
