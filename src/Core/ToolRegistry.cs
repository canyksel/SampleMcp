using System.Collections.Concurrent;

namespace Core;

public class ToolRegistry
{
    private readonly ConcurrentDictionary<string, (ToolDefinition def, IToolHandler handler)> _tools = new();

    public void Register(ToolDefinition toolDefinition, IToolHandler handler)
    {
        ArgumentNullException.ThrowIfNull(toolDefinition);
        ArgumentNullException.ThrowIfNull(handler);

        if (string.IsNullOrWhiteSpace(toolDefinition.Name)) 
            throw new ArgumentException("Tool name cannot be null or whitespace.", nameof(toolDefinition));

        if(!_tools.TryAdd(toolDefinition.Name, (toolDefinition, handler)))
            throw new InvalidOperationException($"A tool with the name '{toolDefinition.Name}' is already registered.");

    }

    // Returns a list of all registered tool definitions.
    public IReadOnlyCollection<ToolDefinition> GetTools() => _tools.Values.Select(t => t.def).ToList();

    public bool TryGetHandler(string toolName, out IToolHandler? handler)
    {
        if(_tools.TryGetValue(toolName, out var entry))
        {
            handler = entry.handler;
            return true;
        }

        handler = null;
        return false;
    }
}