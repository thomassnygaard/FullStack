using FeedbackSystem.Modules.Comment.Core.DTO;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Modules.Comment.Core.Queries
{
    public class GetComments : QueryPaged<CommentDto>
    {
        public Guid ReferenceId { get; set; }
    }
}