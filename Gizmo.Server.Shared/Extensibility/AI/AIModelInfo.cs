namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Describes a model offered by an <see cref="IAIChatModelProvider"/> connection.
    /// </summary>
    /// <remarks>
    /// Created by providers, so it is a class with init members: members can be added later without
    /// breaking providers compiled against an earlier version.
    /// </remarks>
    public sealed class AIModelInfo
    {
        /// <summary>
        /// Gets the model id within the connection (e.g. <c>deepseek-chat</c>).
        /// </summary>
        public required string Id { get; init; }

        /// <summary>
        /// Gets the display name of the model.
        /// </summary>
        public required string DisplayName { get; init; }

        /// <summary>
        /// Gets whether the model can call tools.
        /// </summary>
        public required bool SupportsTools { get; init; }
    }
}
