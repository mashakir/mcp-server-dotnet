namespace MCP.Server.Application.FileRetrievers.Interfaces;

public interface IPromptFileReader
{
    string Read(string path);
}
