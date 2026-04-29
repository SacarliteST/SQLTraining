using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class TopicRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,Topic, TopicId>(databaseContext), ITopicRepository { }
