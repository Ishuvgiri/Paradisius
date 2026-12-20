namespace Paradisius.Doubt
{
    /// <summary>
    /// Identifies the source of a dialogue line published by the Doubt engine.
    /// </summary>
    public enum LineKind
    {
        /// <summary>A line selected from the current tier pool.</summary>
        Tier,
        /// <summary>A line selected from the extreme-mashing pool.</summary>
        ExtremeMashing,
        /// <summary>A line selected from the standard Success pool.</summary>
        Success,
        /// <summary>A line selected from a level-specific Praise pool.</summary>
        Praise,
        /// <summary>A line selected from the kind DeathScreen pool.</summary>
        DeathScreen
    }
}
