using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Shared.Abstractions.Domain;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Entities
{
    public class FeedbackEntity : AggregateRoot<FeedbackId>
    {
        // Required fields:
        public FeedbackId Id { get; private set; } 
        public FeedbackUserId UserId { get; private set; }

        // If the feedback is published to Azure DevOps
        public bool Published { get; set; } = false;
        
        // Feedback inputs
        private FeedbackTitle _title;
        private FeedbackText _text;
        private FeedbackType _type;
        private readonly LinkedList<FeedbackUpdateItem> _updateItems = new(); 
        private int _totalLikes { get;  set; }

        // Category
        private CategoryType _category;

        // Status of the feedback.
        private readonly StatusType _status;

        // Dates
        public DateTime CreatedAt { get; private set; }
        public DateTime EditedAt { get; private set; }
        public DateTime PingedAt { get; private set; }

        // Init function
        public FeedbackEntity(FeedbackId id, FeedbackUserId userId, FeedbackTitle title, FeedbackText text,
            FeedbackType type, CategoryType category)
        {
            Id = id;
            UserId = userId;
            _title = title;
            _text = text;
            _type = type;
            _totalLikes = 0;
            _status = new StatusType(userId);
            _category = category;
            CreatedAt = DateTime.UtcNow;
            PingedAt = DateTime.UtcNow;
            EditedAt = DateTime.UtcNow;
        }

        // Needed for database purposes.
        private FeedbackEntity()
        {
        }

        public void AddUpdateItem(FeedbackUpdateItem item)
        {
            _updateItems.AddLast(item);
        }

        public void UpdateTotalLikes(int totalLikes)
        {
            _totalLikes = totalLikes;
        }

        // This function is to be used by admins. More about it in its value object. 
        public void UpdateStatus(Guid userId, string role, string status)
        {
            if (userId == Guid.Empty)
            {
                throw new EmptyUserIdException();
            }

            if (string.IsNullOrWhiteSpace(role))
            {
                throw new EmptyRoleNameException();
            }

            var lowerRole = role.ToLower();

            if (lowerRole == "admin")
            {
                _status.Update(userId, status);
                AddUpdateItem(new FeedbackUpdateItem(userId, "Tilbakemelding status endret", $"Ny tilbakemelding status: {StatusType.TranslateStatusName(status)}"));
                EditedAt = DateTime.UtcNow;
            }
            else
            {
                throw new UnAuthorizedUserException();
            }
        }
        
        // This function marks that feedback is published to azure
        public void Publish()
        {
            Published = true;
        }
        
        // If a feedback is forgotten or far back in display list, users can ping it within a time interval.
        public void Ping()
        {
            if (!((DateTime.UtcNow - PingedAt).TotalDays > 30)) throw new FeedbackPingTooSoonException();
            PingedAt = DateTime.UtcNow;
        }
        
    }
}