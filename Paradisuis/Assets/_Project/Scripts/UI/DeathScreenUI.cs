using System.Collections;
using Paradisius.Core;
using Paradisius.Doubt;
using TMPro;
using UnityEngine;

namespace Paradisius.UI
{
    /// <summary>
    /// Displays the kind death-screen line and retry prompt.
    /// </summary>
    public sealed class DeathScreenUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup screenGroup;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private TMP_Text retryText;
        [SerializeField] private GameFlowController gameFlow;
        [SerializeField, Min(0f)] private float fadeSeconds = 0.4f;

        private Coroutine fadeRoutine;

        private void Awake()
        {
            if (screenGroup == null || messageText == null || retryText == null || gameFlow == null)
            {
                Debug.LogError("DeathScreenUI has missing Inspector references.", this);
                enabled = false;
                return;
            }

            retryText.text = "Press R";
            screenGroup.alpha = 0f;
            screenGroup.interactable = false;
            screenGroup.blocksRaycasts = false;
        }

        private void OnEnable()
        {
            DoubtEngine.OnLinePlayed += HandleLinePlayed;
            if (gameFlow != null)
            {
                gameFlow.RetryAccepted += Hide;
            }
        }

        private void OnDisable()
        {
            DoubtEngine.OnLinePlayed -= HandleLinePlayed;
            if (gameFlow != null)
            {
                gameFlow.RetryAccepted -= Hide;
            }

            if (fadeRoutine != null)
            {
                StopCoroutine(fadeRoutine);
                fadeRoutine = null;
            }
        }

        private void HandleLinePlayed(string line, LineKind lineKind)
        {
            if (lineKind != LineKind.DeathScreen)
            {
                return;
            }

            messageText.text = line;
            FadeTo(1f);
        }

        private void Hide()
        {
            if (fadeRoutine != null)
            {
                StopCoroutine(fadeRoutine);
                fadeRoutine = null;
            }

            screenGroup.alpha = 0f;
            screenGroup.interactable = false;
            screenGroup.blocksRaycasts = false;
        }

        private void FadeTo(float targetAlpha)
        {
            if (fadeRoutine != null)
            {
                StopCoroutine(fadeRoutine);
            }

            fadeRoutine = StartCoroutine(Fade(targetAlpha));
        }

        private IEnumerator Fade(float targetAlpha)
        {
            float startAlpha = screenGroup.alpha;
            float duration = Mathf.Max(0f, fadeSeconds);
            if (duration <= 0f)
            {
                screenGroup.alpha = targetAlpha;
            }
            else
            {
                float elapsed = 0f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    screenGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                    yield return null;
                }

                screenGroup.alpha = targetAlpha;
            }

            screenGroup.interactable = targetAlpha > 0f;
            screenGroup.blocksRaycasts = targetAlpha > 0f;
            fadeRoutine = null;
        }
    }
}
