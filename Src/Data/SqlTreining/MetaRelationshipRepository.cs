using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class MetaRelationshipRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<MetaRelationship, Guid>(databaseContext), IMetaRelationshipRepository { }
