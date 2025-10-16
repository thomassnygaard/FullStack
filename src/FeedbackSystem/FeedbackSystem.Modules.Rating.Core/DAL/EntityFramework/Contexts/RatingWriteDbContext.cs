using FeedbackSystem.Modules.Rating.Core.DAL.EF.Config;
using FeedbackSystem.Modules.Rating.Core.Domain.Entities;
using FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Contexts;

public sealed class RatingWriteDbContext : DbContext
{
    public DbSet<RatingEntity> Ratings { get; set; }
    public DbSet<StarEntity> Stars { get; set; }

    //  dotnet ef migrations add Rating_Write_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context RatingWriteDbContext

    
    public RatingWriteDbContext(DbContextOptions<RatingWriteDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("rating");
        base.OnModelCreating(modelBuilder);

        var ratingConfiguration = new RatingWriteConfiguration();
        modelBuilder.ApplyConfiguration<RatingEntity>(ratingConfiguration);
        modelBuilder.ApplyConfiguration<RatingItem>(ratingConfiguration);
        
        
        var starConfiguration = new StarWriteConfiguration();
        modelBuilder.ApplyConfiguration<StarEntity>(starConfiguration);
        modelBuilder.ApplyConfiguration<StarItem>(starConfiguration);
    }
}