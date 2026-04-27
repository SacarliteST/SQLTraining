using SqlPenitrator.Application.SqlTrening;
using SqlPenitrator.Data.Core;
using SqlPenitrator.Data.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.SqlTreining;

internal sealed class TopicRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<Topic, Guid>(databaseContext), ITopicRepository { }
