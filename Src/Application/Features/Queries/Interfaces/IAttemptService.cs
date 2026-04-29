using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Queries.Commands;
using SqlTraining.Application.Features.Queries.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Queries.Interfaces;

/// <summary> Контракт сервиса для управления попытками выполнения заданий. </summary>
public interface IAttemptService : IBaseCrudService<Attempt, AttemptDto, AttemptId>
{
    /// <summary> Фиксирует новую попытку. </summary>
    /// <param name="command">Данные попытки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>DTO созданной попытки.</returns>
    Task<AttemptDto> CreateAsync(CreateAttemptCommand command, CancellationToken cancellationToken = default);

    /// <summary> Обновляет результат существующей попытки. </summary>
    /// <param name="command">Данные для обновления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateAsync(UpdateAttemptCommand command, CancellationToken cancellationToken = default);
}
