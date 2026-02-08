
using Core;
using System.Text.Json;
using Transport.Mcp;

namespace Transport.Tests;

public class McpDispatcherTests
{
    [Fact]
    public async Task ToolsList_ReturnsRegisteredTools()
    {
        var registry = new ToolRegistry();
        registry.Register(new ToolDefinition { Name = "loan.search_offers", Description = "Search loan offers" }, new DummyHandler());

        var dispatcher = new McpDispatcher(registry);

        var req = new JsonRpcRequest
        {
            JsonRpc = "2.0",
            Method = "tools/list",
            Id = JsonDocument.Parse("1").RootElement
        };

        var resp = await dispatcher.DispatchAsync(req, CancellationToken.None);

        Assert.NotNull(resp);
        Assert.NotNull(resp!.Result);
        Assert.Null(resp.Error);
    }

    private sealed class DummyHandler : IToolHandler
    {
        public Task<object?> HandleAsync(object? arguments, CancellationToken cancellationToken)
            => Task.FromResult<object?>("ok");
    }
}