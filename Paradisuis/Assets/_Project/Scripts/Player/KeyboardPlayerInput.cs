using UnityEngine;

namespace Paradisius.Player
{
    /// <summary>
    /// Reads player controls from the legacy Unity Input Manager.
    /// </summary>
    public sealed class KeyboardPlayerInput : MonoBehaviour, IPlayerInput
    {
        /// <inheritdoc />
        public float Horizontal
        {
            get { return Input.GetAxisRaw("Horizontal"); }
        }

        /// <inheritdoc />
        public bool JumpPressed
        {
            get { return Input.GetKeyDown(KeyCode.Space); }
        }

        /// <inheritdoc />
        public bool JumpHeld
        {
            get { return Input.GetKey(KeyCode.Space); }
        }

        /// <inheritdoc />
        public bool DashPressed
        {
            get { return Input.GetKeyDown(KeyCode.LeftShift); }
        }

        /// <inheritdoc />
        public bool RetryPressed
        {
            get { return Input.GetKeyDown(KeyCode.R); }
        }
    }
}
