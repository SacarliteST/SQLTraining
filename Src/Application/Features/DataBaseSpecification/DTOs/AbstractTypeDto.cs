namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для абстрактного типа данных.
/// </summary>
/// <param name="Id">Уникальный идентификатор абстрактного типа.</param>
/// <param name="TypeName">Наименование абстрактного типа (например, "Строка", "Целое число").</param>
/// <param name="Description">Описание назначения абстрактного типа данных.</param>
public sealed record AbstractTypeDto(
    string Id,
    string TypeName,
    string? Description);
