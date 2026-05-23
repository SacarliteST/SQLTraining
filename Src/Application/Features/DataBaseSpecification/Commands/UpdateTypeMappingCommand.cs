namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на изменение статуса маппинга.
/// </summary>
/// <param name="Id">Идентификатор правила.</param>
/// <param name="IsDefault">Новый статус использования по умолчанию.</param>
public sealed record UpdateTypeMappingCommand(string Id, bool IsDefault);
