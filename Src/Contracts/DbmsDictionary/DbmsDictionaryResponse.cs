namespace SqlTraining.Contracts.DbmsDictionary;

/// <summary>
/// Модель ответа с информацией о СУБД из справочника.
/// </summary>
public class DbmsDictionaryResponse
{
    public string Id { get; set; } = string.Empty;
    public string DbmsName { get; set; } = string.Empty;
    public string DbmsSystemName { get; set; } = string.Empty;
    public string DockerImage { get; set; } = string.Empty;
    public int DefaultPort { get; set; }
    public string DefaultDatabase { get; set; } = string.Empty;
    public string DefaultUsername { get; set; } = string.Empty;
    public string DefaultPassword { get; set; } = string.Empty;
}
