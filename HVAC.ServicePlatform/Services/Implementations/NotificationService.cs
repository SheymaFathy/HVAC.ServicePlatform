using HVAC.ServicePlatform.DTOs;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Repositories.Interfaces;
using HVAC.ServicePlatform.Services.Interfaces;

namespace HVAC.ServicePlatform.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IGenericRepository<User> _userRepository;

        public NotificationService(
            INotificationRepository notificationRepository,
            IGenericRepository<User> userRepository)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
        }

        public async Task CreateNotificationAsync(CreateNotificationDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.UserId)
                ?? throw new Exception("User not found");

            var notification = new Notification
            {
                UserId = dto.UserId,
                ServiceRequestId = dto.ServiceRequestId,
                Title = dto.Title,
                Message = dto.Message,
                IsRead = false
            };

            await _notificationRepository.AddAsync(notification);
            await _notificationRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(int userId)
        {
            var notifications = await _notificationRepository.GetByUserIdAsync(userId);

            return notifications.Select(n => new NotificationResponseDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                ReadAt = n.ReadAt,
                ServiceRequestId = n.ServiceRequestId,
                CreatedAt = n.CreatedAt
            });
        }

        public async Task MarkAsReadAsync(int notificationId, int userId)
        {
            await _notificationRepository.MarkAsReadAsync(notificationId, userId);
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            await _notificationRepository.MarkAllAsReadAsync(userId);
        }
    }
}
