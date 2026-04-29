using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class MetaTableRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,MetaTable, MetaTableId>(databaseContext), IMetaTableRepository { }
