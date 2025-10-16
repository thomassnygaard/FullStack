using FeedbackSystem.Modules.Analytics.Core.Entities;

namespace FeedbackSystem.Modules.Analytics.Core.DTO;

internal static class Extensions
{
    public static AnalyticsDto AsDto(this AnalyticsEntity dbEntity)
    {
        var dto = new AnalyticsDto()
        {
            Id = dbEntity.Id,
            AtCompleted = dbEntity.AtCompleted,
            AtCreated = dbEntity.AtCreated,
            Type = dbEntity.Type
        };
        return dto;


    }
}