namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на создание нового правила сопоставления типов.
/// </summary>
/// <param name="AbstractTypeId">ID логического типа.</param>
/// <param name="PhysicalTypeId">ID конкретного типа в выбранной СУБД.</param>
/// <param name="DbmsId">ID целевой СУБД.</param>
/// <param name="IsDefault">Установить ли этот маппинг как основной по умолчанию.</param>
public sealed record CreateTypeMappingCommand(string AbstractTypeId, string PhysicalTypeId, string DbmsId, bool IsDefault);
