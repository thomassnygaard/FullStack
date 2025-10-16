using FeedbackSystem.Modules.Image.Core.Exceptions;

namespace FeedbackSystem.Modules.Image.Core.Entities;

public class ImageReferenceEntity
{
    public Guid Id { get; set; }
    public Guid ReferenceId { get; set; }
    public string FileName { get; set; }

    public ImageReferenceEntity(Guid referenceId, string fileName)
    {
        Id = new Guid();
        ReferenceId = referenceId;
        FileName = fileName;
    }
    
    public static ImageReferenceEntity? Split(string fileName)
    {
        var splitFileName = fileName.Split('_');

        var refId = Guid.Parse(splitFileName.First());

        if (refId == Guid.Empty)
        {
            throw new InvalidImageReferenceIdException();
        }

        return null;
    }

    public string GetFileNameFormat()
        => $"{ReferenceId}_{FileName}";
}