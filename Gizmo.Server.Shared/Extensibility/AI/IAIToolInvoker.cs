namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Gives an AI turn access to the tools its caller may use.
    /// </summary>
    /// <remarks>
    /// Implemented by the host and bound to the current caller and AI turn; the only way a model reaches a tool.
    /// </remarks>
    public interface IAIToolInvoker
    {
        /// <summary>
        /// Gets the tools the caller may use.
        /// </summary>
        IReadOnlyList<AIToolDefinition> Tools { get; }

        /// <summary>
        /// Calls a tool.
        /// </summary>
        /// <param name="call">The call requested by the model.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The result of the call.</returns>
        /// <remarks>
        /// The host re-checks authorization, enforces the cap on tool calls per turn, and records the call
        /// before running it and its result after it.
        /// </remarks>
        Task<AIToolCallResult> InvokeAsync(AIToolCallRequest call, CancellationToken cancellationToken = default);
    }
}
