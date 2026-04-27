namespace SqlPenitrator.Domain;

public sealed class AbstractType
{
    public Guid Id { get; private set; }
    public string TypeName { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private readonly List<TypeMapping> typeMappings = [];
    public IReadOnlyCollection<TypeMapping> TypeMappings => typeMappings.AsReadOnly();

    private AbstractType(Guid? id, string typeName, string? description)
    {
        Id = id ?? Guid.NewGuid();
        TypeName = typeName;
        Description = description;
    }

    public static AbstractType Create(Guid? id, string typeName, string? description)
        => new(id, typeName, description);

    /// <summary>
    /// Обновить описание или имя абстрактного типа
    /// </summary>
    public void Update(string typeName, string? description)
    {
        TypeName = typeName;
        Description = description;
    }
}
