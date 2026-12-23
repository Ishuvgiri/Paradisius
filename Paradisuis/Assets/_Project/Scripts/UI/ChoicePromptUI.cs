using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Paradisius.UI
{
    /// <summary>
    /// Displays Stay and Climb choices and invokes their callbacks.
    /// </summary>
    public sealed class ChoicePromptUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup choiceGroup;
        [SerializeField] private Button stayButton;
        [SerializeField] private Button climbButton;
        [SerializeField] private TMP_Text stayLabel;
        [SerializeField] private TMP_Text climbLabel;

        private Action stayAction;
        private Action climbAction;

        private void Awake()
        {
            if (choiceGroup == null || stayButton == null || climbButton == null)
            {
                Debug.LogError("ChoicePromptUI has missing Inspector references.", this);
                enabled = false;
                return;
            }

            if (stayLabel != null)
            {
                stayLabel.text = "Stay";
            }

            if (climbLabel != null)
            {
                climbLabel.text = "Climb";
            }

            choiceGroup.alpha = 0f;
            choiceGroup.interactable = false;
            choiceGroup.blocksRaycasts = false;
        }

        /// <summary>
        /// Shows the two choices and stores their callbacks.
        /// </summary>
        public void Show(Action onStay, Action onClimb)
        {
            if (onStay == null || onClimb == null)
            {
                Debug.LogError("ChoicePromptUI requires callbacks for both choices.", this);
                return;
            }

            stayAction = onStay;
            climbAction = onClimb;
            stayButton.onClick.RemoveListener(ChooseStay);
            climbButton.onClick.RemoveListener(ChooseClimb);
            stayButton.onClick.AddListener(ChooseStay);
            climbButton.onClick.AddListener(ChooseClimb);

            choiceGroup.alpha = 1f;
            choiceGroup.interactable = true;
            choiceGroup.blocksRaycasts = true;
        }

        private void ChooseStay()
        {
            Action callback = stayAction;
            Hide();
            callback?.Invoke();
        }

        private void ChooseClimb()
        {
            Action callback = climbAction;
            Hide();
            callback?.Invoke();
        }

        private void Hide()
        {
            choiceGroup.alpha = 0f;
            choiceGroup.interactable = false;
            choiceGroup.blocksRaycasts = false;
            stayAction = null;
            climbAction = null;
        }
    }
}
