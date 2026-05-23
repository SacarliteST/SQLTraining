using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class ParameterDefinitionRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,ParameterDefinition, ParameterDefinitionId>(databaseContext), IParameterDefinitionRepository { }
