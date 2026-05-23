using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class AttributeParameterValueConfig : IEntityTypeConfiguration<AttributeParameterValue>
{
    public void Configure(EntityTypeBuilder<AttributeParameterValue> builder)
    {
        builder.ToTable("Attribute_Parameter_Value");
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.MetaAttribute).WithMany().HasForeignKey(x => x.MetaAttributeId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.ParameterDefinition).WithMany(p => p.AttributeParameterValues).HasForeignKey(x => x.ParameterDefinitionId).OnDelete(DeleteBehavior.Restrict);
    }
}
