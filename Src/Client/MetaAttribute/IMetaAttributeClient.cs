using SqlTraining.Contracts.MetaAttribute;

namespace SqlTraining.Client.MetaAttribute;

/// <summary> Клиент для управления метаданными колонок (атрибутами) таблиц. </summary>
public interface IMetaAttributeClient : IBaseCrudClient<MetaAttributeResponse, CreateMetaAttributeRequest, UpdateMetaAttributeRequest, string> { }
