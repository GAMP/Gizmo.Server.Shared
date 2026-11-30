namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// What a knowledge entry is for.
    /// </summary>
    public enum AIKnowledgeKind
    {
        /// <summary>
        /// A standing rule the assistant gets in every turn: short, always present, ordered by weight.
        /// </summary>
        Instruction = 0,

        /// <summary>
        /// Reference material the assistant finds by searching and reads when relevant.
        /// </summary>
        Article = 1,
    }
}
