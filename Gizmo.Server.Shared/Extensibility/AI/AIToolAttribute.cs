namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Marks a method of an <see cref="IAIToolProvider"/> as a tool.
    /// </summary>
    /// <remarks>
    /// A tool is a <c>public</c>, non-generic instance method without <c>ref</c>, <c>out</c>, <c>in</c> or <c>params</c>
    /// parameters. It returns <c>void</c>, <see cref="Task"/>, <see cref="ValueTask"/> or a value
    /// (directly or through <see cref="Task{TResult}"/> / <see cref="ValueTask{TResult}"/>) that System.Text.Json can
    /// serialize. Parameters form the JSON argument schema (describe them with <c>[Description]</c>; a default value
    /// makes a parameter optional); a <see cref="CancellationToken"/> parameter is supplied by the host. Services come
    /// through the constructor. Arguments and results use camelCase and enums as strings. An exception becomes
    /// "tool failed" with no detail.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class AIToolAttribute : Attribute
    {
        /// <summary>
        /// Creates new instance.
        /// </summary>
        /// <param name="name">The tool name.</param>
        /// <param name="description">The description read by the model.</param>
        public AIToolAttribute(string name, string description)
        {
            Name = name;
            Description = description;
        }

        /// <summary>
        /// Gets the tool name: letters, digits, '_' and '-', at most 64 characters including an integration suffix.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the description read by the model, in English.
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Gets whether the tool never changes data; <c>false</c> by default. MCP clients receive it as the read-only hint.
        /// </summary>
        public bool ReadOnly { get; init; }
    }
}
