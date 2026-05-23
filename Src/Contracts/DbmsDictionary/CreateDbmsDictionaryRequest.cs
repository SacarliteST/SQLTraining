namespace SqlTraining.Contracts.DbmsDictionary;

/// <summary>
/// Модель запроса на создание новой записи в справочнике СУБД.
/// </summary>
public sealed class CreateDbmsDictionaryRequest
{
    public string? DbmsName { get; set; }
    public string? DbmsSystemName { get; set; }
    public string? DockerImage { get; set; }
    public string? DefaultPort { get; set; }

    // Динамические ключи
    public string? EnvUserKey { get; set; }
    public string? EnvPasswordKey { get; set; }
    public string? EnvDatabaseKey { get; set; }
    public string? ExtraEnvConfig { get; set; }

    // Значения
    public string? DefaultDatabase { get; set; }
    public string? DefaultUsername { get; set; }
    public string? DefaultPassword { get; set; }
}
