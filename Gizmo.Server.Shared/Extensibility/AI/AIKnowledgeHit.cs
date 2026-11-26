namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// A search hit of an <see cref="IAIKnowledgeSource"/>.
    /// </summary>
    /// <remarks>
    /// Created by sources, so it is a class with init members. There is no score: the host interleaves the hits of
    /// several sources round-robin, keeping each source's own order.
    /// </remarks>
    public sealed class AIKnowledgeHit
    {
        /// <summary>
        /// Gets the source's own article id.
        /// </summary>
        public required string ArticleId { get; init; }

        /// <summary>
        /// Gets the article title.
        /// </summary>
        public required string Title { get; init; }

        /// <summary>
        /// Gets a short excerpt matching the search.
        /// </summary>
        public required string Snippet { get; init; }
    }
}
