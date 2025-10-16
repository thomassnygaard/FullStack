using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Config;
using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;

public sealed class FeedbackWriteDbContext : DbContext
{
    public DbSet<FeedbackEntity> Feedbacks { get; set; }
    public DbSet<CategoryType> Categories { get; set; }

    //  dotnet ef migrations add Feedback_Write_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context FeedbackWriteDbContext

    
    public FeedbackWriteDbContext(DbContextOptions<FeedbackWriteDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("feedback");
        base.OnModelCreating(modelBuilder);

        var configuration = new FeedbackWriteConfiguration();
        var categoryConfiguration = new CategoryWriteConfiguration();
        
        modelBuilder.ApplyConfiguration<FeedbackEntity>(configuration);
        modelBuilder.ApplyConfiguration<FeedbackUpdateItem>(configuration);
        modelBuilder.ApplyConfiguration<CategoryType>(categoryConfiguration);
    }
}