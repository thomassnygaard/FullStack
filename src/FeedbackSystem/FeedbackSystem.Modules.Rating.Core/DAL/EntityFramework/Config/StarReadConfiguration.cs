using FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Config;

public class StarReadConfiguration : IEntityTypeConfiguration<StarReadModel>, IEntityTypeConfiguration<StarItemReadModel>
{
    public void Configure(EntityTypeBuilder<StarReadModel> builder)
    {
        
        builder.HasKey(r => r.Id);

        builder
            .HasMany(r => r.StarItems)
            .WithOne(r => r.StarEntity);

        builder.ToTable("Stars");
    }

    public void Configure(EntityTypeBuilder<StarItemReadModel> builder)
    {
        builder.ToTable("StarItems");
    }
}