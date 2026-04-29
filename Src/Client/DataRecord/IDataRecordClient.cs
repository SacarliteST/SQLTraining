using SqlTraining.Contracts.DataRecord;

namespace SqlTraining.Client.DataRecord;

/// <summary> Клиент для управления строками данных (якорями EAV модели). </summary>
public interface IDataRecordClient : IBaseCrudClient<DataRecordResponse, CreateDataRecordRequest, UpdateDataRecordRequest, string> { }
