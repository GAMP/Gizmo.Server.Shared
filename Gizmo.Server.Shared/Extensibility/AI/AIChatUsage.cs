namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Token usage of an AI turn, as reported by the provider.
    /// </summary>
    /// <remarks>
    /// Created by providers, so it is a class with init members. Used for the per-role limits.
    /// </remarks>
    public sealed class AIChatUsage
    {
        /// <summary>
        /// Gets the number of input tokens, when reported.
        /// </summary>
        public int? InputTokens { get; init; }

        /// <summary>
        /// Gets the number of output tokens, when reported.
        /// </summary>
        public int? OutputTokens { get; init; }
    }
}
