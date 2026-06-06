using EhkiHealth.BusinessLayer.DTO.Notification;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface INotificationRepository
    {
        Task<int> CreateAsync(CreateNotificationDTO dto);
        Task<IEnumerable<NotificationDTO>> GetByUserAsync(string userId, string userType);
        Task<bool> MarkAsReadAsync(int notificationId);
        Task<bool> MarkAllAsReadAsync(string userId, string userType);
        Task<bool> DeleteAsync(int notificationId);
    }
}