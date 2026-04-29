namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для физического типа СУБД.
/// </summary>
/// <param name="Id">Уникальный идентификатор физического типа.</param>
/// <param name="DbmsId">Идентификатор СУБД, к которой принадлежит тип.</param>
/// <param name="TypeName">Системное наименование типа (например, VARCHAR).</param>
public sealed record PhysicalTypeDto(string Id, string DbmsId, string TypeName);
