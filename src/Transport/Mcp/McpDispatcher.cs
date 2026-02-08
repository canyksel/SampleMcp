using Core;
using System.Text.Json;


namespace Transport.Mcp;

public sealed class McpDispatcher
{
    private readonly ToolRegistry _registry;

	public McpDispatcher(ToolRegistry registry)
	{
        _registry = registry;
	}

	public async Task<JsonRpcResponse> DispatchAsync(JsonRpcRequest req, CancellationToken cancellationToken)
	{
        // Validation: jsonrpc, method
        if (req.JsonRpc !="2.0" || string.IsNullOrWhiteSpace(req.Method))
        {
            return Error(req.Id, -32600, "Invalid Request");
        }

        // Notification: id yoksa response dönmeyiz
        var isNotification = req.Id is null || req.Id.Value.ValueKind == JsonValueKind.Undefined;
        if (isNotification)
        {
            // yine de çalıştırmak isteyebilirsin; şimdilik notification'ları da çalıştırıyoruz
            await DispatchInternalAsync(req, cancellationToken, returnResponse: false);
            return null;
        }

        return await DispatchInternalAsync(req, cancellationToken, returnResponse: true);
    }

    private async Task<JsonRpcResponse> DispatchInternalAsync(JsonRpcRequest req, CancellationToken cancellationToken, bool returnResponse)
    {
        try
        {
            return req.Method switch
            {
                "tools/list" => Ok(req.Id, new
                {
                    tools = _registry.GetTools().Select(t => new
                    {
                        name = t.Name,
                        description = t.Description,
                        inputSchema = t.InputSchema,
                        outputSchema = t.OutputSchema
                    })
                }),

                "tools/call" => await HandleTooCallAsync(req, cancellationToken),

                _ => Error(req.Id, -32601, "Method not found")
            };
        }
        catch (JsonException ex)
        {
            return Error(req.Id, -32602, "Invalid params", ex.Message);
        }
        catch (Exception ex)
        {
            return Error(req.Id, -32603, "Internal error", ex.Message);
        }
    }

    private async Task<JsonRpcResponse> HandleTooCallAsync(JsonRpcRequest req, CancellationToken cancellationToken)
    {
        if (req.Params is null || req.Params.Value.ValueKind != JsonValueKind.Object)
            return Error(req.Id, -32602, "Invalid params");

        var p = req.Params.Value;

        if (!p.TryGetProperty("name", out var nameEl) || nameEl.ValueKind != JsonValueKind.String)
            return Error(req.Id, -32602, "Invalid params");

        var toolName = nameEl.GetString()!;
        p.TryGetProperty("arguments", out var argsEl); // opsiyonel

        if (!_registry.TryGetHandler(toolName, out var handler) || handler is null)
            return Error(req.Id, -32601, "Method not found");

        object? argsObj = argsEl.ValueKind == JsonValueKind.Undefined ? null : argsEl;

        var result = await handler.HandleAsync(argsObj, cancellationToken);

        return Ok(req.Id, new { content = result });

    }


    private static JsonRpcResponse Ok(JsonElement? id, object? result) => new()
    {
        Id = id,
        Result = result
    };


    private static JsonRpcResponse Error(JsonElement? id, int code, string message, object? data = null) => new()
    {
        Id = id,
        Error = new JsonRpcError { Code = code, Message = message, Data = data }
    };
}