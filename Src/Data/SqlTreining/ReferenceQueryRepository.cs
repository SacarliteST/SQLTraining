using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class ReferenceQueryRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,SqlQuery, SqlQueryId>(databaseContext), IReferenceQueryRepository { }
