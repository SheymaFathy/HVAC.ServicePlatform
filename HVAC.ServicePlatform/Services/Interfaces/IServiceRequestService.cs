using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Services.Interfaces
{
    public interface IServiceRequestService
    {
        Task<ServiceRequest> CreateRequestAsync(
            int customerId,
            int serviceId,
            int acCount,
            DateTime preferredDateTime,
            string? notes
        );

        Task<IEnumerable<ServiceRequest>> GetCustomerRequestsAsync(int customerId);

        Task AssignEngineerAsync(int requestId, int engineerId);

        Task<IEnumerable<ServiceRequest>> GetAllRequestsAsync();
        Task<IEnumerable<ServiceRequest>> GetPendingRequestsAsync();

        // Engineer
        Task<IEnumerable<ServiceRequest>> GetEngineerRequestsByUserAsync(int userId);
        Task StartRequestAsync(int requestId, int userId);
        Task CompleteRequestAsync(int requestId, int userId, decimal finalPrice);
    }
}
