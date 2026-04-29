namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на обновление параметров существующей мета-таблицы.
/// </summary>
/// <param name="Id">Идентификатор обновляемой таблицы.</param>
/// <param name="TableName">Новое системное имя таблицы.</param>
/// <param name="Description">Новое описание.</param>
public sealed record UpdateMetaTableCommand(string Id, string TableName, string? Description);
