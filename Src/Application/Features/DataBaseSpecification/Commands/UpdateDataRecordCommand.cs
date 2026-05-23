namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на обновление метаданных строки (например, изменение порядка сортировки).
/// </summary>
/// <param name="Id">Идентификатор обновляемой строки данных.</param>
/// <param name="SortOrder">Новый порядок сортировки.</param>
public sealed record UpdateDataRecordCommand(
    string Id,
    int? SortOrder);
