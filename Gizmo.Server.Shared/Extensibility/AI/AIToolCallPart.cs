namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A tool call this AI made, in an <see cref="AIChatRole.Assistant"/> message.
    /// </summary>
    /// <param name="Call">The call as it was requested.</param>
    public sealed record AIToolCallPart(AIToolCallRequest Call) : AIChatPart;
}
