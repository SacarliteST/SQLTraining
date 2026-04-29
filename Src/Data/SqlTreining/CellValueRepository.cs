using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class CellValueRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,CellValue, CellValueId>(databaseContext), ICellValueRepository { }
