namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Provides the context of one AI turn in a conversation.
    /// </summary>
    /// <remarks>
    /// Created by the host. <see cref="History"/> holds the messages the caller can see, cut at the trigger
    /// message (the last entry) and bounded by the host. A provider may drop more entries from the oldest end
    /// to fit its model, always keeping the last entry and never leaving a tool result without its call.
    /// </remarks>
    public sealed class AIChatContext
    {
        /// <summary>
        /// Gets the model id within the connection.
        /// </summary>
        public required string ModelId { get; init; }

        /// <summary>
        /// Gets the conversation history, oldest first, with the trigger message last.
        /// </summary>
        /// <remarks>
        /// This AI's own messages are <see cref="AIChatRole.Assistant"/>; messages of people, other AIs and
        /// the support side are <see cref="AIChatRole.User"/> with an <see cref="AIChatMessage.AuthorLabel"/>.
        /// </remarks>
        public required IReadOnlyList<AIChatMessage> History { get; init; }

        /// <summary>
        /// Gets the instructions for this turn, Gizmo's own first.
        /// </summary>
        public required IReadOnlyList<AIInstruction> Instructions { get; init; }

        /// <summary>
        /// Gets the tools the caller may use; the only way to call a tool.
        /// </summary>
        public required IAIToolInvoker Tools { get; init; }
    }
}
