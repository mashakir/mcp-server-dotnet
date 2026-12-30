using MCP.Server.Application.Configurations;
using MCP.Server.Application.Primitives.Prompts;
using MCP.Server.Application.Primitives.Tools;

namespace MCP.Server.Web.Extensions;

public static class McpServerExtensions
{
    /// <summary>
    /// Add MCP server configurations
    /// </summary>
    /// <param name="services"></param>
    /// <returns>An instance of <see cref="IServiceCollection"/></returns>
    public static IServiceCollection AddMcpServerConfigured(this IServiceCollection services)
    {
        var provider = services.BuildServiceProvider();

        var mcpServerOptions = provider.GetRequiredService<McpServerConfiguration>();

        // AzureAISearchElicitationTools takes AzureAISearchTools as a constructor dependency,
        // so the tool type must be resolvable from the request scope.
        services.AddScoped<AzureAISearchTools>();

        services
            .AddMcpServer(options =>
            {
                options.ServerInfo = new()
                {
                    Name = mcpServerOptions.Name,
                    Version = mcpServerOptions.Version,
                    Description = mcpServerOptions.Description,
                    Title = mcpServerOptions.Title
                };
            })
            .WithHttpTransport(options =>
            {
                options.Stateless = mcpServerOptions.IsStateless;
            })
            .WithToolsFromAssembly(typeof(AzureAISearchTools).Assembly)
            .WithPromptsFromAssembly(typeof(Prompts).Assembly) 
            .AddAuthorizationFilters();

        return services;
    }
}
