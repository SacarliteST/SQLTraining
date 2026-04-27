using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class TargetDbRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<TargetDb, Guid>(databaseContext), ITargetDbRepository { }
