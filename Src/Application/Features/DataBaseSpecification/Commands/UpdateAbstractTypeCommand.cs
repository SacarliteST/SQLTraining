namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на обновление существующего абстрактного типа данных.
/// </summary>
/// <param name="Id">Идентификатор обновляемого типа.</param>
/// <param name="TypeName">Новое наименование типа.</param>
/// <param name="Description">Новое описание типа.</param>
public sealed record UpdateAbstractTypeCommand(
    string Id,
    string TypeName,
    string? Description);
