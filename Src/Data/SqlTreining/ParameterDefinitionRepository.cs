using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class ParameterDefinitionRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<ParameterDefinition, Guid>(databaseContext), IParameterDefinitionRepository { }
