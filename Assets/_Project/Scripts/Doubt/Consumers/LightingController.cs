using UnityEngine;

namespace Paradisius.Doubt
{
    /// <summary>
    /// Applies floor darkness to a light whenever a Doubt state is published.
    /// </summary>
    public class LightingController : MonoBehaviour
    {
        [SerializeField] private Light targetLight;
        [SerializeField, Range(0f, 1f)] private float floorDarkness;
        [SerializeField, Min(0f)] private float maximumIntensity = 1f;

        private void Awake()
        {
            if (targetLight == null)
            {
                targetLight = GetComponent<Light>();
            }

            ApplyIntensity();
        }

        private void OnEnable()
        {
            DoubtEngine.OnDoubtStateChanged += HandleDoubtStateChanged;
        }

        private void OnDisable()
        {
            DoubtEngine.OnDoubtStateChanged -= HandleDoubtStateChanged;
        }

        /// <summary>
        /// Sets the current floor darkness from 0 to 1.
        /// </summary>
        public void SetFloorDarkness(float darkness)
        {
            floorDarkness = Mathf.Clamp01(darkness);
            ApplyIntensity();
        }

        private void HandleDoubtStateChanged(DoubtState state)
        {
            ApplyIntensity();
        }

        private void ApplyIntensity()
        {
            if (targetLight != null)
            {
                targetLight.intensity = maximumIntensity * (1f - floorDarkness);
            }
        }
    }
}
