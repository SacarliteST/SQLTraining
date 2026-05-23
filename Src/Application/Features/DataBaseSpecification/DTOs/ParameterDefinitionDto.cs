namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для определения параметра физического типа.
/// </summary>
/// <param name="Id">Уникальный идентификатор определения параметра.</param>
/// <param name="PhysicalTypeId">Идентификатор физического типа, к которому относится параметр.</param>
/// <param name="ParameterKey">Системный ключ параметра.</param>
/// <param name="DisplayName">Отображаемое имя параметра.</param>
/// <param name="InputType">Тип элемента управления для ввода значения.</param>
/// <param name="DefaultValue">Значение параметра по умолчанию.</param>
/// <param name="SortOrder">Порядок сортировки параметра.</param>
/// <param name="IsRequired">Флаг обязательности заполнения параметра.</param>
/// <param name="SqlFragment">SQL-фрагмент, который будет сгенерирован для этого параметра.</param>
/// <param name="ValuePrefix">Префикс, добавляемый к значению при генерации SQL.</param>
/// <param name="ValueSuffix">Суффикс, добавляемый к значению при генерации SQL.</param>
/// <param name="Separator">Разделитель, если параметр поддерживает множественные значения.</param>
public sealed record ParameterDefinitionDto(
    string Id,
    string PhysicalTypeId,
    string ParameterKey,
    string DisplayName,
    string InputType,
    string? DefaultValue,
    short SortOrder,
    bool IsRequired,
    string SqlFragment,
    string? ValuePrefix,
    string? ValueSuffix,
    string? Separator);
