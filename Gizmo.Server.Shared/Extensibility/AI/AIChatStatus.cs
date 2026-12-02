namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Outcome of an AI turn.
    /// </summary>
    public enum AIChatStatus
    {
        /// <summary>
        /// The turn produced a reply.
        /// </summary>
        Succeeded = 0,

        /// <summary>
        /// The turn failed for a reason not covered by the other values.
        /// </summary>
        Failed = 1,

        /// <summary>
        /// The connection's credentials were rejected (e.g. an invalid or expired key).
        /// </summary>
        Unauthorized = 2,

        /// <summary>
        /// The model API refused the request because of a rate limit or quota.
        /// </summary>
        RateLimited = 3,

        /// <summary>
        /// The requested model is not available on the connection.
        /// </summary>
        ModelNotFound = 4,

        /// <summary>
        /// The history, instructions and tools did not fit the model's context.
        /// </summary>
        ContextTooLong = 5,

        /// <summary>
        /// The model or its provider refused or filtered the content.
        /// </summary>
        Refused = 6,

        /// <summary>
        /// The model API could not be reached or did not answer in time.
        /// </summary>
        Unavailable = 7,
    }
}
