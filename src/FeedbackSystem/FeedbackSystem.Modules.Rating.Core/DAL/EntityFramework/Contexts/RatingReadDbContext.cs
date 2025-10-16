using FeedbackSystem.Modules.Rating.Core.DAL.EF.Config;
using FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Contexts;

public class RatingReadDbContext : DbContext
{
    public DbSet<RatingReadModel> Ratings { get; set; }
    public DbSet<StarReadModel> Stars { get; set; }

    //  dotnet ef migrations add Rating_Read_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context RatingReadDbContext

    
    public RatingReadDbContext(DbContextOptions<RatingReadDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("rating");
        base.OnModelCreating(modelBuilder);

        var ratingConfiguration = new RatingReadConfiguration();
        modelBuilder.ApplyConfiguration<RatingReadModel>(ratingConfiguration);
        modelBuilder.ApplyConfiguration<RatingItemReadModel>(ratingConfiguration);
        
        
        var starConfiguration = new StarReadConfiguration();
        modelBuilder.ApplyConfiguration<StarReadModel>(starConfiguration);
        modelBuilder.ApplyConfiguration<StarItemReadModel>(starConfiguration);
    }
}