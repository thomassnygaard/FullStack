using AutoMapper.Execution;
using FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Config;

public class RatingReadConfiguration : IEntityTypeConfiguration<RatingReadModel>, IEntityTypeConfiguration<RatingItemReadModel>
{
    public void Configure(EntityTypeBuilder<RatingReadModel> builder)
    {
        builder.HasKey(r => r.Id);

        builder
            .HasMany(r => r.RatingItems)
            .WithOne(r => r.RatingEntity);

        builder.ToTable("Ratings");
    }

    public void Configure(EntityTypeBuilder<RatingItemReadModel> builder)
    {
        builder.ToTable("RatingItems");
    }
}