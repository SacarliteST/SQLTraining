using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class ParameterDefinitionConfig : IEntityTypeConfiguration<ParameterDefinition>
{
    public void Configure(EntityTypeBuilder<ParameterDefinition> builder)
    {
        builder.ToTable("Parameter_Definition");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ParameterKey).IsRequired().HasMaxLength(64);
        builder.HasOne(x => x.PhysicalType).WithMany(p => p.ParameterDefinitions).HasForeignKey(x => x.PhysicalTypeId).OnDelete(DeleteBehavior.Cascade);
    }
}
