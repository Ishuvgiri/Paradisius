using TMPro;
using UnityEngine;

namespace Paradisius.UI
{
    /// <summary>
    /// Shows the dash tutorial prompt.
    /// </summary>
    public sealed class DashPromptUI : MonoBehaviour
    {
        [SerializeField] private GameObject promptRoot;
        [SerializeField] private TMP_Text promptText;

        private void Awake()
        {
            if (promptRoot == null || promptText == null)
            {
                Debug.LogError("DashPromptUI has missing Inspector references.", this);
                enabled = false;
                return;
            }

            promptText.text = "Shift to dash";
            promptRoot.SetActive(false);
        }

        /// <summary>
        /// Sets whether the dash prompt is visible.
        /// </summary>
        public void SetVisible(bool visible)
        {
            if (promptRoot != null)
            {
                promptRoot.SetActive(visible);
            }
        }
    }
}
