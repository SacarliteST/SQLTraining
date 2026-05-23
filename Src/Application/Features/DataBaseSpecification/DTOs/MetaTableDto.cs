namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных, описывающий мета-таблицу.
/// </summary>
/// <param name="Id">Уникальный строковый идентификатор таблицы.</param>
/// <param name="TargetDbId">Идентификатор целевой базы данных (песочницы), к которой привязана таблица.</param>
/// <param name="TableName">Системное имя таблицы в базе данных.</param>
/// <param name="Description">Пользовательское описание назначения таблицы.</param>
public sealed record MetaTableDto(string Id, string TargetDbId, string TableName, string? Description);
