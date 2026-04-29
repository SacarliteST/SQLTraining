namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для справочника СУБД.
/// </summary>
/// <param name="Id">Уникальный идентификатор записи СУБД.</param>
/// <param name="DbmsName">Человекочитаемое наименование СУБД (например, "PostgreSQL 14")[cite: 10].</param>
/// <param name="DbmsSystemName">Системное наименование СУБД для внутренней логики (например, "postgresql")[cite: 10].</param>
public sealed record DbmsDictionaryDto(
    string Id,
    string DbmsName,
    string DbmsSystemName);
