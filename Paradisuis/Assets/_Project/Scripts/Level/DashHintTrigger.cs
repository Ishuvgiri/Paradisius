using Paradisius.Player;
using Paradisius.UI;
using UnityEngine;

namespace Paradisius.Level
{
    /// <summary>
    /// Unlocks dash and shows its prompt while the player approaches p05.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class DashHintTrigger : MonoBehaviour
    {
        [SerializeField] private PlayerController25D player;
        [SerializeField] private DashPromptUI dashPrompt;

        private void Start()
        {
            if (!GetComponent<Collider>().isTrigger)
            {
                Debug.LogError("DashHintTrigger requires a trigger collider.", this);
            }

            if (player == null || dashPrompt == null)
            {
                Debug.LogError("DashHintTrigger has missing Inspector references.", this);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController25D enteringPlayer = other.GetComponentInParent<PlayerController25D>();
            if (enteringPlayer == null)
            {
                return;
            }

            enteringPlayer.SetDashUnlocked(true);
            dashPrompt.SetVisible(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerController25D>() != null)
            {
                dashPrompt.SetVisible(false);
            }
        }
    }
}
