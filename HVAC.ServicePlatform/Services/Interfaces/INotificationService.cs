using HVAC.ServicePlatform.DTOs;

namespace HVAC.ServicePlatform.Services.Interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(CreateNotificationDto dto);
        Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(int userId);
        Task MarkAsReadAsync(int notificationId, int userId);
        Task MarkAllAsReadAsync(int userId);
    }
}
