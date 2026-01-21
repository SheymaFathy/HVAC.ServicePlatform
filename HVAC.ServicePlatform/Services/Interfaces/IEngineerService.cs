namespace HVAC.ServicePlatform.Services.Interfaces
{
    public interface IEngineerService
    {
        Task<int> GetEngineerIdByUserIdAsync(int userId);
    }
}
