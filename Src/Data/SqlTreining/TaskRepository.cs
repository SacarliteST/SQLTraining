using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class SqlTaskRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,SqlTask, SqlTaskId>(databaseContext), ISqlTaskRepository { }
