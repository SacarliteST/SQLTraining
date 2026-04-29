using SqlTraining.Contracts.CellValue;

namespace SqlTraining.Client.CellValue;

/// <summary> Клиент для работы с атомарными значениями ячеек (EAV модель). </summary>
public interface ICellValueClient : IBaseCrudClient<CellValueResponse, CreateCellValueRequest, UpdateCellValueRequest, string> { }
