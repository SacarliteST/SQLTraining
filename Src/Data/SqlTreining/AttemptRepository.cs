using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;


internal sealed class AttemptRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,Attempt, AttemptId>(databaseContext), IAttemptRepository { }
