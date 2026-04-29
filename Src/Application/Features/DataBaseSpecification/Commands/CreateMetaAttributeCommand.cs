namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary> Команда на создание нового атрибута в таблице. </summary>
/// <param name="MetaTableId">Таблица, куда добавляется атрибут.</param>
/// <param name="AbstractTypeId">Логический тип данных атрибута.</param>
/// <param name="AttributeName">Имя колонки (например, 'created_at').</param>
/// <param name="IsPrimaryKey">Флаг первичного ключа.</param>
/// <param name="IsRequired">Флаг обязательности поля.</param>
/// <param name="SortOrder">Индекс сортировки колонки.</param>
public sealed record CreateMetaAttributeCommand(
    string MetaTableId, string AbstractTypeId, string AttributeName,
    bool IsPrimaryKey, bool IsRequired, short SortOrder);
