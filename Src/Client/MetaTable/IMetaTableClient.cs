using SqlTraining.Contracts.MetaTable;

namespace SqlTraining.Client.MetaTable;

/// <summary> Клиент для управления структурами мета-таблиц в песочницах. </summary>
public interface IMetaTableClient : IBaseCrudClient<MetaTableResponse, CreateMetaTableRequest, UpdateMetaTableRequest, string> { }
