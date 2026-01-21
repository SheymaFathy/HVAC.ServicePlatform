using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Enums;
using HVAC.ServicePlatform.Repositories.Interfaces;
using HVAC.ServicePlatform.Services.Interfaces;

namespace HVAC.ServicePlatform.Services.Implementations
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IServiceRequestRepository _requestRepo;
        private readonly IEngineerRepository _engineerRepo;
        private readonly IServiceRepository _serviceRepo;

        public ServiceRequestService(
            IServiceRequestRepository requestRepo,
            IEngineerRepository engineerRepo,
            IServiceRepository serviceRepo)
        {
            _requestRepo = requestRepo;
            _engineerRepo = engineerRepo;
            _serviceRepo = serviceRepo;
        }

        // ================= Customer =================

        public async Task<ServiceRequest> CreateRequestAsync(
            int customerId,
            int serviceId,
            int acCount,
            DateTime preferredDateTime,
            string? notes)
        {
            var service = await _serviceRepo.GetByIdAsync(serviceId)
                ?? throw new Exception("Service not found");

            if (!service.IsActive)
                throw new Exception("Service is not active");

            if (preferredDateTime < DateTime.UtcNow)
                throw new Exception("Preferred date/time cannot be in the past");

            var request = new ServiceRequest
            {
                CustomerId = customerId,
                ServiceId = serviceId,
                AcCount = acCount,
                PreferredDateTime = preferredDateTime,
                Notes = notes,
                Status = RequestStatus.Pending,
                EstimatedPrice = service.BasePrice * acCount
            };

            await _requestRepo.AddAsync(request);
            await _requestRepo.SaveChangesAsync();

            return request;
        }

        public async Task<IEnumerable<ServiceRequest>> GetCustomerRequestsAsync(int customerId)
        {
            return await _requestRepo.FindAsync(r => r.CustomerId == customerId);
        }

        // ================= Admin =================

        public async Task<IEnumerable<ServiceRequest>> GetPendingRequestsAsync()
        {
            return await _requestRepo.FindAsync(r => r.Status == RequestStatus.Pending);
        }

        public async Task<IEnumerable<ServiceRequest>> GetAllRequestsAsync()
        {
            return await _requestRepo.GetAllWithDetailsAsync();
        }

        public async Task AssignEngineerAsync(int requestId, int engineerId)
        {
            var request = await _requestRepo.GetByIdAsync(requestId)
                ?? throw new Exception("Request not found");

            var engineer = await _engineerRepo.GetByIdAsync(engineerId)
                ?? throw new Exception("Engineer not found");

            if (request.Status != RequestStatus.Pending)
                throw new Exception("Request is not pending");

            request.EngineerId = engineer.Id;
            request.Status = RequestStatus.Assigned;

            await _requestRepo.SaveChangesAsync();
        }

        // ================= Engineer =================

        public async Task<IEnumerable<ServiceRequest>> GetEngineerRequestsByUserAsync(int userId)
        {
            var engineer = await _engineerRepo.GetByUserIdAsync(userId)
                ?? throw new Exception("Engineer not found");

            // ⭐️ استخدام Method الصريح
            var requests = await _requestRepo.GetByEngineerIdAsync(engineer.Id);

            return requests.Where(r =>
                r.Status == RequestStatus.Assigned ||
                r.Status == RequestStatus.InProgress
            );
        }

        public async Task StartRequestAsync(int requestId, int userId)
        {
            var request = await _requestRepo.GetByIdAsync(requestId)
                ?? throw new Exception("Request not found");

            var engineer = await _engineerRepo.GetByUserIdAsync(userId)
                ?? throw new Exception("Engineer not found");

            if (request.EngineerId != engineer.Id)
                throw new Exception("Not your request");

            if (request.Status != RequestStatus.Assigned)
                throw new Exception("Request is not assigned");

            request.Status = RequestStatus.InProgress;
            await _requestRepo.SaveChangesAsync();
        }

        public async Task CompleteRequestAsync(
            int requestId,
            int userId,
            decimal finalPrice)
        {
            var request = await _requestRepo.GetByIdAsync(requestId)
                ?? throw new Exception("Request not found");

            var engineer = await _engineerRepo.GetByUserIdAsync(userId)
                ?? throw new Exception("Engineer not found");

            if (request.EngineerId != engineer.Id)
                throw new Exception("Not your request");

            if (request.Status != RequestStatus.InProgress)
                throw new Exception("Request is not in progress");

            request.FinalPrice = finalPrice;
            request.Status = RequestStatus.Completed;
            request.CompletedAt = DateTime.UtcNow;

            await _requestRepo.SaveChangesAsync();
        }
    }
}
