namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Source of an <see cref="AIInstruction"/>.
    /// </summary>
    public enum AIInstructionSource
    {
        /// <summary>
        /// Gizmo's own instruction.
        /// </summary>
        Gizmo = 0,

        /// <summary>
        /// An instruction written by the venue.
        /// </summary>
        Venue = 1,

        /// <summary>
        /// An instruction contributed by an integration's knowledge source.
        /// </summary>
        Integration = 2,
    }
}
