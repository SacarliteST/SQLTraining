namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на создание новой мета-таблицы.
/// </summary>
/// <param name="TargetDbId">ID целевой песочницы, в которой создается таблица.</param>
/// <param name="TableName">Имя таблицы (например, 'users' или 'orders').</param>
/// <param name="Description">Необязательный комментарий или описание структуры.</param>
public sealed record CreateMetaTableCommand(string TargetDbId, string TableName, string? Description);
