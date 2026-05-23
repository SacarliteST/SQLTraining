using SqlTraining.Contracts.PhysicalType;

namespace SqlTraining.Client.PhysicalType;

/// <summary> Клиент для работы с физическими типами данных СУБД. </summary>
public interface IPhysicalTypeClient : IBaseCrudClient<PhysicalTypeResponse, CreatePhysicalTypeRequest, UpdatePhysicalTypeRequest, string> { }
