using FeedbackSystem.Modules.Comment.Core.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FeedbackSystem.Modules.Comment.Core.DAL.EF.Config;

public class CommentReadConfiguration : IEntityTypeConfiguration<CommentReadModel>
{
    public void Configure(EntityTypeBuilder<CommentReadModel> builder)
    {
        // Primary Key
        builder
            .HasKey(c => c.Id);
        
        
        // Builders
        builder
            .Property(c => c.UserId);


        builder
            .Property(c => c.ReferenceId);
      
        // Table name:
        builder.ToTable("Comments");
    }
}