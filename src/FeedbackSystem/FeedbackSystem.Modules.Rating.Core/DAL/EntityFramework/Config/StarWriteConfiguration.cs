using FeedbackSystem.Modules.Rating.Core.Domain.Entities;
using FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Config;

public class StarWriteConfiguration : IEntityTypeConfiguration<StarEntity>, IEntityTypeConfiguration<StarItem>
{
    public void Configure(EntityTypeBuilder<StarEntity> builder)
    {

        builder.HasKey(r => r.Id);

        builder
            .HasMany(typeof(StarItem), "_starItems")
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Stars");
        
    }

    public void Configure(EntityTypeBuilder<StarItem> builder)
    {
        builder.Property<Guid>("Id");
        builder.Property(r => r.Value);
        builder.Property(r => r.UserId);
        builder.Property(r => r.AtCreated);
        builder.Property(r => r.AtEdited);
        builder.ToTable("StarItems");
        
    }
}