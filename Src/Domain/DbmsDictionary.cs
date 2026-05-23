// Domain/DbmsDictionary.cs

using SqlTraining.Domain;
using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

public sealed class DbmsDictionary : AuditableEntity<DbmsDictionaryId, IdentityUserId>
{
    public string DbmsName { get; private set; }
    public string DbmsSystemName { get; private set; }

    // Docker-конфигурация
    public string DockerImage { get; private set; }
    public int DefaultPort { get; private set; }

    // Ключи переменных окружения (например, "POSTGRES_USER" или "MYSQL_ROOT_PASSWORD")
    public string EnvUserKey { get; private set; }
    public string EnvPasswordKey { get; private set; }
    public string EnvDatabaseKey { get; private set; }
    public string? ExtraEnvConfig { get; private set; } // Формат "KEY1=VAL1;KEY2=VAL2"

    // Дефолтные значения для инициализации (креды)
    public string DefaultDatabase { get; private set; }
    public string DefaultUsername { get; private set; }
    public string DefaultPassword { get; private set; }

    private readonly List<PhysicalType> physicalTypes = [];

    /// <summary>
    /// Физические типы данных, доступные в данной СУБД.
    /// </summary>
    public IReadOnlyCollection<PhysicalType> PhysicalTypes => physicalTypes.AsReadOnly();

    private DbmsDictionary(
        DbmsDictionaryId id,
        string dbmsName,
        string dbmsSystemName,
        string dockerImage,
        int defaultPort,
        string envUserKey,
        string envPasswordKey,
        string envDatabaseKey,
        string? extraEnvConfig,
        string defaultDatabase,
        string defaultUsername,
        string defaultPassword) : base(id)
    {
        DbmsName = dbmsName;
        DbmsSystemName = dbmsSystemName;
        DockerImage = dockerImage;
        DefaultPort = defaultPort;
        EnvUserKey = envUserKey;
        EnvPasswordKey = envPasswordKey;
        EnvDatabaseKey = envDatabaseKey;
        ExtraEnvConfig = extraEnvConfig;
        DefaultDatabase = defaultDatabase;
        DefaultUsername = defaultUsername;
        DefaultPassword = defaultPassword;
    }

    public static DbmsDictionary Create(
        DbmsDictionaryId? id,
        string dbmsName,
        string dbmsSystemName,
        string dockerImage,
        int defaultPort,
        string envUserKey,
        string envPasswordKey,
        string envDatabaseKey,
        string? extraEnvConfig,
        string defaultDatabase,
        string defaultUsername,
        string defaultPassword,
        IdentityUserId creatorId)
    {
        var dbms = new DbmsDictionary(
            id ?? DbmsDictionaryId.New(),
            dbmsName, dbmsSystemName, dockerImage, defaultPort,
            envUserKey, envPasswordKey, envDatabaseKey, extraEnvConfig,
            defaultDatabase, defaultUsername, defaultPassword);

        dbms.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return dbms;
    }

    public void Update(
        string dbmsName,
        string dbmsSystemName,
        string dockerImage,
        int defaultPort,
        string envUserKey,
        string envPasswordKey,
        string envDatabaseKey,
        string? extraEnvConfig,
        string defaultDatabase,
        string defaultUsername,
        string defaultPassword,
        IdentityUserId updaterId)
    {
        DbmsName = dbmsName;
        DbmsSystemName = dbmsSystemName;
        DockerImage = dockerImage;
        DefaultPort = defaultPort;
        EnvUserKey = envUserKey;
        EnvPasswordKey = envPasswordKey;
        EnvDatabaseKey = envDatabaseKey;
        ExtraEnvConfig = extraEnvConfig;
        DefaultDatabase = defaultDatabase;
        DefaultUsername = defaultUsername;
        DefaultPassword = defaultPassword;

        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
