using UnityEngine;

namespace Paradisius.Level
{
    public sealed class TorchFlicker : MonoBehaviour
    {
        public Light targetLight;
        public Transform flame;
        public float baseIntensity = 2.6f;
        [Range(0f, 0.5f)] public float flickerStrength = 0.16f;
        [Min(0.1f)] public float flickerSpeed = 7f;

        private float noiseOffset;
        private Vector3 flameScale;

        private void Awake()
        {
            if (targetLight == null)
            {
                targetLight = GetComponentInChildren<Light>();
            }

            if (flame != null)
            {
                flameScale = flame.localScale;
            }

            noiseOffset = Random.Range(0f, 100f);
        }

        private void Update()
        {
            float flicker = Mathf.PerlinNoise(noiseOffset, Time.time * flickerSpeed);
            if (targetLight != null)
            {
                targetLight.intensity = baseIntensity *
                    (1f - flickerStrength + flicker * flickerStrength * 2f);
            }

            if (flame != null)
            {
                float width = 0.94f + flicker * 0.12f;
                float height = 0.9f + flicker * 0.2f;
                flame.localScale = new Vector3(
                    flameScale.x * width,
                    flameScale.y * height,
                    flameScale.z);
            }
        }
    }
}
