using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FeedbackSystem.Modules.Comment.Core.DAL.EF.Config;

internal class CommentWriteConfiguration : IEntityTypeConfiguration<CommentEntity>
{
    public void Configure(EntityTypeBuilder<CommentEntity> builder)
    {
        // Primary Key
        builder
            .HasKey(c => c.Id);
        
        // Converters
        var textConverter = new ValueConverter<CommentText, string>(t => t.Value, t => new CommentText(t));
        
        // Builders
        builder
            .Property(f => f.Id)
            .HasConversion(id => id.Value, id => new CommentId(id));
        
        builder
            .Property(c => c.UserId)
            .HasConversion(id => id.Value, id => new CommentUserId(id));

        builder
            .Property(c => c.ReferenceId)
            .HasConversion(id => id.Value, id => new CommentReferenceId(id));
        
        builder
            .Property(typeof(CommentText), "_text")
            .HasConversion(textConverter)
            .HasColumnName("Text");
        
        // Table name:
        builder.ToTable("Comments");
    }
}