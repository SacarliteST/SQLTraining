using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class AbstractTypeRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<AbstractType, Guid>(databaseContext), IAbstractTypeRepository { }
