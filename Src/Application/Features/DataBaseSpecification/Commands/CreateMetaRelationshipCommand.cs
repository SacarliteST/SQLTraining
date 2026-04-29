namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary> Команда на создание нового внешнего ключа. </summary>
/// <param name="RelationshipName">Имя связи.</param>
/// <param name="SourceAttributeId">Исходный атрибут (внешний ключ).</param>
/// <param name="TargetAttributeId">Целевой атрибут (на который ссылаемся).</param>
/// <param name="DeleteRule">Правило удаления родительской записи.</param>
/// <param name="UpdateRule">Правило обновления родительской записи.</param>
public sealed record CreateMetaRelationshipCommand(
    string RelationshipName, string SourceAttributeId, string TargetAttributeId,
    string? DeleteRule, string? UpdateRule);
