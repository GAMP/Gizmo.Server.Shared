namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Base type of a part of an <see cref="AIChatMessage"/>.
    /// </summary>
    /// <remarks>
    /// Mirrors the parts of a stored conversation message. New part types (e.g. attachments) may be added
    /// later; providers skip part types they do not know.
    /// </remarks>
    public abstract record AIChatPart;
}
