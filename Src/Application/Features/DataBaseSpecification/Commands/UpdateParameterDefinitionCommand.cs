namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда для внесения изменений в существующее определение параметра.
/// </summary>
/// <param name="Id">Уникальный идентификатор изменяемого параметра.</param>
/// <param name="ParameterKey">Новый или существующий системный ключ.</param>
/// <param name="DisplayName">Обновленное отображаемое имя.</param>
/// <param name="InputType">Измененный тип ввода (если требуется сменить логику UI).</param>
/// <param name="DefaultValue">Новое значение по умолчанию.</param>
/// <param name="SortOrder">Новый порядок сортировки.</param>
/// <param name="SqlFragment">Обновленный фрагмент SQL-кода.</param>
/// <param name="IsRequired">Актуальный статус обязательности.</param>
/// <param name="ValuePrefix">Обновленный префикс значения.</param>
/// <param name="ValueSuffix">Обновленный суффикс значения.</param>
/// <param name="Separator">Обновленный разделитель.</param>
public sealed record UpdateParameterDefinitionCommand(
    string Id, string ParameterKey, string DisplayName, string InputType,
    string? DefaultValue, short SortOrder, string SqlFragment, bool IsRequired,
    string? ValuePrefix, string? ValueSuffix, string? Separator);
