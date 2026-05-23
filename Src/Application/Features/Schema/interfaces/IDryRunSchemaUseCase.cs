using SqlTraining.Application.Features.Schema.Commands;

namespace SqlTraining.Application.Features.Schema.interfaces;

public interface IDryRunSchemaUseCase
{
    Task<string> ExecuteAsync(CreateSchemaCommand command, CancellationToken ct);
}
