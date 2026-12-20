using Paradisius.Player;
using UnityEngine;

namespace Paradisius.Level
{
    /// <summary>
    /// Forwards an entry or exit trigger event to its obstacle section.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class ObstacleSectionTrigger : MonoBehaviour
    {
        [SerializeField] private ObstacleSection section;
        [SerializeField] private bool isExit;

        private void Start()
        {
            if (!GetComponent<Collider>().isTrigger)
            {
                Debug.LogError("ObstacleSectionTrigger requires a trigger collider.", this);
            }

            if (section == null)
            {
                Debug.LogError("ObstacleSectionTrigger requires an ObstacleSection reference.", this);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController25D player = other.GetComponentInParent<PlayerController25D>();
            if (player == null || section == null)
            {
                return;
            }

            if (isExit)
            {
                section.Clear(player);
            }
            else
            {
                section.Enter(player);
            }
        }
    }
}
