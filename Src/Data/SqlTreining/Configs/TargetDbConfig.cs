using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class TargetDbConfig : IEntityTypeConfiguration<TargetDb>
{
    public void Configure(EntityTypeBuilder<TargetDb> builder)
    {
        builder.ToTable("Target_Db");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.DbName).IsRequired().HasMaxLength(128);
        builder.HasOne(x => x.Dbms).WithMany().HasForeignKey(x => x.DbmsId).OnDelete(DeleteBehavior.Restrict);
    }
}
