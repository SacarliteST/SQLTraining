using SqlTraining.Application.Features.Schema.Commands;

namespace SqlTraining.Application.Features.Schema.interfaces;

public interface ISchemaDomainValidator
{
    Task ValidateAsync(CreateSchemaCommand command, CancellationToken ct);
}
