namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Role of a history message from the point of view of the AI taking the turn.
    /// </summary>
    public enum AIChatRole
    {
        /// <summary>
        /// A message of anyone else: people, other AIs, the support side.
        /// </summary>
        User = 0,

        /// <summary>
        /// A message of this AI, including its tool calls.
        /// </summary>
        Assistant = 1,

        /// <summary>
        /// A tool result answering one of this AI's tool calls.
        /// </summary>
        Tool = 2,
    }
}
