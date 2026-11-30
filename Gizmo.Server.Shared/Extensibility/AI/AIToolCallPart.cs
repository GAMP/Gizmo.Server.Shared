using System.Text.Json;

namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A tool call this AI made, in an <see cref="AIChatRole.Assistant"/> message.
    /// </summary>
    /// <param name="CallId">The id of the call, which its <see cref="AIToolResultPart"/> repeats.</param>
    /// <param name="Name">The name of the tool as the model called it.</param>
    /// <param name="Arguments">The arguments as the model passed them, a JSON object.</param>
    public sealed record AIToolCallPart(string CallId, string Name, JsonElement Arguments) : AIChatPart;
}
