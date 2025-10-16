using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands;

public record DeleteRating(Guid Id) : ICommand;