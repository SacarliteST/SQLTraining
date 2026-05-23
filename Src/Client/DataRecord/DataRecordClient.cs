using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.DataRecord;

namespace SqlTraining.Client.DataRecord;

internal sealed class DataRecordClient : BaseCrudClient<DataRecordResponse, CreateDataRecordRequest, UpdateDataRecordRequest, string>, IDataRecordClient {
    public DataRecordClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.DataRecords.Records);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.DataRecords.ForRecord(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.DataRecords.ForPagination(offset, limit));
}
