using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Analytics.Core.Exceptions;

public class AnalytcisNotFoundException : CustomException
{
    public AnalytcisNotFoundException(Guid id) : base($"Analytics with ID: {id} was not found", "Fant ikke statistikk")
    {
    }
}