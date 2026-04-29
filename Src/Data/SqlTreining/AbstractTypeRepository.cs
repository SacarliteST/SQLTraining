using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class AbstractTypeRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,AbstractType, AbstractTypeId>(databaseContext),IAbstractTypeRepository { }
