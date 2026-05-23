using SqlTraining.Application.Features.Schema.Commands;

namespace SqlTraining.Application.Features.Schema.interfaces;

public interface ISchemaService
{
    Task<Guid> CreateSchemaAsync(CreateSchemaCommand command, CancellationToken ct);
}
