using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class MetaAttributeRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,MetaAttribute, MetaAttributeId>(databaseContext), IMetaAttributeRepository { }
