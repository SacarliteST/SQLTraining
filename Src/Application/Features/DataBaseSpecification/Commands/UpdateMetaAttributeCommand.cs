namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary> Команда на обновление параметров колонки. </summary>
/// <param name="Id">ID обновляемой колонки.</param>
/// <param name="AttributeName">Новое имя.</param>
/// <param name="IsPrimaryKey">Новый статус PK.</param>
/// <param name="IsRequired">Новый статус обязательности.</param>
/// <param name="SortOrder">Новый порядок сортировки.</param>
public sealed record UpdateMetaAttributeCommand(
    string Id, string AttributeName, bool IsPrimaryKey, bool IsRequired, short SortOrder);
