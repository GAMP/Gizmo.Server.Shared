using System.Text.Json;

namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// The result of a tool call.
    /// </summary>
    /// <remarks>
    /// Created by the host's tool invoker.
    /// </remarks>
    /// <param name="Status">The outcome of the call.</param>
    /// <param name="Result">The value returned by the tool as JSON, when it succeeded.</param>
    /// <param name="ErrorCode">An error code when the call was denied or failed; no details of the failure.</param>
    public sealed record AIToolCallResult(AIToolCallStatus Status, JsonElement? Result = null, string? ErrorCode = null);
}
