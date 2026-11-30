namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// One entry returned by an <see cref="IAIKnowledgeSource"/> query.
    /// </summary>
    /// <remarks>
    /// Created by sources, so it is a class with init members. There is no relevance score: the host orders entries
    /// of all sources by <see cref="Weight"/>, and among equals keeps each source's own order.
    /// </remarks>
    public sealed class AIKnowledgeHit
    {
        /// <summary>
        /// Gets the source's own entry id.
        /// </summary>
        public required string ArticleId { get; init; }

        /// <summary>
        /// Gets the title.
        /// </summary>
        public required string Title { get; init; }

        /// <summary>
        /// Gets what the entry is for.
        /// </summary>
        public required AIKnowledgeKind Kind { get; init; }

        /// <summary>
        /// Gets the weight: higher comes first when the host merges entries of several sources. 0 when the source
        /// does not care; a source may let its own settings decide.
        /// </summary>
        public int Weight { get; init; }

        /// <summary>
        /// Gets a short excerpt matching the search, when there is one.
        /// </summary>
        public string? Snippet { get; init; }

        /// <summary>
        /// Gets the body, when the query asked for bodies and the source supplied it.
        /// </summary>
        public string? Body { get; init; }
    }
}
