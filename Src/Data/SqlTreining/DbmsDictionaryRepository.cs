using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class DbmsDictionaryRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<DbmsDictionary, Guid>(databaseContext), IDbmsDictionaryRepository { }
