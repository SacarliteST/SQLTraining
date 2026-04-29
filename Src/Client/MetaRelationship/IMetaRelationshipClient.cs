using SqlTraining.Contracts.MetaRelationship;

namespace SqlTraining.Client.MetaRelationship;

/// <summary> Клиент для управления связями (внешними ключами) между мета-атрибутами. </summary>
public interface IMetaRelationshipClient : IBaseCrudClient<MetaRelationshipResponse, CreateMetaRelationshipRequest, UpdateMetaRelationshipRequest, string> { }
