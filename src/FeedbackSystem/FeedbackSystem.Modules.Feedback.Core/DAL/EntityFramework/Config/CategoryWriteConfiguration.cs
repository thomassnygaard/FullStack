using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Config;

public class CategoryWriteConfiguration : IEntityTypeConfiguration<CategoryType>
{
    public void Configure(EntityTypeBuilder<CategoryType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Value);
        
        builder.ToTable("Categories");
    }
}