using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Transport;
using Transport.Mcp;

namespace Host.Http.Controllers;

[ApiController]
[Route("api/[controller]")]
public class McpController(McpDispatcher dispatcher) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };



    [HttpPost]
    public async Task<IActionResult> Post(CancellationToken cancellationToken)
    {
        JsonRpcRequest? rpcRequest;

        try
        {
            rpcRequest = await JsonSerializer.DeserializeAsync<JsonRpcRequest>(Request.Body, JsonOptions, cancellationToken);
        }

        catch (JsonException)
        {
            var error = new JsonRpcResponse
            {
                Id = null,
                Error = new JsonRpcError
                {
                    Code = -32700,
                    Message = "Parse error"
                }
            };

            return new JsonResult(error);
        }

        if(rpcRequest is null)
        {
            var error = new JsonRpcResponse
            {
                Id = null,
                Error = new JsonRpcError
                {
                    Code = -32600,
                    Message = "Invalid Request"
                }
            };

            return new JsonResult(error);
        }

        var rpcResponse = await dispatcher.DispatchAsync(rpcRequest, cancellationToken);

        if (rpcResponse is null)  return NoContent();

        return new JsonResult(rpcResponse);
    }
}