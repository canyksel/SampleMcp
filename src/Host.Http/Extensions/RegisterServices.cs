using Core;
using Transport.Mcp;

namespace Host.Http.Extensions;

public static class RegisterServices
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services)
    {
        services.AddSingleton<ToolRegistry>();
        services.AddSingleton<McpDispatcher>();

        return services;
    }
}