using HVAC.ServicePlatform.DTOs.Services;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Repositories.Interfaces;
using HVAC.ServicePlatform.Services.Interfaces;

namespace HVAC.ServicePlatform.Services.Implementations
{
    public class ServiceService : IServiceService
    {
        private readonly IGenericRepository<Service> _serviceRepo;

        public ServiceService(IGenericRepository<Service> serviceRepo)
        {
            _serviceRepo = serviceRepo;
        }

        public async Task<IEnumerable<Service>> GetActiveServicesAsync()
        {
            return await _serviceRepo.FindAsync(s => s.IsActive);
        }

        public async Task<Service?> GetByIdAsync(int id)
        {
            return await _serviceRepo.GetByIdAsync(id);
        }

        public async Task<Service> CreateAsync(Service service)
        {
            var existingService = (await _serviceRepo.FindAsync(s => s.Code == service.Code))
                .FirstOrDefault();

            if (existingService != null)
                throw new Exception("Service code already exists");

            await _serviceRepo.AddAsync(service);
            await _serviceRepo.SaveChangesAsync();
            return service;
        }

        public async Task UpdateAsync(int id, UpdateServiceDto dto)
        {
            var service = await _serviceRepo.GetByIdAsync(id);

            if (service == null)
                throw new Exception("Service not found");

            service.NameAr = dto.NameAr;
            service.NameEn = dto.NameEn;
            service.DescriptionAr = dto.DescriptionAr;
            service.DescriptionEn = dto.DescriptionEn;
            service.BasePrice = dto.BasePrice;
            service.IsActive = dto.IsActive;

            await _serviceRepo.SaveChangesAsync();
        }

        public async Task DeactivateAsync(int id)
        {
            var service = await _serviceRepo.GetByIdAsync(id)
                ?? throw new Exception("Service not found");

            service.IsActive = false;

            await _serviceRepo.SaveChangesAsync();
        }
    }
}