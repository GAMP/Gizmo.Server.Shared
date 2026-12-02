namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Represents the result of an AI turn.
    /// </summary>
    /// <remarks>
    /// Created by providers, so it is a class with init members. Tool calls are not returned here:
    /// the host's tool functions (<see cref="AIChatContext.Tools"/>) record them as they happen.
    /// </remarks>
    public sealed class AIChatResult
    {
        /// <summary>
        /// Gets the outcome of the turn.
        /// </summary>
        public required AIChatStatus Status { get; init; }

        /// <summary>
        /// Gets the AI's final reply as markdown; empty when the turn failed.
        /// </summary>
        public string Reply { get; init; } = string.Empty;

        /// <summary>
        /// Gets an optional error description for logs and staff; never shown to players.
        /// </summary>
        public string? ErrorMessage { get; init; }

        /// <summary>
        /// Gets the token usage when the provider reports it, also when the turn failed.
        /// </summary>
        public AIChatUsage? Usage { get; init; }
    }
}
