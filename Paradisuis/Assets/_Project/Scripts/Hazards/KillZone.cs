using Paradisius.Player;
using UnityEngine;

namespace Paradisius.Hazards
{
    /// <summary>
    /// Kills a player that enters this trigger.
    /// </summary>
    public class KillZone : MonoBehaviour
    {
        protected virtual void OnTriggerEnter(Collider other)
        {
            PlayerController25D player = other.GetComponentInParent<PlayerController25D>();
            if (player != null)
            {
                player.Die();
            }
        }
    }
}
