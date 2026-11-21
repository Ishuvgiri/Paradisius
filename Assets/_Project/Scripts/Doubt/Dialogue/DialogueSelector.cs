using System.Collections.Generic;
using UnityEngine;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Selects random lines from a dialogue pool without repeating the previous line.
    /// </summary>
    public class DialogueSelector : MonoBehaviour
    {
        private readonly Dictionary<DialoguePool, string> previouslyUsedLines =
            new Dictionary<DialoguePool, string>();

        /// <summary>
        /// Selects a line from a pool, excluding the line previously used for that pool.
        /// </summary>
        public string PickLine(DialoguePool pool)
        {
            if (pool == null || !pool.HasLines)
            {
                return null;
            }

            IReadOnlyList<string> lines = pool.Lines;
            int count = lines.Count;

            if (count == 1)
            {
                string soleLine = lines[0];
                previouslyUsedLines[pool] = soleLine;
                return soleLine;
            }

            previouslyUsedLines.TryGetValue(pool, out string previousLine);
            List<int> availableIndices = new List<int>(count - 1);

            for (int index = 0; index < count; index++)
            {
                if (lines[index] != previousLine)
                {
                    availableIndices.Add(index);
                }
            }

            int choice = availableIndices.Count == 0
                ? 0
                : availableIndices[Random.Range(0, availableIndices.Count)];
            string selectedLine = lines[choice];
            previouslyUsedLines[pool] = selectedLine;
            return selectedLine;
        }
    }
}
