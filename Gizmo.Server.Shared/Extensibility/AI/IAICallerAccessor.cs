using System.Security.Claims;

namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Gives tools and knowledge sources the caller of the current tool call or AI turn.
    /// </summary>
    /// <remarks>
    /// Implemented by the host over the current HttpContext, which the host supplies in every entry point
    /// (MCP requests, AI turns, support calls), so integrations need no ASP.NET Core reference.
    /// </remarks>
    public interface IAICallerAccessor
    {
        /// <summary>
        /// Gets the caller, or <c>null</c> outside a tool call or AI turn.
        /// </summary>
        ClaimsPrincipal? User { get; }
    }
}
