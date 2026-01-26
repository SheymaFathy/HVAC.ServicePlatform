using HVAC.ServicePlatform.DTOs;
using HVAC.ServicePlatform.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HVAC.ServicePlatform.Controllers
{
    [Route("api/[controller]")]
    public class NotificationController : BaseController
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // GET: api/notifications
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications()
        {
            var notifications = await _notificationService.GetUserNotificationsAsync(UserId);
            return Ok(notifications);
        }

        // PUT: api/notifications/{id}/read
        [HttpPut("{id:int}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _notificationService.MarkAsReadAsync(id, UserId);
            return Ok(new { message = "Notification marked as read" });
        }

        // PUT: api/notifications/read-all
        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            await _notificationService.MarkAllAsReadAsync(UserId);
            return Ok(new { message = "All notifications marked as read" });
        }
    }
}
