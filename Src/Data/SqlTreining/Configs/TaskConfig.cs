using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.Template;

internal sealed class TaskConfig : IEntityTypeConfiguration<SqlTask>
{
    public void Configure(EntityTypeBuilder<SqlTask> builder)
    {
        builder.ToTable("Task");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TaskName).IsRequired().HasMaxLength(256);
        builder.HasOne(x => x.TargetDb).WithMany().HasForeignKey(x => x.TargetDbId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Topic).WithMany(t => t.Tasks).HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ReferenceQuery).WithMany().HasForeignKey(x => x.ReferenceQueryId).OnDelete(DeleteBehavior.Cascade);
    }
}
