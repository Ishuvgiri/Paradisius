using System;
using System.Collections;
using Paradisius.Doubt;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Paradisius.UI
{
    /// <summary>
    /// Presents ordered intro or exit lines, advancing on any key.
    /// </summary>
    public sealed class IntroSequenceUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup sequenceGroup;
        [SerializeField] private TMP_Text sequenceText;
        [SerializeField] private Image dimmer;
        [SerializeField, Min(0f)] private float dimmerAlpha = 0.65f;
        [SerializeField, Min(0f)] private float fadeSeconds = 0.35f;
        [SerializeField, Min(0f)] private float minimumLineDisplaySeconds = 1.7f;
        [SerializeField, Min(0f)] private float lineGapSeconds = 0.8f;

        private Coroutine sequenceRoutine;

        private void Awake()
        {
            if (sequenceGroup == null || sequenceText == null || dimmer == null)
            {
                Debug.LogError("IntroSequenceUI has missing Inspector references.", this);
                enabled = false;
                return;
            }

            sequenceGroup.alpha = 0f;
            sequenceGroup.interactable = false;
            sequenceGroup.blocksRaycasts = false;
        }

        /// <summary>
        /// Starts an ordered sequence and invokes its callback after the final line.
        /// </summary>
        public void PlaySequence(DialoguePool pool, Action onComplete)
        {
            if (pool == null || !pool.HasLines)
            {
                Debug.LogError("IntroSequenceUI requires a non-empty dialogue pool.", this);
                return;
            }

            if (sequenceRoutine != null)
            {
                StopCoroutine(sequenceRoutine);
            }

            sequenceRoutine = StartCoroutine(Play(pool, onComplete));
        }

        private IEnumerator Play(DialoguePool pool, Action onComplete)
        {
            sequenceGroup.alpha = 1f;
            sequenceGroup.interactable = true;
            sequenceGroup.blocksRaycasts = true;

            Color dimmerColor = dimmer.color;
            dimmerColor.a = dimmerAlpha;
            dimmer.color = dimmerColor;

            for (int index = 0; index < pool.Lines.Count; index++)
            {
                sequenceText.text = pool.Lines[index];
                yield return new WaitForSecondsRealtime(minimumLineDisplaySeconds);
                while (!Input.anyKeyDown)
                {
                    yield return null;
                }

                float progress = (float)(index + 1) / pool.Lines.Count;
                dimmerColor = dimmer.color;
                dimmerColor.a = Mathf.Lerp(dimmerAlpha, 0.15f, progress);
                dimmer.color = dimmerColor;

                if (index < pool.Lines.Count - 1)
                {
                    sequenceText.text = string.Empty;
                    yield return new WaitForSecondsRealtime(lineGapSeconds);
                }
            }

            yield return FadeOut();
            sequenceGroup.interactable = false;
            sequenceGroup.blocksRaycasts = false;
            sequenceRoutine = null;
            onComplete?.Invoke();
        }

        private IEnumerator FadeOut()
        {
            float duration = Mathf.Max(0f, fadeSeconds);
            if (duration <= 0f)
            {
                sequenceGroup.alpha = 0f;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                sequenceGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
                yield return null;
            }

            sequenceGroup.alpha = 0f;
        }
    }
}
