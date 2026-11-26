using System.Text.Json;

namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A tool call requested by the model.
    /// </summary>
    /// <remarks>
    /// Created by providers when they call a tool, so it is a class with init members.
    /// </remarks>
    public sealed class AIToolCallRequest
    {
        /// <summary>
        /// Gets the call id assigned by the model.
        /// </summary>
        public required string CallId { get; init; }

        /// <summary>
        /// Gets the wire name of the tool (<see cref="AIToolDefinition.Name"/>).
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        /// Gets the arguments as JSON.
        /// </summary>
        /// <remarks>
        /// Must not depend on a disposed <see cref="JsonDocument"/>: create it with
        /// <c>JsonSerializer.SerializeToElement</c> or <see cref="JsonElement.Clone"/>.
        /// </remarks>
        public required JsonElement Arguments { get; init; }
    }
}
