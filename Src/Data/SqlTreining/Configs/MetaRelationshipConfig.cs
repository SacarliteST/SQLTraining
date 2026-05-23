using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class MetaRelationshipConfig : IEntityTypeConfiguration<MetaRelationship>
{
    public void Configure(EntityTypeBuilder<MetaRelationship> builder)
    {
        builder.ToTable("Meta_Relationship");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RelationshipName).IsRequired().HasMaxLength(128);
        builder.HasOne(x => x.SourceAttribute).WithMany().HasForeignKey(x => x.SourceAttributeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.TargetAttribute).WithMany().HasForeignKey(x => x.TargetAttributeId).OnDelete(DeleteBehavior.Restrict);
    }
}
