using System.Collections.Generic;
using UnityEngine;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Stores dialogue lines that can be selected by the Doubt engine.
    /// </summary>
    [CreateAssetMenu(menuName = "Paradisius/Doubt/Dialogue Pool")]
    public class DialoguePool : ScriptableObject
    {
        [SerializeField] private List<string> lines = new List<string>();

        /// <summary>
        /// Gets the dialogue lines in this pool.
        /// </summary>
        public IReadOnlyList<string> Lines
        {
            get { return lines; }
        }

        /// <summary>
        /// Returns whether this pool has at least one line.
        /// </summary>
        public bool HasLines
        {
            get { return lines != null && lines.Count > 0; }
        }
    }
}
