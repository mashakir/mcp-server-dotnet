using MCP.Server.Application.Enums;

namespace MCP.Server.Application.Configurations;

public class PromptConfiguration
{
    public Dictionary<SystemPromptType, string> SystemPrompts { get; set; } = []; 
}
