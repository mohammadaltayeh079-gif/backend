using EhkiHealth.BusinessLayer.DTO.Notification;
using EhkiHealth.BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using EhkiHealth.BusinessLayer.DTO.Notification;
using EhkiHealth.BusinessLayer.Services;
namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserNotifications(string userId, string userType)
        {
            var notifications = await _notificationService.GetUserNotificationsAsync(userId, userType);
            return Ok(notifications);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification(CreateNotificationDTO dto)
        {
            int id = await _notificationService.CreateNotificationAsync(dto);
            return Ok(id);
        }

        [HttpPut("{notificationId}/read")]
        public async Task<IActionResult> MarkAsRead(int notificationId)
        {
            var result = await _notificationService.MarkAsReadAsync(notificationId);

            if (!result)
                return BadRequest("Failed");

            return Ok("Marked as read");
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead(string userId, string userType)
        {
            var result = await _notificationService.MarkAllAsReadAsync(userId, userType);

            if (!result)
                return BadRequest("Failed");

            return Ok("All marked as read");
        }

        [HttpDelete("{notificationId}")]
        public async Task<IActionResult> DeleteNotification(int notificationId)
        {
            var result = await _notificationService.DeleteNotificationAsync(notificationId);

            if (!result)
                return BadRequest("Delete failed");

            return Ok("Deleted successfully");
        }
    }
}