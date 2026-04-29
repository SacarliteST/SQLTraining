using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Сервис для управления строками данных (якорями EAV модели).
/// </summary>
public interface IDataRecordService : IBaseCrudService<DataRecord, DataRecordDto, DataRecordId>
{
    /// <summary>
    /// Создает новую запись.
    /// </summary>
    /// <param name="command">Команда на создание новой строки данных.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>DTO созданной строки данных.</returns>
    Task<DataRecordDto> CreateAsync(CreateDataRecordCommand command, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет существующую запись.
    /// </summary>
    /// <param name="command">Команда на обновление строки данных.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>DTO обновленной строки данных.</returns>
    Task<DataRecordDto> UpdateAsync(UpdateDataRecordCommand command, CancellationToken cancellationToken = default);
}
