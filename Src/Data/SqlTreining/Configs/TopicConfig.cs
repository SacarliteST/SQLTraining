using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class TopicConfig : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.ToTable("Topic");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TopicName).IsRequired().HasMaxLength(256);
        builder.HasOne(x => x.ParentTopic).WithMany(t => t.SubTopics).HasForeignKey(x => x.ParentTopicId).OnDelete(DeleteBehavior.Restrict);
    }
}
