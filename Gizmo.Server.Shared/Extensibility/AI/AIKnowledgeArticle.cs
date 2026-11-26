namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// An article of an <see cref="IAIKnowledgeSource"/>.
    /// </summary>
    /// <remarks>
    /// Created by sources, so it is a class with init members.
    /// </remarks>
    public sealed class AIKnowledgeArticle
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
        /// Gets the article body as markdown.
        /// </summary>
        public required string BodyMarkdown { get; init; }
    }
}
