using System.Text.Json;

namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Describes a tool the caller may use.
    /// </summary>
    /// <remarks>
    /// Created by the host's tool catalog.
    /// </remarks>
    /// <param name="Name">The wire name, unique in the catalog (e.g. <c>send_message_i12</c> for an integration tool).</param>
    /// <param name="Title">The display name (e.g. <c>send_message</c>).</param>
    /// <param name="Description">The description read by the model.</param>
    /// <param name="ArgumentsSchema">The JSON schema of the arguments; never depends on a disposed <see cref="JsonDocument"/>.</param>
    /// <param name="ReadOnly">Whether the tool never changes data.</param>
    public sealed record AIToolDefinition(string Name, string Title, string Description, JsonElement ArgumentsSchema, bool ReadOnly);
}
