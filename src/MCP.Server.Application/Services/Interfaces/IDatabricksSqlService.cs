using MCP.Server.Domain;

namespace MCP.Server.Application.Services.Interfaces;

public interface IDatabricksSqlService
{
    Task<ResponseModel> RunEstablishmentQueryAsync(EstablishmentDatabricksQueryModel model, CancellationToken ct = default);
}
