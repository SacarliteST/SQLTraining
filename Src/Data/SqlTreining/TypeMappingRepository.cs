using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class TypeMappingRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext, TypeMapping, TypeMappingId>(databaseContext), ITypeMappingRepository { }
