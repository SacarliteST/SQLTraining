using Microsoft.EntityFrameworkCore;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.SqlTreining;

internal sealed class PhysicalTypeRepository(SqlTrainingDbContext databaseContext)
    : RepositoryBase<SqlTrainingDbContext,PhysicalType, PhysicalTypeId>(databaseContext), IPhysicalTypeRepository
{
    private readonly SqlTrainingDbContext databaseContext = databaseContext;

    public async Task<IReadOnlyList<PhysicalType>> GetByIdsWithParametersAsync(
        IEnumerable<PhysicalTypeId> ids,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ids);

        var idsList = ids.ToList();
        if (idsList.Count == 0)
        {
            return Array.Empty<PhysicalType>();
        }

        // Используем Include для жадной загрузки (Eager Loading) параметров
        // AsNoTracking() полезен, если мы собираемся только читать данные для генерации DDL
        return await databaseContext.Set<PhysicalType>()
            .AsNoTracking()
            .Include(pt => pt.ParameterDefinitions)
            .Where(pt => idsList.Contains(pt.Id))
            .ToListAsync(cancellationToken);
    }
}
