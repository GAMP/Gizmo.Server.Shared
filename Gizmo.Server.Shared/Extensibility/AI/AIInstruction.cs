namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// An instruction given to the model for a turn.
    /// </summary>
    /// <remarks>
    /// Created by the host: Gizmo's own instruction first, then the venue's instructions that apply to the
    /// conversation's branch and the caller's role. Kept separate so a provider can place them as its model expects.
    /// </remarks>
    /// <param name="Source">Where the instruction comes from.</param>
    /// <param name="Text">The instruction text.</param>
    public sealed record AIInstruction(AIInstructionSource Source, string Text);
}
