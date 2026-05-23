namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для атрибута (колонки) мета-таблицы.
/// </summary>
/// <param name="Id">Идентификатор атрибута.</param>
/// <param name="MetaTableId">Идентификатор таблицы-владельца.</param>
/// <param name="AbstractTypeId">Идентификатор абстрактного типа данных.</param>
/// <param name="AttributeName">Имя колонки.</param>
/// <param name="IsPrimaryKey">Является ли колонка первичным ключом (PK).</param>
/// <param name="IsRequired">Обязательно ли заполнение колонки (NOT NULL).</param>
/// <param name="SortOrder">Порядок генерации/отображения колонки.</param>
public sealed record MetaAttributeDto(
    string Id, string MetaTableId, string AbstractTypeId, string AttributeName,
    bool IsPrimaryKey, bool IsRequired, short SortOrder);
