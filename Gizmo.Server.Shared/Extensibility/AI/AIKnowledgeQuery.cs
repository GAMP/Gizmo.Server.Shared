namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A query of an <see cref="IAIKnowledgeSource"/>: a search, or a list when there is no text.
    /// </summary>
    public sealed class AIKnowledgeQuery
    {
        /// <summary>
        /// Gets the kind of entries asked for.
        /// </summary>
        public required AIKnowledgeKind Kind { get; init; }

        /// <summary>
        /// Gets the search text; <c>null</c> asks for the entries of the kind without a text filter.
        /// </summary>
        public string? Text { get; init; }

        /// <summary>
        /// Gets the maximum number of hits to return.
        /// </summary>
        public int MaxResults { get; init; } = 10;

        /// <summary>
        /// Gets whether the hits should carry their bodies, saving a <see cref="IAIKnowledgeSource.GetAsync"/> per hit.
        /// </summary>
        /// <remarks>
        /// A request, not a promise: a source may leave <see cref="AIKnowledgeHit.Body"/> empty and the host fetches
        /// the body itself.
        /// </remarks>
        public bool IncludeBody { get; init; }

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
