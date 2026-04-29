using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class PhysicalTypeRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,PhysicalType, PhysicalTypeId>(databaseContext), IPhysicalTypeRepository { }
