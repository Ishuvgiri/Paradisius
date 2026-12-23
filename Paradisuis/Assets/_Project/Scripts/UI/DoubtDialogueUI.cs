using System.Collections;
using Paradisius.Doubt;
using TMPro;
using UnityEngine;

namespace Paradisius.UI
{
    /// <summary>
    /// Shows Doubt dialogue immediately, types it out, and fades it on a timer.
    /// </summary>
    public sealed class DoubtDialogueUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private CanvasGroup dialogueGroup;
        [SerializeField, Min(1f)] private float wordsPerMinute = 168f;
        [SerializeField, Min(0f)] private float visibleSeconds = 6f;
        [SerializeField, Min(0f)] private float fadeSeconds = 0.9f;

        private Coroutine displayRoutine;

        private void Awake()
        {
            if (dialogueText == null || dialogueGroup == null)
            {
                Debug.LogError("DoubtDialogueUI requires a text and CanvasGroup reference.", this);
                enabled = false;
                return;
            }

            dialogueGroup.alpha = 0f;
        }

        private void OnEnable()
        {
            DoubtEngine.OnLinePlayed += HandleLinePlayed;
        }

        private void OnDisable()
        {
            DoubtEngine.OnLinePlayed -= HandleLinePlayed;
            if (displayRoutine != null)
            {
                StopCoroutine(displayRoutine);
                displayRoutine = null;
            }
        }

        private void HandleLinePlayed(string line, LineKind lineKind)
        {
            if (lineKind == LineKind.DeathScreen)
            {
                return;
            }

            if (displayRoutine != null)
            {
                StopCoroutine(displayRoutine);
            }

            dialogueText.text = line;
            dialogueText.maxVisibleCharacters = 0;
            dialogueGroup.alpha = 1f;
            displayRoutine = StartCoroutine(DisplayLine());
        }

        private IEnumerator DisplayLine()
        {
            dialogueText.ForceMeshUpdate();
            int characterCount = dialogueText.textInfo.characterCount;
            float characterDelay = 30f / (Mathf.Max(1f, wordsPerMinute) * 5f);
            float nextCharacterTime = Time.realtimeSinceStartup;

            for (int visibleCount = 1; visibleCount <= characterCount; visibleCount++)
            {
                float remainingDelay = nextCharacterTime - Time.realtimeSinceStartup;
                if (remainingDelay > 0f)
                {
                    yield return new WaitForSecondsRealtime(remainingDelay);
                }

                dialogueText.maxVisibleCharacters = visibleCount;
                nextCharacterTime += characterDelay;
            }

            dialogueText.maxVisibleCharacters = int.MaxValue;
            yield return new WaitForSecondsRealtime(visibleSeconds);
            yield return FadeOut();
            displayRoutine = null;
        }

        private IEnumerator FadeOut()
        {
            float duration = Mathf.Max(0f, fadeSeconds);
            if (duration <= 0f)
            {
                dialogueGroup.alpha = 0f;
                yield break;
            }

            float startAlpha = dialogueGroup.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                dialogueGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / duration);
                yield return null;
            }

            dialogueGroup.alpha = 0f;
        }
    }
}
