using SqlTraining.Contracts.Attempt;

namespace SqlTraining.Client.Attempt;

/// <summary> Клиент для взаимодействия с API попыток выполнения SQL-заданий. </summary>
public interface IAttemptClient : IBaseCrudClient<AttemptResponse, CreateAttemptRequest, UpdateAttemptRequest, string> { }
