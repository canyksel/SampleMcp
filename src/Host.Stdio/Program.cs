using Core;
using System.Text.Json;
using Transport;
using Transport.Mcp;

var registry = new ToolRegistry();

registry.Register(
    new ToolDefinition { Name = "loan.search_offers", Description = "Search loan offers" },
    new DummyLoanHandler()
);

// 2) Dispatcher
var dispatcher = new McpDispatcher(registry);

// 3) Stdio loop
// Claude genelde satır satır JSON gönderir (newline-delimited). Biz de ReadLine ile alıyoruz.
while (true)
{
var line = Console.ReadLine();
if (line is null)
break;

if (string.IsNullOrWhiteSpace(line))
continue;

JsonRpcRequest? req;

try
{
req = JsonSerializer.Deserialize<JsonRpcRequest>(
    line,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
);
}
catch (JsonException)
{
// Parse error -> -32700
var parseErr = new JsonRpcResponse
{
Id = null,
Error = new JsonRpcError { Code = -32700, Message = "Parse error" }
};

// Notification gibi değil; parse error’da id yok -> yine de error yazıyoruz
Console.WriteLine(JsonSerializer.Serialize(parseErr));
continue;
}

if (req is null)
{
var invalid = new JsonRpcResponse
{
Id = null,
Error = new JsonRpcError { Code = -32600, Message = "Invalid Request" }
};
Console.WriteLine(JsonSerializer.Serialize(invalid));
continue;
}

var resp = await dispatcher.DispatchAsync(req, CancellationToken.None);

// notification ise resp null -> hiçbir şey yazma
if (resp is null)
continue;

Console.WriteLine(JsonSerializer.Serialize(resp));
}

sealed class DummyLoanHandler : IToolHandler
{
    public Task<object?> HandleAsync(object? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult<object?>(new
        {
            offers = new[]
            {
                new { bank = "BankA", rate = 3.19m, monthlyPayment = 2450 },
                new { bank = "BankB", rate = 3.45m, monthlyPayment = 2520 }
            }
        });
    }
}