using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Config;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;

public sealed class FeedbackReadDbContext : DbContext
{
    public DbSet<FeedbackReadModel> Feedbacks { get; set; }
    public DbSet<CategoryReadModel> Categories { get; set; }

    //  dotnet ef migrations add Feedback_Read_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context FeedbackReadDbContext

    
    public FeedbackReadDbContext(DbContextOptions<FeedbackReadDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("feedback");
        base.OnModelCreating(modelBuilder);
        
        var configuration = new FeedbackReadConfiguration();
        var categoryConfiguration = new CategoryReadConfiguration();
        modelBuilder.ApplyConfiguration<FeedbackReadModel>(configuration);
        modelBuilder.ApplyConfiguration<FeedbackUpdateReadModel>(configuration);
        modelBuilder.ApplyConfiguration<CategoryReadModel>(categoryConfiguration);
    }
}