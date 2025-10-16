using FeedbackSystem.Modules.Notification.Core.Domain.Exceptions;
using Humanizer;

namespace FeedbackSystem.Modules.Notification.Core.Domain.ValueObjects;

public class NotificationType
{

        public NotifcationTypes Value;

        public NotificationType(string type)
        {
            Set(type);
        }

        private void Set(string type)
        {
            

            type = type.ToLower();

            Value = type switch
            {
                "status" => NotifcationTypes.Status,
                "rating" => NotifcationTypes.Rating,
                "comment" => NotifcationTypes.Comment,
                _ => throw new InvalidNotificationTypeException()
            };
        }
        public enum NotifcationTypes
        {
            Status,
            Comment,
            Rating,
        }
    
        public override string ToString() 
            => $"{Value.Humanize()}";
    
}