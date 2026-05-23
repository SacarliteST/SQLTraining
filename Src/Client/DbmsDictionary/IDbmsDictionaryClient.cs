using SqlTraining.Contracts.DbmsDictionary;

namespace SqlTraining.Client.DbmsDictionary;

/// <summary> Клиент для доступа к справочнику поддерживаемых СУБД. </summary>
public interface IDbmsDictionaryClient : IBaseCrudClient<DbmsDictionaryResponse, CreateDbmsDictionaryRequest, UpdateDbmsDictionaryRequest, string> { }
