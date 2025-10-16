using FeedbackSystem.Modules.Rating.Core.Domain.Entities;
using FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Config;

public class RatingWriteConfiguration : IEntityTypeConfiguration<RatingEntity>, IEntityTypeConfiguration<RatingItem>
{
    public void Configure(EntityTypeBuilder<RatingEntity> builder)
    {
        builder.HasKey(r => r.Id);

        builder
            .HasMany(typeof(RatingItem), "_ratingItems")
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Ratings");
    }

    public void Configure(EntityTypeBuilder<RatingItem> builder)
    {
        builder.Property<Guid>("Id");
        builder.Property(r => r.Value);
        builder.Property(r => r.UserId);
        builder.Property(r => r.AtCreated);
        builder.Property(r => r.AtEdited);
        builder.ToTable("RatingItems");
    }
}