namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary> Команда на изменение параметров внешнего ключа. </summary>
/// <param name="Id">Идентификатор обновляемой связи.</param>
/// <param name="RelationshipName">Новое имя связи.</param>
/// <param name="DeleteRule">Новое правило удаления.</param>
/// <param name="UpdateRule">Новое правило обновления.</param>
public sealed record UpdateMetaRelationshipCommand(
    string Id, string RelationshipName, string? DeleteRule, string? UpdateRule);
