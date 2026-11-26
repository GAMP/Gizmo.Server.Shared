namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A message in an AI turn's history.
    /// </summary>
    /// <remarks>
    /// Created by the host. Providers skip part types they do not know.
    /// </remarks>
    /// <param name="Role">The role of the message from this AI's point of view.</param>
    /// <param name="Parts">The content of the message.</param>
    /// <param name="AuthorLabel">
    /// A label for the author made by the host from the live role and an alias (e.g. "operator 1", "player"),
    /// so no personal data reaches the model by default; <c>null</c> for this AI's own messages.
    /// </param>
    public sealed record AIChatMessage(AIChatRole Role, IReadOnlyList<AIChatPart> Parts, string? AuthorLabel = null);
}
