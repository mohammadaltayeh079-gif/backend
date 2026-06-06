using EhkiHealth.BusinessLayer.DTO.Notification;
using EhkiHealth.BusinessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class NotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<int> CreateNotificationAsync(CreateNotificationDTO dto)
        {
            return await _notificationRepository.CreateAsync(dto);
        }

        public async Task<IEnumerable<NotificationDTO>> GetUserNotificationsAsync(string userId, string userType)
        {
            return await _notificationRepository.GetByUserAsync(userId, userType);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            return await _notificationRepository.MarkAsReadAsync(notificationId);
        }

        public async Task<bool> MarkAllAsReadAsync(string userId, string userType)
        {
            return await _notificationRepository.MarkAllAsReadAsync(userId, userType);
        }

        public async Task<bool> DeleteNotificationAsync(int notificationId)
        {
            return await _notificationRepository.DeleteAsync(notificationId);
        }
    }
}