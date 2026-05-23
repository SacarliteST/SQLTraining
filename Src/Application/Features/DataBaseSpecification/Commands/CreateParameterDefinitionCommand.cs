namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда для создания метаданных параметра, который может быть применен к физическому типу данных.
/// </summary>
/// <param name="PhysicalTypeId">ID физического типа, к которому привязывается данный параметр (например, для VARCHAR параметром будет 'Length').</param>
/// <param name="ParameterKey">Системный ключ параметра для использования в коде генерации SQL.</param>
/// <param name="DisplayName">Понятное пользователю название параметра для отображения в UI (например, 'Максимальная длина').</param>
/// <param name="InputType">Тип элемента управления в интерфейсе (например, 'number', 'text', 'checkbox').</param>
/// <param name="DefaultValue">Значение, которое будет предложено пользователю по умолчанию, если он не укажет иное.</param>
/// <param name="SortOrder">Позиция параметра в списке отображения (от меньшего к большему).</param>
/// <param name="SqlFragment">Шаблон SQL-кода, который вставляется при наличии значения (например, '({value})').</param>
/// <param name="IsRequired">Если true, пользователь не сможет сохранить атрибут, не указав значение данного параметра.</param>
/// <param name="ValuePrefix">Символ или строка, добавляемая перед значением при генерации (например, одинарная кавычка).</param>
/// <param name="ValueSuffix">Символ или строка, добавляемая после значения при генерации.</param>
/// <param name="Separator">Символ-разделитель, если параметр предполагает перечисление нескольких значений.</param>
public sealed record CreateParameterDefinitionCommand(
    string PhysicalTypeId, string ParameterKey, string DisplayName, string InputType,
    string? DefaultValue, short SortOrder, string SqlFragment, bool IsRequired,
    string? ValuePrefix, string? ValueSuffix, string? Separator);
