namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A request for one article of an <see cref="IAIKnowledgeSource"/>.
    /// </summary>
    public sealed class AIKnowledgeGetRequest
    {
        /// <summary>
        /// Gets the source's own article id; the host removes the source qualifier before calling the source.
        /// </summary>
        public required string ArticleId { get; init; }

        /// <summary>
        /// Gets the branch the caller works in; <c>null</c> means only records without a branch scope.
        /// </summary>
        public int? BranchId { get; init; }
    }
}
