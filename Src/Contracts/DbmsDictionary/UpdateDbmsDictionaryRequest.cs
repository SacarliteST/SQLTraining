namespace SqlTraining.Contracts.DbmsDictionary;

/// <summary>
/// Модель запроса на обновление существующей записи в справочнике СУБД.
/// </summary>
public sealed class UpdateDbmsDictionaryRequest
{
    public string? DbmsName { get; set; }
    public string? DbmsSystemName { get; set; }
    public string? DockerImage { get; set; }
    public string? DefaultPort { get; set; }
    public string? EnvUserKey { get; set; }
    public string? EnvPasswordKey { get; set; }
    public string? EnvDatabaseKey { get; set; }
    public string? ExtraEnvConfig { get; set; }
    public string? DefaultDatabase { get; set; }
    public string? DefaultUsername { get; set; }
    public string? DefaultPassword { get; set; }
}
