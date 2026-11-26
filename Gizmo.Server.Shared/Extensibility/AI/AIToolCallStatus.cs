namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Outcome of a tool call.
    /// </summary>
    public enum AIToolCallStatus
    {
        /// <summary>
        /// The tool ran and returned a result.
        /// </summary>
        Succeeded = 0,

        /// <summary>
        /// The call was not allowed (authorization, the call cap, or a declined call).
        /// </summary>
        Denied = 1,

        /// <summary>
        /// The tool failed.
        /// </summary>
        Failed = 2,
    }
}
