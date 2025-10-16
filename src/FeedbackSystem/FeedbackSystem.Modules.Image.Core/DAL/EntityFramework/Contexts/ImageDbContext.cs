using FeedbackSystem.Modules.Image.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Image.Core.DAL.EF.Contexts;

public class ImageDbContext : DbContext
{
    public DbSet<ImageReferenceEntity> ImageReferences { get; set; }

    //  dotnet ef migrations add Image_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context ImageDbContext

    
    public ImageDbContext(DbContextOptions<ImageDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("image_references");
        base.OnModelCreating(modelBuilder);
    }
}