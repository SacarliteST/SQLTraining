using SqlTraining.Application.Common;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.SqlTrening;

/// <summary> Контракт репозитория для работы с попытками. </summary>
public interface IAttemptRepository : IBaseRepository<Attempt, AttemptId>;
