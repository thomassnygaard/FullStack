using FeedbackSystem.Modules.Image.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Image.Core.Entities;
using FeedbackSystem.Modules.Image.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Image.Core.DAL.Repositories;

public class ImageReferenceRepository : IImageReferenceRepository
{
    private readonly ImageDbContext _context;
    private readonly DbSet<ImageReferenceEntity> _imageReferences;

    public ImageReferenceRepository(ImageDbContext context)
    {
        _context = context;
        _imageReferences = context.ImageReferences;
    }

    public async Task<ImageReferenceEntity> GetAsync(Guid id)
    {
             var imageRef = await _imageReferences.SingleOrDefaultAsync(i => i.ReferenceId == id );
        
                if (imageRef is null)
                {
                    throw new ImageReferenceNotFoundException(id);
                }
        
                return imageRef;
    }

    public async Task AddAsync(ImageReferenceEntity imageEntity)
    {
        await _imageReferences.AddAsync(imageEntity); 
        await _context.SaveChangesAsync(); 
    }

    public async Task UpdateAsync(ImageReferenceEntity imageEntity)
    {
        _imageReferences.Update(imageEntity);
        await _context.SaveChangesAsync(); 
    }

    public async Task DeleteAsync(ImageReferenceEntity imageEntity)
    {
        _imageReferences.Remove(imageEntity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteManyAsync(IEnumerable<ImageReferenceEntity> imageEntities)
    {
        foreach (var imageEntity in imageEntities)
        {
            _imageReferences.Remove(imageEntity);
        }

        await _context.SaveChangesAsync();
    }
}