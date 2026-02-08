using System.Text.Json;

namespace Core;

public class ToolDefinition
{
    public string Name { get; init; }
    public string Description { get; init; }

    public JsonElement? InputSchema { get; init; }
    public JsonElement? OutputSchema { get; init; }
}