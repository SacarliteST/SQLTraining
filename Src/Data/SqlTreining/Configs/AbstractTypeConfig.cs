using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class AbstractTypeConfig : IEntityTypeConfiguration<AbstractType>
{
    public void Configure(EntityTypeBuilder<AbstractType> builder)
    {
        builder.ToTable("Abstract_Type");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TypeName).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Description).HasMaxLength(256);
    }
}
