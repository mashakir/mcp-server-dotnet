using MCP.Server.Domain;

namespace MCP.Server.Application.Services.Interfaces;

public interface IAcademiesQueryService
{
    Task<ResponseModel> RunQueryAsync(EstablishmentQueryModel parameters);
}
