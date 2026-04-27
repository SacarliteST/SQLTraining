using SqlPenitrator.Domain;

namespace SqlPenitrator.Application.Services;

public interface ITemplateRepository : IBaseRepository<TemplateObject, Guid>
{
}
