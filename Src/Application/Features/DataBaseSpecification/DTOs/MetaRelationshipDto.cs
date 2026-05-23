namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Описание связи (Foreign Key) между двумя мета-атрибутами.
/// </summary>
/// <param name="Id">Идентификатор связи.</param>
/// <param name="RelationshipName">Системное имя внешнего ключа (например, 'FK_Orders_Users').</param>
/// <param name="SourceAttributeId">Атрибут, который ссылается на родителя (Child/Foreign Key).</param>
/// <param name="TargetAttributeId">Родительский атрибут (Parent/Primary Key).</param>
/// <param name="DeleteRule">Действие при удалении (CASCADE, SET NULL, NO ACTION).</param>
/// <param name="UpdateRule">Действие при обновлении (CASCADE, RESTRICT).</param>
public sealed record MetaRelationshipDto(
    string Id, string RelationshipName, string SourceAttributeId,
    string TargetAttributeId, string? DeleteRule, string? UpdateRule);
