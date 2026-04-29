using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.PhysicalType;

namespace SqlTraining.Client.PhysicalType;

internal sealed class PhysicalTypeClient : BaseCrudClient<PhysicalTypeResponse, CreatePhysicalTypeRequest, UpdatePhysicalTypeRequest, string>, IPhysicalTypeClient {
    public PhysicalTypeClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.PhysicalTypes.Types);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.PhysicalTypes.ForType(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.PhysicalTypes.ForPagination(offset, limit));
}
