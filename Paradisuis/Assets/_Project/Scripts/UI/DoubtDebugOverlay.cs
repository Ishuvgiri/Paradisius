using Paradisius.Doubt;
using UnityEngine;

namespace Paradisius.UI
{
    /// <summary>
    /// Shows the latest Doubt scoring values when F1 is pressed.
    /// </summary>
    public sealed class DoubtDebugOverlay : MonoBehaviour
    {
        private bool isVisible;
        private bool hasState;
        private DoubtState latestState;
        private string lastLine = string.Empty;

        private void OnEnable()
        {
            DoubtEngine.OnDoubtStateChanged += HandleStateChanged;
            DoubtEngine.OnLinePlayed += HandleLinePlayed;
        }

        private void OnDisable()
        {
            DoubtEngine.OnDoubtStateChanged -= HandleStateChanged;
            DoubtEngine.OnLinePlayed -= HandleLinePlayed;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                isVisible = !isVisible;
            }
        }

        private void OnGUI()
        {
            if (!isVisible)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(12f, 12f, 440f, 185f), GUI.skin.box);
            GUILayout.Label(hasState
                ? "D: " + latestState.DeathCount
                    + "   T: " + latestState.RetryDelay.ToString("F2")
                    + "   U: " + latestState.Urgency.ToString("F2")
                    + "   S: " + latestState.RawScore.ToString("F2")
                    + "   roundedS: " + latestState.RoundedScore
                    + "   tier: " + latestState.Tier
                : "D: 0   T: 0   U: 0   S: 0   roundedS: 0   tier: Protective");
            GUILayout.Label("Last line: " + lastLine);
            GUILayout.EndArea();
        }

        private void HandleStateChanged(DoubtState state)
        {
            latestState = state;
            hasState = true;
        }

        private void HandleLinePlayed(string line, LineKind lineKind)
        {
            lastLine = line;
        }
    }
}
