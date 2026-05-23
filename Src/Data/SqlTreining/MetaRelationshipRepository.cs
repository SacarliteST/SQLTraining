using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class MetaRelationshipRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,MetaRelationship, MetaRelationshipId>(databaseContext), IMetaRelationshipRepository { }
