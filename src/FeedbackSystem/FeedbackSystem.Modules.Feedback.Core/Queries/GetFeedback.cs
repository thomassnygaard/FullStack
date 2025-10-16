using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Modules.Feedback.Core.Queries
{

    public class GetFeedback : IQuery<FeedbackDto>
    {
        public Guid id { get; set; }
    }

}