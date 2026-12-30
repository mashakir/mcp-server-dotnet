using MCP.Server.Application.Enums;

namespace MCP.Server.Application.Services.Interfaces;

public interface IPromptRetrieverService
{
    string GetSystemPrompt(SystemPromptType promptType); 
}
