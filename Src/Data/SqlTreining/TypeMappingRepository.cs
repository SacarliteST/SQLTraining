using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class TypeMappingRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<TypeMapping, Guid>(databaseContext), ITypeMappingRepository { }
