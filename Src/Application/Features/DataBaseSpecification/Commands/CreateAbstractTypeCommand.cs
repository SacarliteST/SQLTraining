namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на создание нового абстрактного типа данных.
/// </summary>
/// <param name="TypeName">Наименование абстрактного типа.</param>
/// <param name="Description">Описание назначения типа.</param>
public sealed record CreateAbstractTypeCommand(
    string TypeName,
    string? Description);
