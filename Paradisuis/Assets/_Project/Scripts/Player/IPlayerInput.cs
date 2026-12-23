namespace Paradisius.Player
{
    /// <summary>
    /// Provides player controls independently of the input device.
    /// </summary>
    public interface IPlayerInput
    {
        /// <summary>Gets horizontal movement in the range -1 to 1.</summary>
        float Horizontal { get; }

        /// <summary>Gets whether jump was pressed this frame.</summary>
        bool JumpPressed { get; }

        /// <summary>Gets whether jump is currently held.</summary>
        bool JumpHeld { get; }

        /// <summary>Gets whether dash was pressed this frame.</summary>
        bool DashPressed { get; }

        /// <summary>Gets whether retry was pressed this frame.</summary>
        bool RetryPressed { get; }
    }
}
