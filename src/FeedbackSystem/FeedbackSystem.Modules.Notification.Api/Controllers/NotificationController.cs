

using FeedbackSystem.Modules.Notification.Core.DTO;
using FeedbackSystem.Modules.Notification.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Notification.Api.Controllers
{
    internal class NotificationController : BaseController
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("notifications")]
        public async Task<ActionResult<Paged<NotificationDto>>> NotificationsAsync( int page, int count)
        {
            var result = await _notificationService.GetNotifications( page, count);
            return Ok(result);
        }
    }
}