using SqlTraining.Contracts.TargetDb;

namespace SqlTraining.Client.TargetDb;

/// <summary> Клиент для управления целевыми базами данных (песочницами). </summary>
public interface ITargetDbClient : IBaseCrudClient<TargetDbResponse, CreateTargetDbRequest, UpdateTargetDbRequest, string> { }
