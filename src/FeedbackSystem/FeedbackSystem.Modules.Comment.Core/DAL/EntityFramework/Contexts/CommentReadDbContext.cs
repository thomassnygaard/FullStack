using FeedbackSystem.Modules.Comment.Core.DAL.EF.Config;
using FeedbackSystem.Modules.Comment.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;

public class CommentReadDbContext : DbContext
{
    public DbSet<CommentReadModel> Comments { get; set; }

    //  dotnet ef migrations add Comment_Read_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context CommentReadDbContext

    public CommentReadDbContext(DbContextOptions<CommentReadDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("comment");
        base.OnModelCreating(modelBuilder);

        var configuration = new CommentReadConfiguration();
        modelBuilder.ApplyConfiguration<CommentReadModel>(configuration);
    }
}