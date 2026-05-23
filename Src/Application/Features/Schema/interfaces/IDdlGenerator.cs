using SqlTraining.Application.Features.Schema.Commands;

namespace SqlTraining.Application.Features.Schema.interfaces;

public interface IDdlGenerator
{
    string GenerateSchemaScript(CreateSchemaCommand command, CancellationToken ct);
}
