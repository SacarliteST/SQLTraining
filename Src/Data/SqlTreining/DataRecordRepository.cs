using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class DataRecordRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,DataRecord, DataRecordId>(databaseContext), IDataRecordRepository { }
