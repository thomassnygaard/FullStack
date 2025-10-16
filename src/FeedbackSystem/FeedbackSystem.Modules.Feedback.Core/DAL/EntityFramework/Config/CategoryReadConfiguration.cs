using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Config;

public class CategoryReadConfiguration : IEntityTypeConfiguration<CategoryReadModel>
{
    public void Configure(EntityTypeBuilder<CategoryReadModel> builder)
    {
        builder.HasKey(x => x.Value);
        
        
        
        builder.ToTable("Categories");
    }
}