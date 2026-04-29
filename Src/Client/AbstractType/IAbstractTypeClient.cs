using SqlTraining.Contracts.AbstractType;

namespace SqlTraining.Client.AbstractType;

/// <summary> Клиент для работы с API абстрактных типов данных. </summary>
public interface IAbstractTypeClient : IBaseCrudClient<AbstractTypeResponse, CreateOrUpdateAbstractTypeRequest, CreateOrUpdateAbstractTypeRequest, string> { }
