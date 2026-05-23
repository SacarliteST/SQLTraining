namespace SqlTraining.Application.Features.Schema.interfaces;

public interface ITypeResolverService
{
    string ResolvePhysicalType(Guid dbmsId, Guid abstractTypeId, Dictionary<string, string> parameters);
}
