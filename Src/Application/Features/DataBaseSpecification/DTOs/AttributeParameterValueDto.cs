namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для значения параметра мета-атрибута.
/// </summary>
/// <param name="Id">Уникальный идентификатор значения параметра.</param>
/// <param name="MetaAttributeId">Идентификатор целевого мета-атрибута (колонки).</param>
/// <param name="ParameterDefinitionId">Идентификатор определения параметра.</param>
/// <param name="ParameterValue">Установленное значение параметра.</param>
public sealed record AttributeParameterValueDto(
    string Id,
    string MetaAttributeId,
    string ParameterDefinitionId,
    string ParameterValue);
