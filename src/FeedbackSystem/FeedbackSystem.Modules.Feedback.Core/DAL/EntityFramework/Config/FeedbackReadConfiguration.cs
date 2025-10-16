using AutoMapper.Execution;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Config;

internal sealed class FeedbackReadConfiguration : IEntityTypeConfiguration<FeedbackReadModel>, IEntityTypeConfiguration<FeedbackUpdateReadModel>
{
    public void Configure(EntityTypeBuilder<FeedbackReadModel> builder)
    {
        builder.HasKey(pl => pl.Id);

        var feedbackUserIdConverter = new ValueConverter<Guid, string>(s => s.ToString(),
            s => (Guid.Parse(s)));

        builder
            .Property(f => f.UserId)
            .HasConversion(feedbackUserIdConverter);
        
        builder
            .HasMany(f => f.UpdateItems)
            .WithOne(u => u.FeedbackEntity);

        builder.ToTable("Feedbacks");
    }

    public void Configure(EntityTypeBuilder<FeedbackUpdateReadModel> builder)
    {
        builder.ToTable("FeedbackUpdates");
    }
    
}
