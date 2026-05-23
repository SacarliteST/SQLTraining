using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Schema.interfaces;

public interface IDdlGeneratorFactory
{
    IDdlGenerator CreateGenerator(string dbmsId, CancellationToken ct);
}
