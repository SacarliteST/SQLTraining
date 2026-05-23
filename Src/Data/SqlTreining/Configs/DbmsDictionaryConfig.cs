using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class DbmsDictionaryConfig : IEntityTypeConfiguration<DbmsDictionary>
{
    public void Configure(EntityTypeBuilder<DbmsDictionary> builder)
    {
        builder.ToTable("Dbms_Dictionary");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DbmsName).IsRequired().HasMaxLength(64);
        builder.Property(x => x.DbmsSystemName).IsRequired().HasMaxLength(64);

        builder.Property(x => x.DefaultPort).IsRequired();

        builder.Property(x => x.DockerImage).IsRequired().HasMaxLength(255);
        builder.Property(x => x.EnvUserKey).IsRequired().HasMaxLength(64);
        builder.Property(x => x.EnvPasswordKey).IsRequired().HasMaxLength(64);

        builder.Property(x => x.EnvDatabaseKey).IsRequired().HasMaxLength(64);

        builder.Property(x => x.DefaultDatabase).IsRequired().HasMaxLength(64);
        builder.Property(x => x.DefaultUsername).IsRequired().HasMaxLength(64);
        builder.Property(x => x.DefaultPassword).IsRequired().HasMaxLength(64);
    }
}
