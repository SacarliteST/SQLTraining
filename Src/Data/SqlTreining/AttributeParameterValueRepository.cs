using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class AttributeParameterValueRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,AttributeParameterValue, AttributeParameterValueId>(databaseContext), IAttributeParameterValueRepository { }
