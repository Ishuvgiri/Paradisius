using System.Collections;
using TMPro;
using UnityEngine;

namespace Paradisius.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class TitleCardMusic : MonoBehaviour
    {
        [SerializeField] private AudioClip musicClip;
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField, Min(0f)] private float fadeInSeconds = 1f;
        [SerializeField, Min(0f)] private float displaySeconds = 4f;
        [SerializeField, Min(0f)] private float fadeOutSeconds = 1.25f;

        private static TitleCardMusic instance;
        private AudioSource musicSource;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                enabled = false;
                Destroy(gameObject);
                return;
            }

            if (musicClip == null || titleGroup == null || titleText == null)
            {
                Debug.LogError("TitleCardMusic requires a music clip, CanvasGroup, and title text.", this);
                enabled = false;
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = GetComponent<AudioSource>();
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;
            musicSource.Play();

            titleGroup.alpha = 0f;
            titleGroup.interactable = false;
            titleGroup.blocksRaycasts = false;
        }

        private void Start()
        {
            StartCoroutine(ShowTitleCard());
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private IEnumerator ShowTitleCard()
        {
            yield return FadeTo(1f, fadeInSeconds);
            yield return new WaitForSecondsRealtime(displaySeconds);
            yield return FadeTo(0f, fadeOutSeconds);
        }

        private IEnumerator FadeTo(float targetAlpha, float duration)
        {
            float startAlpha = titleGroup.alpha;
            float elapsed = 0f;
            float fadeDuration = Mathf.Max(0f, duration);

            if (fadeDuration <= 0f)
            {
                titleGroup.alpha = targetAlpha;
                yield break;
            }

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                titleGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
                yield return null;
            }

            titleGroup.alpha = targetAlpha;
        }
    }
}
