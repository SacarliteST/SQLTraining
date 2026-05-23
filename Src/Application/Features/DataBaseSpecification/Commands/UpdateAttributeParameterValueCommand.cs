namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на обновление значения параметра атрибута.
/// </summary>
/// <param name="Id">Идентификатор обновляемой записи.</param>
/// <param name="ParameterValue">Новое значение параметра.</param>
public sealed record UpdateAttributeParameterValueCommand(
    string Id,
    string ParameterValue);
