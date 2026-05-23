using SqlTraining.Application.Features.Schema.Commands;

namespace SqlTraining.Application.Features.Schema.interfaces;

public interface ICreateSchemaUseCase
{
    /// <summary>
    /// Выполняет процесс валидации и/или сохранения новой схемы БД.
    /// </summary>
    Task<string> ExecuteAsync(CreateSchemaCommand command, CancellationToken cancellationToken = default);
}
