using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.DevOps.Core.Messages.Publish


{

    public record FeedbackPublishedSuccess(Guid Id) : IMessage;

}