using UnityEngine;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Smoothly scales the Doubt dialogue box as floor progress changes.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class DoubtUIScaler : MonoBehaviour
    {
        [SerializeField] private RectTransform dialogueBox;
        [SerializeField] private AnimationCurve floorProgressCurve =
            AnimationCurve.EaseInOut(0f, 0.9f, 1f, 1.25f);
        [SerializeField, Range(0f, 1f)] private float floorProgress;
        [SerializeField, Min(0f)] private float smoothing = 8f;

        private Vector3 baseScale = Vector3.one;
        private Vector3 targetScale = Vector3.one;

        private void Awake()
        {
            if (dialogueBox == null)
            {
                dialogueBox = GetComponent<RectTransform>();
            }

            baseScale = dialogueBox.localScale;
            SetFloorProgress(floorProgress);
        }

        private void Update()
        {
            if (dialogueBox != null)
            {
                if (smoothing <= 0f)
                {
                    dialogueBox.localScale = targetScale;
                    return;
                }

                float blend = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
                dialogueBox.localScale = Vector3.Lerp(
                    dialogueBox.localScale,
                    targetScale,
                    blend);
            }
        }

        /// <summary>
        /// Sets the current floor progress from 0 to 1.
        /// </summary>
        public void SetFloorProgress(float progress)
        {
            floorProgress = Mathf.Clamp01(progress);
            float scaleMultiplier = Mathf.Max(0f, floorProgressCurve.Evaluate(floorProgress));
            targetScale = baseScale * scaleMultiplier;
        }

        /// <summary>
        /// Sets a scale multiplier from the active floor settings.
        /// </summary>
        public void SetFloorScale(float scale)
        {
            targetScale = baseScale * Mathf.Max(0f, scale);
        }
    }
}
