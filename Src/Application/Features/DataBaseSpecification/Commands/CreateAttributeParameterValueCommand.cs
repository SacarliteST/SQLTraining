namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на создание нового значения параметра для атрибута.
/// </summary>
/// <param name="MetaAttributeId">Идентификатор мета-атрибута.</param>
/// <param name="ParameterDefinitionId">Идентификатор определения параметра.</param>
/// <param name="ParameterValue">Устанавливаемое значение.</param>
public sealed record CreateAttributeParameterValueCommand(
    string MetaAttributeId,
    string ParameterDefinitionId,
    string ParameterValue);
