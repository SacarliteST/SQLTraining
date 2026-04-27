using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class AttributeParameterValueRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<AttributeParameterValue, Guid>(databaseContext), IAttributeParameterValueRepository { }
