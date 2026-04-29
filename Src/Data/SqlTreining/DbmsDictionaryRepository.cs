using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class DbmsDictionaryRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,DbmsDictionary, DbmsDictionaryId>(databaseContext), IDbmsDictionaryRepository { }
