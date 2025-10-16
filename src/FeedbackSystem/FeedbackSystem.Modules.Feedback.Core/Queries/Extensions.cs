using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.DTO;

namespace FeedbackSystem.Modules.Feedback.Core.Queries;

internal static class Extensions
{
    public static FeedbackDto AsDto(this FeedbackReadModel readModel)
    {
        var status = StatusReadModel.Create(readModel.Status);
        var category = FeedbackCategoryReadModel.Create(readModel.Category);
        
        var dto = new FeedbackDto
        {
            Id = readModel.Id,
            UserId = readModel.UserId,
            Title = readModel.Title,
            Text = readModel.Text,
            Type = readModel.Type,
            TotalLikes = readModel.TotalLikes,
            CreatedAt = readModel.CreatedAt,
            EditedAt = readModel.EditedAt,
            PingedAt = readModel.PingedAt,
            Published = readModel.Published,
            Status = new StatusDto()
            {
                UserId = status.UserId,
                Value = status.Value
            },
            Category = new CategoryDto()
            {
                Id = category.Id,
                Value = category.Value
            }
        };
        return dto;


    }
    
    public static UpdateDto AsDto(this FeedbackUpdateReadModel readModel)
    {

        var dto = new UpdateDto()
        {
            Id = readModel.Id,
            UserId = readModel.UserId,
            AtCreated = readModel.AtCreated,
            Text = readModel.Text,
            Title = readModel.Title
        };
        return dto;
    }

    public static CategoryDto AsDto(this CategoryReadModel readModel)
    {
        var dto =new CategoryDto()
        {
            Id = readModel.Id,
            Value = readModel.Value
        };
        return dto;
    }
}
            
            
        