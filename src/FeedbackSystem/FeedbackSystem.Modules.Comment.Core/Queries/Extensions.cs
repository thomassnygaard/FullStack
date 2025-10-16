using FeedbackSystem.Modules.Comment.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Comment.Core.DTO;

namespace FeedbackSystem.Modules.Comment.Core.Queries;

internal static class Extensions
{
    public static CommentDto AsDto(this CommentReadModel readModel)
    {
        var dto = new CommentDto()
        {
            Id = readModel.Id,
            UserId = readModel.UserId,
            ReferenceId = readModel.ReferenceId,
            AtEdited = readModel.AtEdited,
            AtCreated = readModel.AtCreated,
            Text = readModel.Text
        };
        return dto;
    }
}