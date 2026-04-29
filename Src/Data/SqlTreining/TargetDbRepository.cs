using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class TargetDbRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,TargetDb, TargetDbId>(databaseContext), ITargetDbRepository { }
