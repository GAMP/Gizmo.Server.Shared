namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A text part of a message.
    /// </summary>
    /// <param name="Markdown">The text as markdown.</param>
    public sealed record AITextPart(string Markdown) : AIChatPart;
}
