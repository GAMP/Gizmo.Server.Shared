using System.Text.Json;

namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// The result of one of this AI's tool calls, in an <see cref="AIChatRole.Tool"/> message.
    /// </summary>
    /// <param name="CallId">The <see cref="AIToolCallPart.CallId"/> of the call it answers.</param>
    /// <param name="Result">
    /// The result as the model received it: the tool's JSON result, or the host's error object for a call
    /// that was denied or failed.
    /// </param>
    public sealed record AIToolResultPart(string CallId, JsonElement Result) : AIChatPart;
}
