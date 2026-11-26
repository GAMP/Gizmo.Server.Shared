namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A search in an <see cref="IAIKnowledgeSource"/>.
    /// </summary>
    public sealed class AIKnowledgeQuery
    {
        /// <summary>
        /// Gets the search text.
        /// </summary>
        public required string Text { get; init; }

        /// <summary>
        /// Gets the maximum number of hits to return.
        /// </summary>
        public required int MaxResults { get; init; }

        /// <summary>
        /// Gets the branch to search in; <c>null</c> means only records without a branch scope.
        /// </summary>
        /// <remarks>
        /// Passed explicitly because players have no branch claim: it comes from the conversation, or for MCP
        /// from the operator's branch claim.
        /// </remarks>
        public int? BranchId { get; init; }
    }
}
