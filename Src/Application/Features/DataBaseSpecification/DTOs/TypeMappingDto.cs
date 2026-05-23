namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Сведения о соответствии абстрактного типа данных физическому типу в конкретной СУБД.
/// </summary>
/// <param name="Id">Идентификатор маппинга.</param>
/// <param name="AbstractTypeId">Ссылка на логический тип (например, 'Строка').</param>
/// <param name="PhysicalTypeId">Ссылка на системный тип СУБД (например, 'VARCHAR').</param>
/// <param name="DbmsId">Идентификатор СУБД, для которой настроено правило.</param>
/// <param name="IsDefault">Признак основного типа для данной СУБД.</param>
public sealed record TypeMappingDto(string Id, string AbstractTypeId, string PhysicalTypeId, string DbmsId, bool IsDefault);
