using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Modules.Comment.Core.Queries;

public class GetTotalComments : IQuery<int>
{
    public Guid ReferenceId { get; set; }

}